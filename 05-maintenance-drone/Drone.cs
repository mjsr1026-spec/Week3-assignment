public class Drone
{
    public string Name { get; set; }
    public int FlightHours { get; set; }

    public Drone(string name, int flightHours)
    {
        Name = name;
        FlightHours = flightHours;
    }

    public string Describe()
    {
        // TODO
        return $"Drone name: {Name}, FlightHours: {FlightHours}";
    }

    public bool NeedsService()
    {
        // TODO
        if(FlightHours>=100)
        {
            return true;
        }
        else
        {
        return false;
        }
    }
}
