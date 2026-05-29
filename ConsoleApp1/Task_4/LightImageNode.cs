// Task 4: Strategy pattern - Image loading strategy
public interface IImageLoadStrategy
{
    string Load(string href);
}

public class FileSystemImageStrategy : IImageLoadStrategy
{
    public string Load(string href)
    {
        Console.WriteLine($"  [FileSystem] Завантажуємо з диску: {href}");
        return $"[IMG DATA from file: {href}]";
    }
}

public class NetworkImageStrategy : IImageLoadStrategy
{
    public string Load(string href)
    {
        Console.WriteLine($"  [Network] Завантажуємо з мережі: {href}");
        return $"[IMG DATA from network: {href}]";
    }
}

public class LightImageNode
{
    public string Href { get; }
    public string Alt { get; }
    private readonly IImageLoadStrategy _strategy;
    private string? _loadedData;

    public LightImageNode(string href, string alt = "")
    {
        Href = href;
        Alt = alt;
        _strategy = href.StartsWith("http://") || href.StartsWith("https://")
            ? new NetworkImageStrategy()
            : new FileSystemImageStrategy();
    }

    public void LoadImage()
    {
        _loadedData = _strategy.Load(Href);
    }

    public string OuterHTML => $"<img src=\"{Href}\" alt=\"{Alt}\"/>";
    public string LoadedData => _loadedData ?? "not loaded";
}