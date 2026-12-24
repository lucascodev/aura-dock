namespace AuraDock.UseCases.Computer.Connectivity.Bluetooth;

// With a code to compare or to type on the device, the answer is only yes or no. Otherwise the person types the code of the device.
public sealed record PairingQuestion(string DeviceName, string Code, bool AsksForCode);
