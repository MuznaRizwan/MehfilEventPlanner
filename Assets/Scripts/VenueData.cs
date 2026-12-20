using System;

[Serializable]
public class VenueData
{
    public string name;
    public int capacity;
    public PackageData[] packages;
}

[Serializable]
public class PackageData
{
    public string name;

    public string[] otherFacilities;

    public ServiceData hall;
    public ServiceData catering;
    public ServiceData decor;
    public ServiceData music;
}

[Serializable]
public class ServiceData
{
    public float cost;
    public string[] facilities;
}