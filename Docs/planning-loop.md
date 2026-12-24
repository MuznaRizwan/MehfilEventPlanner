# Planning loop note

## States

```mermaid
stateDiagram-v2
    [*] --> Menu
    Menu --> Planning: Start Planning / Load Best Plan
    Planning --> Result: Confirm Plan
    Result --> Restart: Restart
    Restart --> Planning: Plan Again
    Restart --> Menu: Main Menu
```

| State | What the player sees | What happens on entry |
| --- | --- | --- |
| Menu | The goal, the best plan and score, Start Planning and Load Best Plan | The best plan is shown, if there is one |
| Planning | Venue cards, package cards, guest buttons and the budget bar | The screen is refreshed from the current plan |
| Result | YOU WIN or YOU LOSE, with a line for each rule and the score | The rules judge and score the plan, and a new best is saved |
| Restart | Plan Again or Main Menu | The old plan is cleared |

## What was done and why

- **State machine:** `PlanningStateMachine` lists the allowed moves in one place, so the game can't jump from the menu to a result, for example. Each state shows one screen.
- **One scene:** all four screens are in `VenuePlanner.uxml`. The screens share the same plan, so nothing has to be passed between scenes.
- **Plan and rules apart from the UI:** `EventPlan` adds up the cost and `PlanningRules` decides win or lose. The screens only display the answer.
- **Rule numbers set in the Inspector:** the budget and guest target are fields on `VenueManager`, which passes them to `PlanningRules` when the game starts. There is one place to edit them, and the rules can't be built without them.
- **Packages:** Confirm Plan stays disabled until there is a venue plus catering, decor and music. Otherwise an empty hall with 250 guests would win.
- **Score:** guests count for more than money left, so the best plan is not simply the cheapest one. Pearl Garden filled to 300 guests scores 3,212, but Royal Pearl with 330 guests scores 3,302.
- **Save file:** only the best winning plan is kept. The web version keeps it in IndexedDB: `best-plan.json` is written in memory, and `SaveFiles.jslib` copies it to IndexedDB straight away, otherwise a reload would lose it.
- **Budget of Rs. 1,200,000 and 250 guests:** these make the venue choice matter. With all packages and exactly 250 guests:

| Venue | Holds | Cost at 250 guests | Can it win? |
| --- | --- | --- | --- |
| Pearl Garden Banquet | 300 | Rs. 695,000 | Yes, easily |
| Royal Pearl Banquet | 500 | Rs. 1,020,000 | Yes |
| Crystal Palace Events | 600 | Rs. 1,195,000 | Yes, with Rs. 5,000 left |
| The Grand Marquee | 800 | Rs. 1,380,000 | No, over budget |
| Rosewood Community Hall | 200 | Not possible | No, too small |
