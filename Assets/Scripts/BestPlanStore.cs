using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

// What the save file holds. A winning plan always has all three packages, so they aren't listed.
[Serializable]
public class SavedPlan
{
    public string venue;
    public int guests;
    public float total;
    public int score;

    // Rebuilds the full plan. Returns null if the venue is no longer in the game.
    public EventPlan ToPlan(List<VenueData> venues)
    {
        VenueData match = venues.Find(v => v.name == venue);

        if (match == null)
            return null;

        EventPlan plan = new EventPlan();
        plan.SelectVenue(match);
        plan.SetGuests(guests);

        foreach (PackageType type in EventPlan.AllPackages)
            plan.Toggle(type);

        return plan;
    }
}

// Keeps the player's best winning plan and its score in best-plan.json.
public static class BestPlanStore
{
    private static string FilePath => Path.Combine(Application.persistentDataPath, "best-plan.json");

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void SyncSaveFiles();
#else
    private static void SyncSaveFiles() { }
#endif

    public static SavedPlan Save(EventPlan plan, int score)
    {
        SavedPlan saved = new SavedPlan
        {
            venue = plan.Venue.name,
            guests = plan.Guests,
            total = plan.Total,
            score = score
        };

        try
        {
            File.WriteAllText(FilePath, JsonUtility.ToJson(saved, true));
            SyncSaveFiles();
        }
        catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
        {
            Debug.LogWarning("The best plan could not be saved: " + e.Message);
        }

        return saved;
    }

    // Returns null if there is no save file, or if the plan in it no longer earns the saved score.
    // That happens when the prices or rules have changed, so old and new scores can't be compared.
    public static SavedPlan Load(List<VenueData> venues, PlanningRules rules)
    {
        if (!File.Exists(FilePath))
            return null;

        try
        {
            SavedPlan saved = JsonUtility.FromJson<SavedPlan>(File.ReadAllText(FilePath));
            EventPlan plan = saved?.ToPlan(venues);
            bool valid = plan != null && rules.IsWin(plan) && rules.Score(plan) == saved.score;
            return valid ? saved : null;
        }
        catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is ArgumentException)
        {
            Debug.LogWarning("The save file could not be read, so it was ignored: " + e.Message);
            return null;
        }
    }
}
