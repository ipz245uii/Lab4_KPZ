public class TextDocument
{
    public string Content { get; set; }
    public string FontName { get; set; }
    public int FontSize { get; set; }

    public TextDocument(string content = "", string fontName = "Arial", int fontSize = 12)
    {
        Content = content;
        FontName = fontName;
        FontSize = fontSize;
    }

    public override string ToString() =>
        $"Content: \"{Content}\" | Font: {FontName} {FontSize}pt";
}

public class TextDocumentMemento
{
    private readonly string _content;
    private readonly string _fontName;
    private readonly int _fontSize;
    public DateTime SavedAt { get; } = DateTime.Now;

    internal TextDocumentMemento(string content, string fontName, int fontSize)
    {
        _content = content;
        _fontName = fontName;
        _fontSize = fontSize;
    }

    internal TextDocument Restore() =>
        new TextDocument(_content, _fontName, _fontSize);
}

public class TextEditor
{
    private TextDocument _document = new();

    public void Type(string text)
    {
        _document.Content += text;
        Console.WriteLine($"  Введено: \"{text}\"");
    }

    public void SetFont(string fontName, int fontSize)
    {
        _document.FontName = fontName;
        _document.FontSize = fontSize;
        Console.WriteLine($"  Шрифт: {fontName} {fontSize}pt");
    }

    public TextDocumentMemento Save()
    {
        Console.WriteLine($"  💾 Збережено: {_document}");
        return new TextDocumentMemento(_document.Content, _document.FontName, _document.FontSize);
    }

    public void Restore(TextDocumentMemento memento)
    {
        _document = memento.Restore();
        Console.WriteLine($"  ↩️  Відновлено ({memento.SavedAt:HH:mm:ss}): {_document}");
    }

    public void PrintState() => Console.WriteLine($"  Стан: {_document}");
}

public class EditorHistory
{
    private readonly Stack<TextDocumentMemento> _history = new();

    public void Push(TextDocumentMemento m) => _history.Push(m);

    public TextDocumentMemento? Pop()
    {
        if (_history.Count == 0)
        {
            Console.WriteLine("  Немає збережених станів.");
            return null;
        }
        return _history.Pop();
    }
}