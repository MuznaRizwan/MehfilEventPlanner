# MehfilEventPlanner
A Unity-based wedding budget and venue planner simulation game built for Ezitech software house game development internship. 
Core gameplay:

- Browse different venues
- Compare different venue prices and guest capacities
- Explore different wedding packages
- Plan within a specified budget
- View planning results

Planned features (not built yet):

- Scores for each plan
- Save and reload the player's best wedding plans

## How to play

1. Open the project in Unity 6000.4.1f1, open `Assets/Scenes/VenueSelection.unity` and press Play.
2. Press **Start Planning**.
3. Select a venue, add catering, decor and music, and set the number of guests. The total and the budget bar update with every change.
4. Press **Confirm Plan** to see the result, then **Restart** to try again.

## States

A state machine (`Assets/Scripts/PlanningStateMachine.cs`) controls which screen is showing.

```mermaid
stateDiagram-v2
    [*] --> Menu
    Menu --> Planning: Start Planning
    Planning --> Result: Confirm Plan
    Result --> Restart: Restart
    Restart --> Planning: Plan Again
    Restart --> Menu: Main Menu
```

The reasons behind the design are in [Docs/planning-loop.md](Docs/planning-loop.md).

## Rules

- **Win:** the total is Rs. 1,200,000 or less, and there are at least 250 guests.
- **Lose:** the total is over the budget, there are fewer than 250 guests, or both.
- Total = hall rental + catering price x guests + decor + music.
- Guests can't go above the capacity of the venue.
- A plan needs a venue and all three packages before it can be confirmed.

To change the budget or the guest target, select the VenueManager object in the scene and edit **Budget** and **Minimum Guests** under **Rules** in the Inspector, then press Play.

## Venue data

To generate sample data for five venues, run this from the project folder:

```bash
python Scripts/add_venue.py
```

The script saves the venues to `Data/venues.json`, replacing the file if it already exists, and prints:

```text
Sample venue data generated successfully!
Number of venues: 5
Saved to: <project folder>/Data/venues.json
```

The game reads its venues from `Assets/Resources/venues.json`, so running the script doesn't change the game. To change a venue or a price in the game, edit that file.

## Screenshots

![Planning screen](Screenshots/planning.png)
![Win screen](Screenshots/win.png)
![Lose screen](Screenshots/lose.png)

## Recording

[Watch the gameplay recording](Docs/gameplay.mp4) (52 seconds). It shows a win, a loss for going over budget, a loss for too few guests and a loss for both, with a restart after each.
