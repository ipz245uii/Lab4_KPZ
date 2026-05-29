using Task2;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Завдання 1: Ланцюжок відповідальностей
Console.WriteLine("=== Завдання 1: Ланцюжок відповідальностей ===");
var general = new GeneralSupportHandler();
var technical = new TechnicalSupportHandler();
var billing = new BillingSupportHandler();
var vip = new VipSupportHandler();
general.SetNext(technical).SetNext(billing).SetNext(vip);

bool running = true;
while (running)
{
    Console.WriteLine("\n1. Загальне питання");
    Console.WriteLine("2. Технічна проблема");
    Console.WriteLine("3. Питання щодо оплати");
    Console.WriteLine("4. VIP обслуговування");
    Console.WriteLine("0. Вийти");
    Console.Write("Ваш вибір: ");

    if (!int.TryParse(Console.ReadLine(), out int choice)) continue;
    if (choice == 0) { running = false; continue; }
    general.Handle(choice);
}

// Завдання 2: Посередник
Console.WriteLine("\n=== Завдання 2: Посередник ===");
var runways = new[] { new Runway(), new Runway() };
var centre = new CommandCentre(runways);
var plane1 = new Aircraft("UA-101", centre);
var plane2 = new Aircraft("PS-202", centre);
var plane3 = new Aircraft("LH-303", centre);
plane1.Land();
plane2.Land();
plane3.Land();
Console.WriteLine();
plane1.TakeOff();
plane3.Land();

// Завдання 3: Спостерігач
Console.WriteLine("\n=== Завдання 3: Спостерігач ===");
var button = new LightElementNode("button", DisplayType.Inline, ClosingType.WithClosing,
                                  new List<string> { "btn" });
button.AddChild(new LightTextNode("Натисни мене"));

HtmlEventHandler onClick = (evt, sender) =>
    Console.WriteLine($"  → Click: <{sender.TagName}> натиснуто!");
HtmlEventHandler onHover = (evt, sender) =>
    Console.WriteLine($"  → MouseOver: миша над <{sender.TagName}>");
HtmlEventHandler onHover2 = (evt, sender) =>
    Console.WriteLine($"  → MouseOver2: другий слухач!");

button.AddEventListener("click", onClick);
button.AddEventListener("mouseover", onHover);
button.AddEventListener("mouseover", onHover2);

button.DispatchEvent("click");
button.DispatchEvent("mouseover");
Console.WriteLine("\nВідписуємо перший mouseover...");
button.RemoveEventListener("mouseover", onHover);
button.DispatchEvent("mouseover");

// Завдання 4: Стратегія
Console.WriteLine("\n=== Завдання 4: Стратегія ===");
var localImg = new LightImageNode("C:/images/photo.png", "Local");
var networkImg = new LightImageNode("https://example.com/banner.jpg", "Banner");
Console.WriteLine(localImg.OuterHTML);
localImg.LoadImage();
Console.WriteLine(networkImg.OuterHTML);
networkImg.LoadImage();

// Завдання 5: Мементо
Console.WriteLine("\n=== Завдання 5: Мементо ===");
var editor = new TextEditor();
var history = new EditorHistory();

history.Push(editor.Save());
editor.Type("Привіт, ");
editor.Type("світе!");
history.Push(editor.Save());
editor.SetFont("Times New Roman", 14);
history.Push(editor.Save());
editor.Type(" Нові зміни.");
editor.PrintState();

Console.WriteLine("\nUndo #1:");
var m = history.Pop(); if (m != null) editor.Restore(m);
Console.WriteLine("Undo #2:");
m = history.Pop(); if (m != null) editor.Restore(m);
Console.WriteLine("Undo #3:");
m = history.Pop(); if (m != null) editor.Restore(m);
Console.WriteLine("Undo #4 (порожній стек):");
history.Pop();