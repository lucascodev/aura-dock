using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Tabs;
using AuraDock.Desktop.Features.Files.Selection;

namespace AuraDock.Desktop.Features.Files.Browser;

internal sealed class FilesTab : TabHeader
{
    private const string FolderGlyph = "\uE8B7";
    private static readonly TimeSpan HoldTime = TimeSpan.FromMilliseconds(600);

    private readonly TextBlock title = new() { FontSize = 13, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center };
    private readonly DispatcherTimer hold = new() { Interval = HoldTime };

    public FilesTab(FolderView view) : base(CreateLook(), T("Close tab (Ctrl+W)"))
    {
        View = view;
        AllowDrop = true;
        var glyph = new TextBlock { Text = FolderGlyph, FontFamily = GlyphText.Family, FontSize = 14, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) };
        glyph.SetResourceReference(TextBlock.ForegroundProperty, "Folder");
        SetContent(glyph, title);

        // Files held over a tab open it, to be left in one of the folders inside.
        hold.Tick += (_, _) =>
        {
            hold.Stop();
            Press();
        };
        DragEnter += (_, _) => hold.Start();
        DragLeave += (_, _) => hold.Stop();
        DragOver += OnDragOver;
        Drop += OnDropped;
        view.ViewModel.PropertyChanged += OnFolderChanged;
        UpdateTitle();
    }

    public FolderView View { get; }

    public void Close()
    {
        hold.Stop();
        View.ViewModel.PropertyChanged -= OnFolderChanged;
        View.ViewModel.Close();
    }

    private static Border CreateLook()
    {
        var look = new Border { CornerRadius = new CornerRadius(8), Margin = new Thickness(4, 4, 4, 5) };
        look.SetResourceReference(Border.BackgroundProperty, "Fill");
        return look;
    }

    private void OnDragOver(object sender, DragEventArgs arguments)
    {
        if (!View.ViewModel.AcceptsFiles) arguments.Effects = DragDropEffects.None;
        arguments.Handled = true;
    }

    private void OnDropped(object sender, DragEventArgs arguments)
    {
        hold.Stop();
        arguments.Handled = true;
        FileDrop.Run(arguments, View.ViewModel.CurrentPath, View.Commands);
    }

    private void OnFolderChanged(object? sender, PropertyChangedEventArgs arguments) => UpdateTitle();

    private void UpdateTitle()
    {
        title.Text = View.ViewModel.Title;
        ToolTip = View.ViewModel.CurrentPath;
    }
}
