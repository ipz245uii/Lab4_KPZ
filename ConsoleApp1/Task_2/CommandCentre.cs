namespace Task2;

public class CommandCentre : ICommandCentre
{
    private readonly List<Runway> _runways = new();
    private readonly Dictionary<string, Runway> _aircraftRunway = new();

    public CommandCentre(IEnumerable<Runway> runways)
    {
        _runways.AddRange(runways);
    }

    public bool RequestLanding(Aircraft aircraft)
    {
        var freeRunway = _runways.FirstOrDefault(r => !r.IsBusy);
        if (freeRunway == null) return false;

        freeRunway.Occupy();
        _aircraftRunway[aircraft.Name] = freeRunway;
        return true;
    }

    public void NotifyTakeOff(Aircraft aircraft)
    {
        if (_aircraftRunway.TryGetValue(aircraft.Name, out var runway))
        {
            runway.Free();
            _aircraftRunway.Remove(aircraft.Name);
        }
    }
}