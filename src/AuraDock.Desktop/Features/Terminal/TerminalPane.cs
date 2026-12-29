using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Desktop.Features.Menus;
using AuraDock.Desktop.Features.Terminal.Assistance;
using AuraDock.Desktop.Features.Terminal.Painting;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Terminal.Cells;
using AuraDock.Domain.Terminal.Screen;
using AuraDock.UseCases.Shell;
using AuraDock.UseCases.Terminal.Commands;
using AuraDock.UseCases.Terminal.Keys;
using AuraDock.UseCases.Terminal.Options;
using AuraDock.UseCases.Terminal.Plugins;
using AuraDock.UseCases.Terminal.Sessions;
using AuraDock.UseCases.Terminal.Shells;

namespace AuraDock.Desktop.Features.Terminal;

// One tab: shows the session, sends it the keyboard and mouse, and runs the plugins around it.
internal sealed class TerminalPane : DockPanel
{
    private const int LinesPerWheelStep = 3;
    private const int MaximumPastePreview = 600;
    private static readonly TimeSpan BlinkTime = TimeSpan.FromMilliseconds(530);
    private static readonly TimeSpan ResizeDelay = TimeSpan.FromMilliseconds(80);
    private static readonly TimeSpan LongCommand = TimeSpan.FromSeconds(10);

    private readonly TerminalServices services;
    private readonly TerminalActions actions;
    private readonly string startFolder;
    private readonly TerminalSurface surface;
    private readonly TerminalStatusBar status;
    private readonly HistoryPalette palette;
    private readonly FindBar find = new();
    private readonly TypoBar typo = new();
    private readonly ScrollBar scrollBar = new() { Orientation = Orientation.Vertical, SmallChange = 1, Margin = new Thickness(0, 2, 3, 2) };
    private readonly DispatcherTimer blinkTimer = new() { Interval = BlinkTime };
    private readonly DispatcherTimer resizeTimer = new() { Interval = ResizeDelay };
    private readonly TerminalSelection selection = new();
    private TerminalSession? session;
    private InputAssistant? assistant;
    private (TerminalLine Line, int From, int To)? link;
    private int scrollOffset;
    private int knownHistory;
    private int processRequests;
    private int gitRequest;
    private bool isCursorShown = true;
    private bool isSelecting;
    private bool isUpdatingScroll;
    private (int Row, int Column) lastMouseCell = (-1, -1);

    public TerminalPane(TerminalProfile profile, string folder, TerminalServices services, TerminalActions actions)
    {
        Profile = profile;
        startFolder = folder;
        this.services = services;
        this.actions = actions;
        surface = new TerminalSurface(CreateFont(), Scheme);
        status = new TerminalStatusBar(OpenFolder);
        palette = new HistoryPalette(services.History);
        Focusable = true;
        FocusVisualStyle = null;
        Background = Brushes.Transparent;
        Cursor = Cursors.IBeam;
        InputMethod.SetIsInputMethodEnabled(this, true);

        SetDock(status, System.Windows.Controls.Dock.Bottom);
        Children.Add(status);
        var area = new Grid { Margin = new Thickness(0, 6, 0, 4) };
        scrollBar.HorizontalAlignment = HorizontalAlignment.Right;
        scrollBar.Cursor = Cursors.Arrow;
        foreach (var element in new UIElement[] { surface, scrollBar, typo, find, palette }) area.Children.Add(element);
        Children.Add(area);
        status.ShowFolder(folder);
        ApplySettings();

        surface.SizeChanged += (_, _) => OnSizeChanged();
        scrollBar.ValueChanged += (_, _) => OnScrollBarMoved();
        blinkTimer.Tick += (_, _) => Blink();
        resizeTimer.Tick += (_, _) => FitToWindow();
        palette.Chosen += ReplaceInput;
        palette.Closed += () => Focus();
        find.Searched += Search;
        find.Closed += () => Focus();
        IsKeyboardFocusedChanged += (_, _) => OnFocusChanged();
        surface.MouseLeave += (_, _) => ShowLink(null);
    }

    public TerminalProfile Profile { get; }
    public string Folder => session?.Tracker.Folder ?? startFolder;
    public bool IsBusy => session?.Tracker.Running is not null;
    public string Title => session?.Tracker.Running is { } running ? running.Text : Profile.Name;

