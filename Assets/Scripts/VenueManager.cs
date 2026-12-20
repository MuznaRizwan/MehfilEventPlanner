using UnityEngine;
using UnityEngine.UIElements;
using Unity.Properties;
using System.Collections.Generic;
using System.Globalization;

public class VenueManager : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;

    [System.Serializable]
    private class VenueListWrapper
    {
        public VenueData[] venues;
    }

    private VenueBindingData bindingData;

    void Start()
    {
        LoadVenues();
    }

    void LoadVenues()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>("venues");

        if (jsonFile == null)
        {
            Debug.LogError("venues.json not found!");
            return;
        }

        string wrappedJson = "{\"venues\":" + jsonFile.text + "}";

        VenueListWrapper wrapper =
            JsonUtility.FromJson<VenueListWrapper>(wrappedJson);

        if (wrapper == null || wrapper.venues == null)
        {
            Debug.LogError("Could not read venue data!");
            return;
        }

        bindingData = new VenueBindingData();

        foreach (VenueData venue in wrapper.venues)
        {
            float hallCost = 0;

            if (venue.packages != null && venue.packages.Length > 0
                && venue.packages[0].hall != null)
            {
                hallCost = venue.packages[0].hall.cost;
            }

            VenueCardData card = new VenueCardData
            {
                name = venue.name,
                capacity = "Guest Capacity: " + venue.capacity,
                hallRental = "Hall Rental: Rs. " +
                    hallCost.ToString("N0", CultureInfo.InvariantCulture)
            };

            bindingData.Venues.Add(card);
        }

        ConnectListView();
    }

void ConnectListView()
{
    if (uiDocument == null)
    {
        Debug.LogError("Assign the UI Document in Inspector!");
        return;
    }

    ListView venueList =
        uiDocument.rootVisualElement.Q<ListView>("venue-list");

    if (venueList == null)
    {
        Debug.LogError("Could not find venue-list!");
        return;
    }

    // Give the ListView all five venue records.
    venueList.itemsSource = bindingData.Venues;

    // Assign the correct venue information to each card.
    venueList.bindItem = (element, index) =>
    {
        VenueCardData venue = bindingData.Venues[index];

        element.Q<Label>("venue-name").text = venue.name;
        element.Q<Label>("venue-capacity").text = venue.capacity;
        element.Q<Label>("venue-cost").text = venue.hallRental;
    };

    venueList.Rebuild();

    Debug.Log("All venue cards populated successfully!");
}
}