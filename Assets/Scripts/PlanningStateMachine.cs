using System;

public enum PlanningState
{
    Menu,
    Planning,
    Result,
    Restart
}

// Holds the current state and only allows the moves drawn in Docs/planning-loop.md.
public class PlanningStateMachine
{
    public PlanningState Current { get; private set; } = PlanningState.Menu;

    public event Action<PlanningState> StateChanged;

    public bool TryGoTo(PlanningState next)
    {
        if (!CanGoTo(next))
            return false;

        Current = next;
        StateChanged?.Invoke(next);
        return true;
    }

    private bool CanGoTo(PlanningState next)
    {
        switch (Current)
        {
            case PlanningState.Menu:
                return next == PlanningState.Planning;
            case PlanningState.Planning:
                return next == PlanningState.Result;
            case PlanningState.Result:
                return next == PlanningState.Restart;
            case PlanningState.Restart:
                return next == PlanningState.Planning || next == PlanningState.Menu;
            default:
                return false;
        }
    }
}