    public string FolderName
    {
        get
        {
            var path = Folder.TrimEnd('/', '\\');
            if (string.Equals(path, TerminalProfiles.Home, StringComparison.OrdinalIgnoreCase)) return "~";
            var name = Path.GetFileName(path);
            return name.Length > 0 ? name : Folder;
        }
    }

    public event Action? TitleChanged;
    public event Action? Ended;

    // Something arrived from the shell.
    public event Action? Updated;

    // At the prompt, with nothing typed.
    public bool IsFree => session is { HasEnded: false } && !IsBusy && session.Tracker.ReadInput() is { Text.Length: 0 };

    private TerminalSettings Settings => services.Preferences.Settings;
    private TerminalScheme Scheme => TerminalScheme.Find(Settings.Scheme);
    private TerminalScreen Screen => session!.Emulator.Screen;
    private Window Owner => Window.GetWindow(this)!;

    public void ApplySettings()
    {
        surface.Apply(CreateFont(), Scheme);
        status.Visibility = Settings.IsEnabled(TerminalPlugin.Git) ? Visibility.Visible : Visibility.Collapsed;
        if (!Settings.IsEnabled(TerminalPlugin.Typos)) typo.Hide();
        if (session is null) return;
        FitToWindow();
        assistant!.Update();
        Render();
    }

    // The letters are drawn over whole pixels, which change with the scale of the screen.
    protected override void OnDpiChanged(DpiScale oldDpi, DpiScale newDpi)
    {
        base.OnDpiChanged(oldDpi, newDpi);
        ApplySettings();
    }

    public void Close()
    {
        blinkTimer.Stop();
        resizeTimer.Stop();
        session?.Dispose();
    }

    public void OpenFind() => find.Open();

    // It was not typed by the person, so it does not go to the history.
    public void Run(string command) => session?.Send(command + "\r");

    public void Copy()
    {
        if (session is null || selection.IsEmpty) return;
        SetClipboard(selection.GetText(Screen));
        selection.Clear();
        Render();
    }

    public void Paste()
    {
        var text = GetClipboard();
        if (session is null || string.IsNullOrEmpty(text)) return;
        text = PasteText.Clean(text);
        if (PasteText.HasManyLines(text) && Settings.IsEnabled(TerminalPlugin.Paste) && !ConfirmPaste(text)) return;
        SendTyped(PasteText.Encode(text, session.Emulator.Modes.UsesBracketedPaste));
    }

    protected override void OnPreviewKeyDown(KeyEventArgs arguments)
    {
        base.OnPreviewKeyDown(arguments);
        // The search boxes live inside the tab and use the keyboard for themselves.
        if (arguments.Handled || session is null || !IsKeyboardFocused) return;
        var key = arguments.Key == Key.System ? arguments.SystemKey : arguments.Key;
        arguments.Handled = session.HasEnded ? HandleEndedKey(key) : HandleShortcut(key) || HandleKey(key);
    }

    protected override void OnTextInput(TextCompositionEventArgs arguments)
    {
        base.OnTextInput(arguments);
        if (!IsKeyboardFocused || arguments.Text.Length == 0 || char.IsControl(arguments.Text[0])) return;
        arguments.Handled = true;
        SendTyped(arguments.Text);
    }

    protected override void OnMouseWheel(MouseWheelEventArgs arguments)
    {
        base.OnMouseWheel(arguments);
        if (session is null) return;
        arguments.Handled = true;
        if (Keyboard.Modifiers == ModifierKeys.Control)
        {
            Zoom(Math.Sign(arguments.Delta));
            return;
        }
        var isUp = arguments.Delta > 0;
        if (ReportMouse(isUp ? 64 : 65, arguments, true, false)) return;
        if (session.Emulator.IsAlternate)
        {
            // Full screen apps have no history, so the wheel walks through their text.
            for (var i = 0; i < LinesPerWheelStep; i++) session.Send(KeyEncoder.Encode(isUp ? TerminalKey.Up : TerminalKey.Down, KeyModifiers.None, session.Emulator.Modes.UsesApplicationCursorKeys));
            return;
        }
        ScrollTo(scrollOffset + (isUp ? LinesPerWheelStep : -LinesPerWheelStep));
    }

