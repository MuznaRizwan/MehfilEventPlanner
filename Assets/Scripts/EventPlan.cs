using System;
using System.Collections.Generic;

public enum PackageType
{
    Catering,
    Decor,
    Music
}

// The player's current choices and what they cost.
public class EventPlan
{
    public const int StartingGuests = 100;
    public const int MinGuests = 10;

    public static readonly PackageType[] AllPackages =
        (PackageType[])Enum.GetValues(typeof(PackageType));

    private readonly HashSet<PackageType> packages = new HashSet<PackageType>();

    public VenueData Venue { get; private set; }
    public int Guests { get; private set; } = StartingGuests;

    // The plan can be judged once it has a venue and all three packages.
    public bool IsComplete => Venue != null && packages.Count == AllPackages.Length;

    public float Total
    {
        get
        {
            if (Venue == null)
                return 0;

            float total = Venue.MainPackage.hall.cost;

            foreach (PackageType type in packages)
                total += CostOf(type);

            return total;
        }
    }

    public void SelectVenue(VenueData venue)
    {
        Venue = venue;
        SetGuests(Guests);
    }

    public bool Has(PackageType type) => packages.Contains(type);

    public void Toggle(PackageType type)
    {
        if (!packages.Remove(type))
            packages.Add(type);
    }

    // Guests can never go above the capacity of the chosen venue.
    public void SetGuests(int guests)
    {
        int max = Venue != null ? Venue.capacity : guests;
        Guests = Math.Min(Math.Max(guests, MinGuests), max);
    }

    public ServiceData ServiceFor(PackageType type)
    {
        PackageData package = Venue.MainPackage;

        switch (type)
        {
            case PackageType.Catering: return package.catering;
            case PackageType.Decor: return package.decor;
            default: return package.music;
        }
    }

    // Catering is priced per person. Decor and music are flat prices.
    public float CostOf(PackageType type)
    {
        float cost = ServiceFor(type).cost;
        return type == PackageType.Catering ? cost * Guests : cost;
    }
}
