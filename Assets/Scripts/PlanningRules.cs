using System;
using UnityEngine;

// The win and lose rules. Change the numbers on the VenueManager object in the Inspector.
[Serializable]
public class PlanningRules
{
    [Min(1)] public int budget = 1200000;
    [Min(1)] public int minimumGuests = 250;

    public bool IsWithinBudget(EventPlan plan) => plan.Total <= budget;

    public bool HasEnoughGuests(EventPlan plan) => plan.Guests >= minimumGuests;

    public bool IsWin(EventPlan plan) => IsWithinBudget(plan) && HasEnoughGuests(plan);
}