    protected override void OnMouseDown(MouseButtonEventArgs arguments)
    {
        base.OnMouseDown(arguments);
        if (session is null || !surface.IsMouseOver) return;
        Focus();
        arguments.Handled = true;
        if (GetButton(arguments.ChangedButton) is { } button && ReportMouse(button, arguments, true, false))
        {
            surface.CaptureMouse();
            return;
        }
        if (arguments.ChangedButton == MouseButton.Right)
        {
            actions.ShowMenu(CreateMenu(), this.ToScreenUnits(arguments.GetPosition(this)));
            return;
        }
        if (arguments.ChangedButton != MouseButton.Left) return;
        if (Keyboard.Modifiers == ModifierKeys.Control && FindLink(arguments) is { } target)
        {
            OpenLink(target.Target);
            return;
        }
        BeginSelection(arguments);
    }

    protected override void OnMouseMove(MouseEventArgs arguments)
    {
        base.OnMouseMove(arguments);
        if (session is null) return;
        var cell = surface.GetCell(arguments.GetPosition(surface), Screen);
        if (isSelecting)
        {
            var (row, column) = surface.GetCell(arguments.GetPosition(surface), Screen, true);
            var y = arguments.GetPosition(surface).Y;
            if (y < 0) ScrollTo(scrollOffset + 1);
            else if (y > surface.ActualHeight) ScrollTo(scrollOffset - 1);
            selection.Extend(Screen.GetLine(FirstLine + row), column);
            Render();
            return;
        }
        if (cell == lastMouseCell) return;
        lastMouseCell = cell;
        var button = arguments.LeftButton == MouseButtonState.Pressed ? 0 : arguments.MiddleButton == MouseButtonState.Pressed ? 1 : arguments.RightButton == MouseButtonState.Pressed ? 2 : 3;
        if (ReportMouse(button, arguments, true, true)) return;
        ShowLink(Keyboard.Modifiers == ModifierKeys.Control ? FindLink(arguments) : null);
    }

    protected override void OnMouseUp(MouseButtonEventArgs arguments)
    {
        base.OnMouseUp(arguments);
        if (session is null) return;
        if (isSelecting)
        {
            isSelecting = false;
            surface.ReleaseMouseCapture();
            if (Settings.CopiesOnSelect && !selection.IsEmpty) SetClipboard(selection.GetText(Screen));
            return;
        }
        surface.ReleaseMouseCapture();
        if (GetButton(arguments.ChangedButton) is { } button) ReportMouse(button, arguments, false, false);
    }

    private int FirstLine => Screen.HistoryCount - scrollOffset;

    private void Start()
    {
        var (columns, rows) = surface.GetGrid(surface.RenderSize);
        session = new TerminalSession(Profile, startFolder, columns, rows, services.Launcher, services.Clock);
        assistant = new InputAssistant(session, services);
        session.Awaiting += RequestProcess;
        session.Ended += OnEnded;
        session.Tracker.Finished += OnCommandFinished;
        session.Emulator.BellRang += () => SystemFlash();
        blinkTimer.Start();
        try
        {
            session.Start();
        }
        catch (Exception exception) when (exception is Win32Exception or COMException or IOException)
        {
            session.Emulator.Write(T($"\u001b[31m{Profile.Name} could not be opened.\u001b[0m\r\n{exception.Message}\r\n"));
            OnEnded(-1);
        }
        UpdateGit();
        Render();
    }

    // Several pieces of output become a single request, so the window has time for the keyboard.
    private void RequestProcess()
    {
        if (Interlocked.Exchange(ref processRequests, 1) == 0) Dispatcher.BeginInvoke(DispatcherPriority.Background, Process);
    }

    private void Process()
    {
        Interlocked.Exchange(ref processRequests, 0);
        if (session is null) return;
        var folder = Folder;
        var title = Title;
        if (session.Process()) RequestProcess();
        // Reading an older part of the text stays there while new lines arrive.
        if (scrollOffset > 0 && !session.Emulator.IsAlternate) scrollOffset = Math.Clamp(scrollOffset + Screen.HistoryCount - knownHistory, 0, Screen.HistoryCount);
        assistant!.Update();
        if (folder != Folder)
        {
            status.ShowFolder(Folder);
            UpdateGit();
        }
        if (title != Title || folder != Folder) TitleChanged?.Invoke();
        status.ShowResult(session.Tracker.Records.Count > 0 ? session.Tracker.Records[^1] : null);
        isCursorShown = true;
        Render();
        Updated?.Invoke();
    }

