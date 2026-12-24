namespace AuraDock.UseCases.Computer.Connectivity.Radios;

public interface IRadioControl
{
    Task<IReadOnlyList<RadioSwitch>> GetAsync();
    Task SetAsync(RadioType type, bool isOn);
}
