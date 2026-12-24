using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;

// Connects the UI screens to the plan, the rules and the state machine.
public class VenueManager : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;

    [Header("Rules")]
    [SerializeField, Min(1)] private int budget = 1200000;
    [SerializeField, Min(1)] private int minimumGuests = 250;

    private readonly PlanningStateMachine stateMachine = new PlanningStateMachine();
    private readonly Dictionary<PlanningState, VisualElement> screens =
        new Dictionary<PlanningState, VisualElement>();

    private PlanningRules rules;
    private EventPlan plan = new EventPlan();
    private SavedPlan best;
    private List<VenueData> venues;
    private VenueBindingData bindingData;

    private VisualElement root;
    private ListView venueList;

    void Start()
    {
        if (uiDocument == null)
        {
            Debug.LogError("Assign the UI Document in Inspector!");
            return;
        }

        root = uiDocument.rootVisualElement;
        venueList = root.Q<ListView>("venue-list");

        if (venueList == null)
        {
            Debug.LogError("Could not find venue-list! The UI Document should use VenuePlanner.uxml.");
            return;
        }

        rules = new PlanningRules(budget, minimumGuests);
        venues = VenueLoader.Load();
        best = BestPlanStore.Load(venues, rules);

        ConnectScreens();
        ConnectVenueList();
        ConnectPlanControls();

        stateMachine.StateChanged += OnStateChanged;
        OnStateChanged(stateMachine.Current);
    }

    // ---------- States ----------

    void ConnectScreens()
    {
        screens[PlanningState.Menu] = root.Q("menu-screen");
        screens[PlanningState.Planning] = root.Q("planning-screen");
        screens[PlanningState.Result] = root.Q("result-screen");
        screens[PlanningState.Restart] = root.Q("restart-screen");

        root.Q<Button>("start-button").clicked += () => stateMachine.TryGoTo(PlanningState.Planning);
        root.Q<Button>("load-best-button").clicked += LoadBestPlan;
        root.Q<Button>("confirm-button").clicked += () => stateMachine.TryGoTo(PlanningState.Result);
        root.Q<Button>("restart-button").clicked += () => stateMachine.TryGoTo(PlanningState.Restart);
        root.Q<Button>("plan-again-button").clicked += () => stateMachine.TryGoTo(PlanningState.Planning);
        root.Q<Button>("menu-button").clicked += () => stateMachine.TryGoTo(PlanningState.Menu);

        string goal = "Budget: " + Rupees(rules.Budget)
            + "     Guests needed: at least " + rules.MinimumGuests;
        root.Q<Label>("menu-goal").text = goal;
        root.Q<Label>("restart-goal").text = goal;
    }

    void OnStateChanged(PlanningState state)
    {
        foreach (KeyValuePair<PlanningState, VisualElement> screen in screens)
        {
            screen.Value.style.display =
                screen.Key == state ? DisplayStyle.Flex : DisplayStyle.None;
        }

        if (state == PlanningState.Menu)
            RefreshMenu();
        else if (state == PlanningState.Planning)
            RefreshPlanning();
        else if (state == PlanningState.Result)
            ShowResult();
        else if (state == PlanningState.Restart)
            plan = new EventPlan();
    }

    // ---------- Menu screen ----------

    void RefreshMenu()
    {
        bool hasBest = best != null;

        root.Q<Label>("menu-best").text = hasBest
            ? "Best score: " + Number(best.score) + "     " + best.venue + ", "
                + best.guests + " guests, " + Rupees(best.total)
            : "No best plan yet. Win once to save one.";
        root.Q<Button>("load-best-button").style.display =
            hasBest ? DisplayStyle.Flex : DisplayStyle.None;
    }

    void LoadBestPlan()
    {
        plan = best.ToPlan(venues);
        stateMachine.TryGoTo(PlanningState.Planning);
    }

    // ---------- Planning screen ----------

    void ConnectVenueList()
    {
        bindingData = new VenueBindingData();

        foreach (VenueData venue in venues)
        {
            bindingData.Venues.Add(new VenueCardData
            {
                name = venue.name,
                capacity = "Guest Capacity: " + venue.capacity,
                hallRental = "Hall Rental: " + Rupees(venue.MainPackage.hall.cost),
                facilities = Join(venue.MainPackage.otherFacilities)
            });
        }

        venueList.itemsSource = bindingData.Venues;

        // Cards are reused while scrolling, so each button remembers its current row.
        venueList.makeItem = () =>
        {
            VisualElement card = venueList.itemTemplate.Instantiate();
            Button button = card.Q<Button>("select-button");
            button.clicked += () =>
            {
                plan.SelectVenue(venues[(int)button.userData]);
                RefreshPlanning();
            };
            return card;
        };

        venueList.bindItem = (element, index) =>
        {
            VenueCardData venue = bindingData.Venues[index];
            bool selected = venues[index] == plan.Venue;

            element.Q<Label>("venue-name").text = venue.name;
            element.Q<Label>("venue-capacity").text = venue.capacity;
            element.Q<Label>("venue-cost").text = venue.hallRental;
            element.Q<Label>("venue-facilities").text = venue.facilities;
            element.Q("venue-card").EnableInClassList("selected", selected);

            Button button = element.Q<Button>("select-button");
            button.userData = index;
            button.text = selected ? "Selected" : "Select Venue";
        };

        venueList.Rebuild();
    }

    void ConnectPlanControls()
    {
        foreach (PackageType type in EventPlan.AllPackages)
        {
            VisualElement card = PackageCard(type);
            card.Q<Label>("package-name").text = type.ToString();
            card.Q<Button>("package-button").clicked += () =>
            {
                plan.Toggle(type);
                RefreshPlanning();
            };
        }

        ConnectGuestButton("guests-minus-50", -50);
        ConnectGuestButton("guests-minus-10", -10);
        ConnectGuestButton("guests-plus-10", 10);
        ConnectGuestButton("guests-plus-50", 50);
    }

    void ConnectGuestButton(string buttonName, int change)
    {
        root.Q<Button>(buttonName).clicked += () =>
        {
            plan.SetGuests(plan.Guests + change);
            RefreshPlanning();
        };
    }

    void RefreshPlanning()
    {
        bool hasVenue = plan.Venue != null;

        venueList.RefreshItems();

        foreach (PackageType type in EventPlan.AllPackages)
            RefreshPackageCard(type, hasVenue);

        root.Q("guest-controls").SetEnabled(hasVenue);
        root.Q<Label>("guest-count").text = plan.Guests.ToString();
        root.Q<Label>("guest-hint").text = hasVenue
            ? "Need " + rules.MinimumGuests + " or more. This venue holds " + plan.Venue.capacity + "."
            : "Need " + rules.MinimumGuests + " or more.";

        RefreshBudgetBar();

        root.Q<Button>("confirm-button").SetEnabled(plan.IsComplete);
        root.Q<Label>("confirm-hint").text = !hasVenue
            ? "Select a venue to begin."
            : plan.IsComplete ? "Ready when you are." : "Add catering, decor and music to finish the plan.";
    }

    void RefreshPackageCard(PackageType type, bool hasVenue)
    {
        VisualElement card = PackageCard(type);
        Label price = card.Q<Label>("package-price");
        Label facilities = card.Q<Label>("package-facilities");
        Button button = card.Q<Button>("package-button");
        bool added = plan.Has(type);

        card.Q("package-card").EnableInClassList("selected", added);
        button.SetEnabled(hasVenue);
        button.text = added ? "Remove" : "Add";

        if (!hasVenue)
        {
            price.text = "Select a venue to see the price";
            facilities.text = "";
            return;
        }

        ServiceData service = plan.ServiceFor(type);

        price.text = type == PackageType.Catering
            ? Rupees(service.cost) + " x " + plan.Guests + " guests = " + Rupees(plan.CostOf(type))
            : Rupees(service.cost);
        facilities.text = Join(service.facilities);
    }

    void RefreshBudgetBar()
    {
        float total = plan.Total;
        float left = rules.Budget - total;
        bool overBudget = !rules.IsWithinBudget(plan);

        VisualElement fill = root.Q("budget-fill");
        fill.style.width = Length.Percent(Mathf.Clamp01(total / rules.Budget) * 100);
        fill.EnableInClassList("over-budget", overBudget);

        root.Q<Label>("budget-total").text =
            "Total: " + Rupees(total) + " of " + Rupees(rules.Budget);

        Label leftLabel = root.Q<Label>("budget-left");
        leftLabel.text = overBudget
            ? Rupees(-left) + " over budget"
            : Rupees(left) + " left";
        leftLabel.EnableInClassList("bad-text", overBudget);
    }

    // ---------- Result screen ----------

    void ShowResult()
    {
        bool win = rules.IsWin(plan);
        bool withinBudget = rules.IsWithinBudget(plan);
        bool enoughGuests = rules.HasEnoughGuests(plan);
        float difference = Mathf.Abs(rules.Budget - plan.Total);

        Label title = root.Q<Label>("result-title");
        title.text = win ? "YOU WIN" : "YOU LOSE";
        title.EnableInClassList("good-text", win);
        title.EnableInClassList("bad-text", !win);

        root.Q<Label>("result-message").text = win
            ? "Your mehfil at " + plan.Venue.name + " is ready to celebrate!"
            : "This plan for " + plan.Venue.name + " won't work.";

        SetResultLine("result-budget", withinBudget,
            "Budget: spent " + Rupees(plan.Total) + " of " + Rupees(rules.Budget) + ", "
            + Rupees(difference) + (withinBudget ? " left" : " over"));

        SetResultLine("result-guests", enoughGuests,
            "Guests: invited " + plan.Guests + ", needed at least " + rules.MinimumGuests);

        ShowScore(win);
    }

    void ShowScore(bool win)
    {
        int score = rules.Score(plan);
        bool newBest = win && (best == null || score > best.score);

        if (newBest)
            best = BestPlanStore.Save(plan, score);

        string text = "Score: " + Number(score);

        if (newBest)
            text += "     New best! Your plan is saved.";
        else if (best != null)
            text += "     Best: " + Number(best.score);

        root.Q<Label>("result-score").text = text;
    }

    void SetResultLine(string labelName, bool passed, string text)
    {
        Label label = root.Q<Label>(labelName);
        label.text = (passed ? "PASSED   " : "FAILED   ") + text;
        label.EnableInClassList("good-text", passed);
        label.EnableInClassList("bad-text", !passed);
    }

    // ---------- Helpers ----------

    VisualElement PackageCard(PackageType type) => root.Q(type.ToString().ToLowerInvariant() + "-card");

    static string Number(float amount) => amount.ToString("N0", CultureInfo.InvariantCulture);

    static string Rupees(float amount) => "Rs. " + Number(amount);

    static string Join(string[] items) => items == null ? "" : string.Join(", ", items);
}
