using System.Windows;
using System.Windows.Threading;
using AuraDock.Desktop.Composition;
using AuraDock.Infrastructure.Shell;
using AuraDock.UseCases.Common.Reliability;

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

        if (Privileges.IsRaised())
        {
            // Everything opened from the dock would also run as administrator, without Windows asking.
            MessageBox.Show("Abra o Aura Dock sem ser como administrador. Do contrário, todos os apps abertos por ele também teriam acesso de administrador.", "Aura Dock");
            Shutdown();
            return;
        }

        instance = new SingleInstance(() => Dispatcher.BeginInvoke(() => Shutdown()));
        if (!instance.IsFirst)
        {
            MessageBox.Show("O dock já está aberto. Feche o atual antes de abrir outro.", "Aura Dock");
            Shutdown();
            return;
        }

        DispatcherUnhandledException += OnUnhandledException;
        root = new CompositionRoot();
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
        MessageBox.Show($"O dock encontrou um erro e vai fechar.\n\n{arguments.Exception.Message}", "Aura Dock");
        Shutdown();
    }

    // Repeated failures would open one window over the other.
    private void ShowProblem(Exception exception)
    {
        if (isShowingProblem) return;
        isShowingProblem = true;
        MessageBox.Show($"Algo falhou, mas o Aura Dock continua aberto.\n\n{exception.Message}\n\nOs detalhes estão em config\\auradock.log.", "Aura Dock");
        isShowingProblem = false;
    }
}
