namespace AuraDock.UseCases.Computer.Connectivity.Adapters;

public interface IProxyControl
{
    ProxySettings Read();
    void Write(ProxySettings settings);
}