    private void Render()
    {
        if (session is null) return;
        if (session.Emulator.IsAlternate) scrollOffset = 0;
        scrollOffset = Math.Clamp(scrollOffset, 0, Screen.HistoryCount);
        knownHistory = Screen.HistoryCount;
        var first = FirstLine;
        var marks = Settings.IsEnabled(TerminalPlugin.Marks) ? GetMarks(first) : [];
        var ghostLine = assistant!.Suggestion.Length > 0 ? Screen.CursorLine : null;
        surface.Show(Screen, first, (line, index) => new RowDecoration
        {
            Selection = selection.IsEmpty ? null : selection.GetColumns(Screen, index),
            Link = link is { } current && current.Line == line ? (current.From, current.To) : null,
            Mark = marks.GetValueOrDefault(line),
            Ghost = line == ghostLine ? assistant.Suggestion : "",
            GhostColumn = line == ghostLine ? Screen.CursorColumn : 0,
            Highlights = assistant.GetHighlights(line)
        });
        RenderCursor();
        UpdateScrollBar();
    }

    private void RenderCursor()
    {
        if (session is null) return;
        var modes = session.Emulator.Modes;
        var isVisible = modes.IsCursorVisible && !session.HasEnded && (isCursorShown || !IsKeyboardFocused);
        surface.ShowCursor(Screen, Screen.CursorRow + scrollOffset, modes.CursorShape ?? Settings.Cursor, isVisible, IsKeyboardFocused);
    }

    private Dictionary<TerminalLine, CommandMark> GetMarks(int first)
    {
        var marks = new Dictionary<TerminalLine, CommandMark>();
        if (session!.Emulator.IsAlternate) return marks;
        var visible = Enumerable.Range(first, Screen.Rows).Select(Screen.GetLine).ToHashSet();
        foreach (var record in session.Tracker.Records.Where(record => visible.Contains(record.Place.Line) && record.Place.IsStillThere))
        {
            marks[record.Place.Line] = record switch
            {
                { IsRunning: true } => CommandMark.Running,
                { HasFailed: true } => CommandMark.Failed,
                { ExitCode: 0 } => CommandMark.Succeeded,
                _ => CommandMark.Unknown
            };
        }
        return marks;
    }

    private bool HandleEndedKey(Key key)
    {
        if (key != Key.Enter) return false;
        Ended?.Invoke();
        return true;
    }

    private bool HandleShortcut(Key key)
    {
        var modifiers = Keyboard.Modifiers;
        switch (key, modifiers)
        {
            case (Key.C, ModifierKeys.Control) when !selection.IsEmpty: Copy(); return true;
            case (Key.C, ModifierKeys.Control | ModifierKeys.Shift): Copy(); return true;
            case (Key.V, ModifierKeys.Control) or (Key.V, ModifierKeys.Control | ModifierKeys.Shift) or (Key.Insert, ModifierKeys.Shift): Paste(); return true;
            case (Key.F, ModifierKeys.Control | ModifierKeys.Shift): OpenFind(); return true;
            case (Key.R, ModifierKeys.Control) when Settings.IsEnabled(TerminalPlugin.HistorySearch) && session!.Tracker.IsEditing: palette.Open(assistant!.Input?.Text ?? ""); return true;
            case (Key.OemPlus or Key.Add, ModifierKeys.Control): Zoom(1); return true;
            case (Key.OemMinus or Key.Subtract, ModifierKeys.Control): Zoom(-1); return true;
            case (Key.PageUp, ModifierKeys.Shift): ScrollTo(scrollOffset + Screen.Rows - 1); return true;
            case (Key.PageDown, ModifierKeys.Shift): ScrollTo(scrollOffset - Screen.Rows + 1); return true;
            case (Key.Up, ModifierKeys.Control) when CanJump: JumpToCommand(-1); return true;
            case (Key.Down, ModifierKeys.Control) when CanJump: JumpToCommand(1); return true;
            case (Key.Space, ModifierKeys.Control) when typo.Correction.Length > 0: AcceptCorrection(); return true;
            case (Key.Right or Key.End, ModifierKeys.None) when assistant!.Suggestion.Length > 0: SendTyped(assistant.Suggestion); return true;
            case (Key.Right, ModifierKeys.Control) when assistant!.Suggestion.Length > 0: SendTyped(assistant.TakeWord()); return true;
            case (Key.Enter, ModifierKeys.None): return !ConfirmCommand();
            default: return false;
        }
    }

