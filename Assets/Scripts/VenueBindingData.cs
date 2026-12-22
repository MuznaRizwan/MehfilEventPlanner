using System.Collections.Generic;
using Unity.Properties;

public class VenueBindingData
{
    [CreateProperty]
    public List<VenueCardData> Venues { get; set; }
        = new List<VenueCardData>();
}

public class VenueCardData
{
    [CreateProperty]
    public string name { get; set; }

    [CreateProperty]
    public string capacity { get; set; }

    [CreateProperty]
    public string hallRental { get; set; }

    [CreateProperty]
    public string facilities { get; set; }
}