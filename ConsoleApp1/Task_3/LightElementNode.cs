// Task 3: Observer pattern - EventListener implementation
public abstract class LightNode
{
    public abstract string OuterHTML { get; }
    public abstract string InnerHTML { get; }
}

public class LightTextNode : LightNode
{
    private readonly string _text;
    public LightTextNode(string text) => _text = text;
    public override string OuterHTML => _text;
    public override string InnerHTML => _text;
}

public enum DisplayType { Block, Inline }
public enum ClosingType { Single, WithClosing }

public delegate void HtmlEventHandler(string eventName, LightElementNode sender);

public class LightElementNode : LightNode
{
    public string TagName { get; }
    public DisplayType Display { get; }
    public ClosingType Closing { get; }
    public List<string> CssClasses { get; }

    private readonly List<LightNode> _children = new();
    private readonly Dictionary<string, List<HtmlEventHandler>> _listeners = new();

    public int ChildCount => _children.Count;

    public LightElementNode(string tagName, DisplayType display,
                            ClosingType closing, List<string>? cssClasses = null)
    {
        TagName = tagName;
        Display = display;
        Closing = closing;
        CssClasses = cssClasses ?? new();
    }

    public void AddChild(LightNode child) => _children.Add(child);

    public void AddEventListener(string eventName, HtmlEventHandler handler)
    {
        if (!_listeners.ContainsKey(eventName))
            _listeners[eventName] = new List<HtmlEventHandler>();
        _listeners[eventName].Add(handler);
    }

    public void RemoveEventListener(string eventName, HtmlEventHandler handler)
    {
        if (_listeners.ContainsKey(eventName))
            _listeners[eventName].Remove(handler);
    }

    public void DispatchEvent(string eventName)
    {
        Console.WriteLine($"[Event] '{eventName}' fired on <{TagName}>");
        if (_listeners.TryGetValue(eventName, out var handlers))
            foreach (var h in handlers)
                h(eventName, this);
        else
            Console.WriteLine($"  No listeners for '{eventName}'.");
    }

    public override string InnerHTML
    {
        get
        {
            var sb = new System.Text.StringBuilder();
            foreach (var c in _children) sb.Append(c.OuterHTML);
            return sb.ToString();
        }
    }

    public override string OuterHTML
    {
        get
        {
            string cls = CssClasses.Count > 0
                ? $" class=\"{string.Join(" ", CssClasses)}\""
                : "";
            return Closing == ClosingType.Single
                ? $"<{TagName}{cls}/>"
                : $"<{TagName}{cls}>{InnerHTML}</{TagName}>";
        }
    }
}