    private bool HandleKey(Key key)
    {
        var modifiers = TerminalKeyMap.Convert(Keyboard.Modifiers);
        // Alt+F4 and Alt+Space belong to Windows.
        if (Keyboard.Modifiers == ModifierKeys.Alt && (key == Key.F4 || key == Key.Space)) return false;
        if (TerminalKeyMap.Find(key) is { } special)
        {
            if (special == TerminalKey.Enter) session!.Tracker.OnEnter();
            SendTyped(KeyEncoder.Encode(special, modifiers, session!.Emulator.Modes.UsesApplicationCursorKeys));
            return true;
        }
        if (TerminalKeyMap.GetLetter(key) is not { } letter) return false;
        switch (modifiers)
        {
            case KeyModifiers.Control or (KeyModifiers.Control | KeyModifiers.Shift) when KeyEncoder.EncodeControl(letter) is { } control: SendTyped(control); return true;
            case KeyModifiers.Alt: SendTyped($"\x1b{letter}"); return true;
            // Ctrl and Alt together are AltGr, which types symbols in many keyboards.
            default: return false;
        }
    }

    private void SendTyped(string text)
    {
        if (session is null) return;
        typo.Hide();
        selection.Clear();
        isCursorShown = true;
        scrollOffset = 0;
        session.Send(text);
        Render();
    }

    private bool ConfirmCommand()
    {
        if (!Settings.IsEnabled(TerminalPlugin.Danger) || session!.Tracker.ReadInput() is not { } input || DangerDetector.GetWarning(input.Text) is not { } warning) return true;
        var isAccepted = Confirmation.Ask(Owner, T($"{warning}\n\n{input.Text}\n\nRun it anyway?"), T("Dangerous command"), true);
        Focus();
        return isAccepted;
    }

    private bool ConfirmPaste(string text)
    {
        var preview = text.Length > MaximumPastePreview ? text[..MaximumPastePreview] + "…" : text;
        var isAccepted = Confirmation.Ask(Owner, T($"Paste {text.Split('\n').Length} lines? Each one may run as soon as it is pasted.\n\n{preview}"), T("Paste in the terminal"));
        Focus();
        return isAccepted;
    }

    private void OnCommandFinished(CommandRecord record)
    {
        services.Known.Learn(record, Profile);
        services.History.Add(new HistoryEntry(record.Text, record.Folder, record.StartedAt));
        if (Settings.IsEnabled(TerminalPlugin.Typos) && services.Typos.Correct(record, Profile) is { } correction) typo.Show(correction, AcceptCorrection);
        if (Settings.IsEnabled(TerminalPlugin.LongCommands) && record.Duration > LongCommand && Window.GetWindow(this) is { IsActive: false })
        {
            actions.Notify(record.HasFailed ? T("Command finished with an error") : T("Command finished"), $"{record.Text} ({TerminalStatusBar.Format(record.Duration.Value)})");
        }
        UpdateGit();
    }

    private void AcceptCorrection()
    {
        var correction = typo.Correction;
        typo.Hide();
        ReplaceInput(correction);
        Focus();
    }

    private void ReplaceInput(string text)
    {
        if (session is null || !session.Tracker.IsEditing) return;
        // Each shell has its own key to discard what was typed.
        if (assistant!.Input?.Text.Length > 0) session.Send(Profile.Shell == ShellKind.Bash ? "\x05\x15" : "\x1b");
        SendTyped(text);
    }

    private async void UpdateGit()
    {
        if (!Settings.IsEnabled(TerminalPlugin.Git)) return;
        var request = ++gitRequest;
        var result = await services.Git.ReadAsync(Folder, Profile.Distribution);
        if (request == gitRequest) status.ShowGit(result);
    }

    private bool CanJump => Settings.IsEnabled(TerminalPlugin.Marks) && !session!.Emulator.IsAlternate && session.Tracker.Records.Count > 0;

    private void JumpToCommand(int step)
    {
        var places = session!.Tracker.Records.Where(record => record.Place.IsStillThere).Select(record => Screen.IndexOf(record.Place.Line)).Where(index => index >= 0).Distinct().Order().ToList();
        var first = FirstLine;
        var target = step < 0 ? places.LastOrDefault(index => index < first, -1) : places.FirstOrDefault(index => index > first, -1);
        ScrollTo(target < 0 ? (step < 0 ? scrollOffset : 0) : Screen.HistoryCount - target);
    }

