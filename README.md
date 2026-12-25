# MehfilEventPlanner
A Unity-based wedding budget and venue planner simulation game built for Ezitech software house game development internship. 
Core gameplay:

- Browse different venues
- Compare different venue prices and guest capacities
- Explore different wedding packages
- Plan within a specified budget
- View planning results and a score for each winning plan
- Keep the best plan and score after closing the game

**Play it in the browser:** https://muznarizwan.github.io/MehfilEventPlanner/

**Where things are:** the built game is on the [`gh-pages` branch](https://github.com/MuznaRizwan/MehfilEventPlanner/tree/gh-pages), and this `main` branch holds the Unity source.

**Watch the demo:** [Docs/demo.mp4](Docs/demo.mp4) (2 min 9 s)

All venues, prices and facilities in the game are generated sample data. They are not real businesses or real quotes.

## How to play

1. Open the [web version](https://muznarizwan.github.io/MehfilEventPlanner/). To run it in Unity instead, open the project in Unity 6000.4.1f1, open `Assets/Scenes/VenueSelection.unity` and press Play.
2. Press **Start Planning**.
3. Select a venue, add catering, decor and music, and set the number of guests. The total and the budget bar update with every change.
4. Press **Confirm Plan** to see the result and the score, then **Restart** to try again.
5. The menu shows your best plan and score. Press **Load Best Plan** to open that plan and try to improve it.

## Demo walkthrough

This takes about two minutes. The recording shows steps 1 to 5.

1. Press **Start Planning** and select **The Grand Marquee**. Add all three packages and raise the guests to 250. The total is Rs. 1,380,000, so **Confirm Plan** gives YOU LOSE and a score of 0.
2. Press **Restart**, then **Plan Again**. Select **Pearl Garden Banquet**, add all three packages and raise the guests to 250. This wins with a score of 2,752 and is saved as the best plan.
3. Press **Restart**, then **Main Menu**. The best plan and score are on the menu.
4. Reload the page. They are still there.
5. Press **Load Best Plan**, switch to **Royal Pearl Banquet** and raise the guests to 330. This wins with a score of 3,302, a new best.
6. Close the browser and open the game again. The new best is still there.

## States

A state machine (`Assets/Scripts/PlanningStateMachine.cs`) controls which screen is showing.

```mermaid
stateDiagram-v2
    [*] --> Menu
    Menu --> Planning: Start Planning / Load Best Plan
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
- **Score:** 10 points for each guest, plus 1 point for every Rs. 2,000 left in the budget. Losing plans score 0.

To change the budget or the guest target, select the VenueManager object in the scene and edit **Budget** and **Minimum Guests** under **Rules** in the Inspector, then press Play.

## Saving

When a winning plan beats the best score, the web version saves the venue, guests, total and score in IndexedDB, the browser's own storage. It loads them again when the game starts.

- A browser game can't write to the computer's disk. The code writes `best-plan.json` to Unity's in-memory file system, then `Assets/Plugins/WebGL/SaveFiles.jslib` copies it to IndexedDB so it is still there after a reload.
- Another browser or device has its own best plan, and clearing the site data removes it.
- In the Unity Editor there is no IndexedDB, so `best-plan.json` is a normal file in the `Application.persistentDataPath` folder.
- If the save is damaged, or the prices or rules have changed so the plan no longer earns that score, the game ignores it and starts without a best plan.

The code is in `Assets/Scripts/BestPlanStore.cs`.

## Build for the web

1. In Unity, choose **Mehfil > Build For Web**. The build goes to `Build/Web`, which is not committed to `main`.
2. To test it locally, run `python -m http.server 8000 -d Build/Web` and open http://localhost:8000. Opening `index.html` directly doesn't work.
3. To publish it, copy the contents of `Build/Web` to the `gh-pages` branch and push. GitHub Pages serves that branch.

## Venue data

The game's venues are generated sample data. To generate sample data for five venues, run this from the project folder:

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
![Menu with the best plan after a reload](Screenshots/best-plan.png)

## Recording

[Watch the demo](Docs/demo.mp4) (2 min 9 s). It shows the web build running in Chrome: a loss, a restart, a win, the best score still there after a page reload, and a better plan. The clicks are scripted so the steps match the walkthrough above.

The earlier [planning loop recording](Docs/gameplay.mp4) (52 seconds) shows each way to lose.
