namespace Task2;

public class Runway
{
    public Guid Id { get; } = Guid.NewGuid();
    public bool IsBusy { get; private set; }

    public void Occupy()
    {
        IsBusy = true;
        Console.WriteLine($"Runway {Id} is now BUSY (red).");
    }

    public void Free()
    {
        IsBusy = false;
        Console.WriteLine($"Runway {Id} is now FREE (green).");
    }
}