    private void Search(string text, bool goesUp, bool isNew)
    {
        if (session is null) return;
        var start = isNew ? Screen.LineCount : FirstSelectedLine() ?? Screen.LineCount;
        if (TerminalSearch.Find(Screen, text, start, goesUp) is not { } found)
        {
            selection.Clear();
            Render();
            return;
        }
        selection.SelectRange(Screen.GetLine(found.Index), found.From, found.To);
        if (found.Index < FirstLine || found.Index >= FirstLine + Screen.Rows) scrollOffset = Math.Clamp(Screen.HistoryCount - found.Index + (Screen.Rows / 2), 0, Screen.HistoryCount);
        Render();
    }

    private int? FirstSelectedLine()
    {
        for (var index = 0; index < Screen.LineCount; index++)
        {
            if (selection.GetColumns(Screen, index) is not null) return index;
        }
        return null;
    }

    private void BeginSelection(MouseButtonEventArgs arguments)
    {
        var (row, column) = surface.GetCell(arguments.GetPosition(surface), Screen, arguments.ClickCount == 1);
        var line = Screen.GetLine(FirstLine + row);
        if (arguments.ClickCount == 2) selection.SelectWord(line, column);
        else if (arguments.ClickCount >= 3) selection.SelectLine(line);
        else if (Keyboard.Modifiers == ModifierKeys.Shift && !selection.IsEmpty) selection.Extend(line, column);
        else selection.Begin(line, column);
        isSelecting = arguments.ClickCount == 1;
        if (isSelecting) surface.CaptureMouse();
        Render();
    }

    private bool ReportMouse(int button, MouseEventArgs arguments, bool isPress, bool isMotion)
    {
        // Shift gives the mouse back to the terminal, to select text inside an app that uses it.
        if (session!.Emulator.Modes.Mouse == MouseReporting.None || scrollOffset > 0 || Keyboard.Modifiers == ModifierKeys.Shift) return false;
        var (row, column) = surface.GetCell(arguments.GetPosition(surface), Screen);
        if (MouseEncoder.Encode(session.Emulator.Modes, button, column, row, isPress, isMotion, TerminalKeyMap.Convert(Keyboard.Modifiers)) is { } text) session.Send(text);
        return true;
    }

    private TerminalLink? FindLink(MouseEventArgs arguments)
    {
        if (!Settings.IsEnabled(TerminalPlugin.Links)) return null;
        var (row, column) = surface.GetCell(arguments.GetPosition(surface), Screen);
        var line = Screen.GetLine(FirstLine + row);
        return LinkFinder.FindAt(line.GetText(), TerminalSearch.GetPosition(line, column));
    }

    private void ShowLink(TerminalLink? target)
    {
        if (session is null || (target is null && link is null)) return;
        var line = Screen.GetLine(FirstLine + Math.Clamp(lastMouseCell.Row, 0, Screen.Rows - 1));
        link = target is null ? null : (line, TerminalSearch.GetColumn(line, target.Start), TerminalSearch.GetColumn(line, target.Start + target.Length));
        Cursor = target is null ? Cursors.IBeam : Cursors.Hand;
        Render();
    }

    private void OpenLink(string target)
    {
        try
        {
            // A file is shown in its folder instead of opened, because the text of a command could name any program.
            if (WebAddress.IsSafe(target)) actions.OpenAddress(target);
            else if (Directory.Exists(target)) actions.OpenFolder(target);
            else if (File.Exists(target)) actions.OpenFolder(Path.GetDirectoryName(target)!);
        }
        catch (Win32Exception exception)
        {
            MessageBox.Show(Owner, exception.Message, "Terminal");
        }
    }

    private void OpenFolder()
    {
        var folder = ShellFolder.ToWindows(Profile, Folder);
        if (Profile.IsLinux) actions.OpenFolder(folder);
        else if (Directory.Exists(folder)) actions.OpenFolder(Path.GetFullPath(folder));
    }

