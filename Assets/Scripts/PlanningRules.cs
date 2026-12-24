// The win and lose rules, and the score. VenueManager passes in the numbers when it builds the rules.
public class PlanningRules
{
    public const int PointsPerGuest = 10;
    public const int RupeesPerPoint = 2000;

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

    // More guests and more money left both help. Losing plans score 0.
    public int Score(EventPlan plan)
    {
        if (!IsWin(plan))
            return 0;

        int moneyPoints = (int)((Budget - plan.Total) / RupeesPerPoint);
        return plan.Guests * PointsPerGuest + moneyPoints;
    }
}
