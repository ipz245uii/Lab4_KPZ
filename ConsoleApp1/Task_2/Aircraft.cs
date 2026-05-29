public class Aircraft
{
    public string Name { get; }
    public bool IsTakingOff { get; set; }
    private readonly ICommandCentre _commandCentre;

    public Aircraft(string name, ICommandCentre commandCentre)
    {
        Name = name;
        _commandCentre = commandCentre;
    }

    public void Land()
    {
        Console.WriteLine($"Aircraft {Name} is requesting landing.");
        bool success = _commandCentre.RequestLanding(this);
        if (success)
            Console.WriteLine($"Aircraft {Name} has landed.");
        else
            Console.WriteLine($"Aircraft {Name} could not land — all runways busy.");
    }

    public void TakeOff()
    {
        Console.WriteLine($"Aircraft {Name} is taking off.");
        _commandCentre.NotifyTakeOff(this);
        Console.WriteLine($"Aircraft {Name} has taken off.");
    }
}