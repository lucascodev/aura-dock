namespace AuraDock.Desktop.Features.Preferences;

// One page of the settings. To add another one, write a class with this and put it in the catalog.
internal interface IPreferencePage
{
    PreferencePage Create();
}
