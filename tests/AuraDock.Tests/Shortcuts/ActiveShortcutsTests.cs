using AuraDock.Domain.Theming;
using AuraDock.Domain.Theming.Input;
using AuraDock.UseCases.Shortcuts;

namespace AuraDock.Tests.Shortcuts;

public sealed class ActiveShortcutsTests
{
    private const HeldModifiers Win = HeldModifiers.Windows;

    [Theory]
    [InlineData(ShellStyle.Mac, 'S', ShellShortcut.Search)]
    [InlineData(ShellStyle.Gnome, 'S', ShellShortcut.QuickSettings)]
    [InlineData(ShellStyle.Kde, 'S', ShellShortcut.Search)]
    [InlineData(ShellStyle.Mac, 'M', ShellShortcut.Minimize)]
    [InlineData(ShellStyle.Gnome, 'M', ShellShortcut.Notifications)]
    [InlineData(ShellStyle.Mac, 'H', ShellShortcut.HideApp)]
    [InlineData(ShellStyle.Gnome, 'A', ShellShortcut.Apps)]
    [InlineData(ShellStyle.Kde, 'W', ShellShortcut.Overview)]
    public void EachStyleHasTheKeysOfItsSystem(ShellStyle style, char key, ShellShortcut expected) =>
        Assert.Equal(expected, ActiveShortcuts.Get(new ShellTheme { Style = style })[new KeyCombination(Win, key)]);

    [Fact]
    public void TheKeysOfAnotherSystemCanBeChosen()
    {
        var theme = new ShellTheme { Style = ShellStyle.Kde, Shortcuts = new ShortcutTheme { Keys = ShortcutKeys.Gnome } };

        Assert.Equal(ShellShortcut.Notifications, ActiveShortcuts.Get(theme)[new KeyCombination(Win, 'M')]);
    }

    // Clipboard history, locking and snapping have nothing of ours to take their place.
    [Theory]
    [InlineData('V')]
    [InlineData('L')]
    [InlineData('D')]
    [InlineData('R')]
    [InlineData(0x25)]
    [InlineData(0x27)]
    public void KeepsWhatOnlyWindowsDoes(int key)
    {
        foreach (var keys in Enum.GetValues<ShortcutKeys>())
        {
            var active = ActiveShortcuts.Get(new ShellTheme { Shortcuts = new ShortcutTheme { Keys = keys } });
            Assert.False(active.ContainsKey(new KeyCombination(Win, key)));
        }
    }

    [Fact]
    public void WhatIsTurnedOffGoesBackToWindows()
    {
        var active = ActiveShortcuts.Get(new ShellTheme { Shortcuts = new ShortcutTheme { WindowControl = false, DockApps = false } });

        Assert.DoesNotContain(ShellShortcut.QuitApp, active.Values);
        Assert.DoesNotContain(ShellShortcut.DockApp1, active.Values);
        Assert.Contains(ShellShortcut.Files, active.Values);
    }

    [Fact]
    public void TheDigitsOpenTheAppsInOrder()
    {
        var active = ActiveShortcuts.Get(new ShellTheme());

        Assert.Equal(ShellShortcut.DockApp1, active[new KeyCombination(Win, '1')]);
        Assert.Equal(ShellShortcut.DockApp9, active[new KeyCombination(Win, '9')]);
    }

    [Theory]
    [InlineData(HeldModifiers.Windows | HeldModifiers.Shift, '3', "Win+Shift+3")]
    [InlineData(HeldModifiers.Windows, 0, "Win")]
    [InlineData(HeldModifiers.Alt, 0x71, "Alt+F2")]
    public void WritesTheKeys(HeldModifiers held, int key, string expected) =>
        Assert.Equal(expected, KeyCombinationText.Get(new KeyCombination(held, key)));
}
