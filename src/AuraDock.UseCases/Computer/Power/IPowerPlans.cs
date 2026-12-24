namespace AuraDock.UseCases.Computer.Power;

public interface IPowerPlans
{
    // Null when this Windows does not offer the choice.
    PowerMode? GetMode();
    void SetMode(PowerMode mode);
    IReadOnlyList<PowerPlan> GetPlans();
    void SetPlan(PowerPlan plan);
}
