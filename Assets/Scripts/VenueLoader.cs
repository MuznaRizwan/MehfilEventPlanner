using System;
using System.Collections.Generic;
using UnityEngine;

// Reads Assets/Resources/venues.json.
public static class VenueLoader
{
    [Serializable]
    private class VenueListWrapper
    {
        public VenueData[] venues;
    }

    public static List<VenueData> Load()
    {
        List<VenueData> venues = new List<VenueData>();
        TextAsset jsonFile = Resources.Load<TextAsset>("venues");

        if (jsonFile == null)
        {
            Debug.LogError("venues.json not found!");
            return venues;
        }

        // C# names can't contain a hyphen, so rename this key to match PackageData.
        string json = jsonFile.text.Replace("\"other-facilities\"", "\"otherFacilities\"");

        VenueListWrapper wrapper =
            JsonUtility.FromJson<VenueListWrapper>("{\"venues\":" + json + "}");

        if (wrapper == null || wrapper.venues == null)
        {
            Debug.LogError("Could not read venue data!");
            return venues;
        }

        foreach (VenueData venue in wrapper.venues)
        {
            if (venue.packages == null || venue.packages.Length == 0)
            {
                Debug.LogWarning(venue.name + " has no package prices, so it was skipped.");
                continue;
            }

            venues.Add(venue);
        }

        return venues;
    }
}
