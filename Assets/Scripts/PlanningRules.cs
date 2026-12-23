// The win and lose rules. VenueManager passes in the numbers when it builds the rules.
public class PlanningRules
{
    public int Budget { get; }
    public int MinimumGuests { get; }

    public PlanningRules(int budget, int minimumGuests)
    {
        Budget = budget;
        MinimumGuests = minimumGuests;
    }

    public bool IsWithinBudget(EventPlan plan) => plan.Total <= Budget;

    public bool HasEnoughGuests(EventPlan plan) => plan.Guests >= MinimumGuests;

    public bool IsWin(EventPlan plan) => IsWithinBudget(plan) && HasEnoughGuests(plan);
}
