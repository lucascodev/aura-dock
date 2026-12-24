using System.Globalization;
using System.Windows;
using System.Windows.Threading;
using AuraDock.Desktop.Composition;
using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Languages;
using AuraDock.Infrastructure.Shell;
using AuraDock.UseCases.Common.Reliability;
using AuraDock.UseCases.Languages;

namespace AuraDock.Desktop;

public partial class App : Application
{
    private readonly FailureTolerance tolerance = new(TimeProvider.System);
    private bool isRunning;
    private bool isShowingProblem;
    private SingleInstance? instance;
    private CompositionRoot? root;

    protected override void OnStartup(StartupEventArgs arguments)
    {
        base.OnStartup(arguments);

        if (arguments.Args.Contains("--quit"))
        {
            SingleInstance.RequestQuit();
            Shutdown();
            return;
        }

        var folder = new ConfigurationFolder(AppContext.BaseDirectory);
        var language = new AppLanguage(new LanguageCatalog(), new JsonLanguageSettingsRepository(folder), CultureInfo.CurrentUICulture);
        language.Apply();

        if (Privileges.IsRaised())
        {
            // Everything opened from the dock would also run as administrator, without Windows asking.
            MessageBox.Show(T("Open Aura Dock without running it as administrator. Otherwise, every app opened from it would also have administrator access."), "Aura Dock");
            Shutdown();
            return;
        }

        instance = new SingleInstance(() => Dispatcher.BeginInvoke(() => Shutdown()));
        if (!instance.IsFirst)
        {
            MessageBox.Show(T("The dock is already open. Close it before opening another one."), "Aura Dock");
            Shutdown();
            return;
        }

        DispatcherUnhandledException += OnUnhandledException;
        root = new CompositionRoot(folder);
        AppDomain.CurrentDomain.ProcessExit += (_, _) => root.RestoreWindowsShell();
        root.Start();
        isRunning = true;
    }

    protected override void OnExit(ExitEventArgs arguments)
    {
        root?.Dispose();
        instance?.Dispose();
        base.OnExit(arguments);
    }

    private void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs arguments)
    {
        root?.Folder.Log(arguments.Exception.ToString());
        arguments.Handled = true;
        if (isRunning && tolerance.CanContinue())
        {
            ShowProblem(arguments.Exception);
            return;
        }
        root?.RestoreWindowsShell();
        MessageBox.Show(T($"The dock found an error and will close.\n\n{arguments.Exception.Message}"), "Aura Dock");
        Shutdown();
    }

    // Repeated failures would open one window over the other.
    private void ShowProblem(Exception exception)
    {
        if (isShowingProblem) return;
        isShowingProblem = true;
        MessageBox.Show(T($"Something failed, but Aura Dock is still open.\n\n{exception.Message}\n\nThe details are in config\\auradock.log."), "Aura Dock");
        isShowingProblem = false;
    }
}