    private List<MenuEntry> CreateMenu()
    {
        var entries = new List<MenuEntry>();
        if (!selection.IsEmpty) entries.Add(new MenuEntry(T("Copy"), Copy, "Ctrl+C"));
        entries.Add(new MenuEntry(T("Paste"), Paste, "Ctrl+V"));
        entries.Add(new MenuEntry(T("Select all"), SelectAll));
        entries.Add(MenuEntry.Separator);
        entries.Add(new MenuEntry(T("Search the text"), OpenFind, "Ctrl+Shift+F"));
        if (Settings.IsEnabled(TerminalPlugin.HistorySearch) && session!.Tracker.IsEditing) entries.Add(new MenuEntry(T("Search the history"), () => palette.Open(""), "Ctrl+R"));
        entries.Add(MenuEntry.Separator);
        entries.Add(new MenuEntry(T("Open folder in Files"), OpenFolder));
        entries.Add(new MenuEntry(T("Plugins and appearance…"), actions.OpenSettings));
        return entries;
    }

    private void SelectAll()
    {
        selection.SelectAll(Screen);
        Render();
    }

    private void Zoom(int step) => services.Preferences.Edit(settings => settings with { FontSize = Math.Clamp(settings.FontSize + step, 8, 32) });

    private void ScrollTo(int offset)
    {
        if (session!.Emulator.IsAlternate) return;
        scrollOffset = Math.Clamp(offset, 0, Screen.HistoryCount);
        Render();
    }

    private void UpdateScrollBar()
    {
        isUpdatingScroll = true;
        var history = session!.Emulator.IsAlternate ? 0 : Screen.HistoryCount;
        scrollBar.Visibility = history == 0 ? Visibility.Collapsed : Visibility.Visible;
        scrollBar.Maximum = history;
        scrollBar.ViewportSize = Screen.Rows;
        scrollBar.LargeChange = Screen.Rows;
        scrollBar.Value = history - scrollOffset;
        isUpdatingScroll = false;
    }

    private void OnScrollBarMoved()
    {
        if (!isUpdatingScroll && session is not null) ScrollTo((int)Math.Round(scrollBar.Maximum - scrollBar.Value));
    }

    private void OnSizeChanged()
    {
        if (surface.ActualWidth < 50 || surface.ActualHeight < 20) return;
        if (session is null)
        {
            Start();
            return;
        }
        resizeTimer.Stop();
        resizeTimer.Start();
    }

    private void FitToWindow()
    {
        resizeTimer.Stop();
        if (session is null || surface.ActualWidth < 50 || surface.ActualHeight < 20) return;
        var (columns, rows) = surface.GetGrid(surface.RenderSize);
        session.Resize(columns, rows);
        Render();
    }

    private void OnFocusChanged()
    {
        isCursorShown = true;
        if (session is null) return;
        if (session.Emulator.Modes.ReportsFocus) session.Send(IsKeyboardFocused ? "\x1b[I" : "\x1b[O");
        RenderCursor();
    }

    private void Blink()
    {
        if (!IsKeyboardFocused || !Settings.CursorBlinks) return;
        isCursorShown = !isCursorShown;
        RenderCursor();
    }

    private void OnEnded(int code)
    {
        if (code == 0)
        {
            Ended?.Invoke();
            return;
        }
        session!.Emulator.Write(T($"\r\n\u001b[90m{Profile.Name} ended with code {code}. Enter closes the tab.\u001b[0m\r\n"));
        Render();
    }

    private void SystemFlash()
    {
        if (Window.GetWindow(this) is { IsActive: true }) surface.BeginAnimation(OpacityProperty, new System.Windows.Media.Animation.DoubleAnimation(0.55, 1, TimeSpan.FromMilliseconds(180)));
    }

    private TerminalFont CreateFont() => new(Settings.FontFamily, Settings.FontSize, VisualTreeHelper.GetDpi(this).PixelsPerDip);

    private static int? GetButton(MouseButton button) => button switch
    {
        MouseButton.Left => 0,
        MouseButton.Middle => 1,
        MouseButton.Right => 2,
        _ => null
    };

    // Another app may hold the clipboard for an instant.
    private static void SetClipboard(string text)
    {
        try
        {
            if (text.Length > 0) Clipboard.SetDataObject(text, true);
        }
        catch (ExternalException)
        {
        }
    }

    private static string GetClipboard()
    {
        try
        {
            return Clipboard.GetText();
        }
        catch (ExternalException)
        {
            return "";
        }
    }
}
