namespace AuraDock.UseCases.Computer.Power;

public interface IPowerTimeouts
{
    // Zero minutes means never.
    int GetMinutes(PowerTimeout timeout);
    void SetMinutes(PowerTimeout timeout, int minutes);
}
