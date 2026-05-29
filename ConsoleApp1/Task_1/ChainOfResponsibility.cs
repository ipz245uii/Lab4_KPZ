public abstract class SupportHandler
{
    protected SupportHandler? _next;

    public SupportHandler SetNext(SupportHandler next)
    {
        _next = next;
        return next;
    }

    public abstract void Handle(int choice);
}

public class GeneralSupportHandler : SupportHandler
{
    public override void Handle(int choice)
    {
        if (choice == 1)
        {
            Console.WriteLine("\n [Загальна підтримка] Ваше питання вирішено на першому рівні.");
            Console.WriteLine("   Години роботи: Пн-Пт 9:00-18:00. Дякуємо!");
        }
        else
        {
            _next?.Handle(choice);
        }
    }
}

public class TechnicalSupportHandler : SupportHandler
{
    public override void Handle(int choice)
    {
        if (choice == 2)
        {
            Console.WriteLine("\n [Технічна підтримка] З'єднуємо з технічним спеціалістом.");
        }
        else
        {
            _next?.Handle(choice);
        }
    }
}

public class BillingSupportHandler : SupportHandler
{
    public override void Handle(int choice)
    {
        if (choice == 3)
        {
            Console.WriteLine("\n [Фінансова підтримка] Передаємо звернення до відділу фінансів.");
        }
        else
        {
            _next?.Handle(choice);
        }
    }
}

public class VipSupportHandler : SupportHandler
{
    public override void Handle(int choice)
    {
        if (choice == 4)
        {
            Console.WriteLine("\n [VIP підтримка] З'єднуємо з персональним менеджером.");
        }
        else
        {
            Console.WriteLine("\n  Не вдалося визначити відділ. Починаємо спочатку.\n");
        }
    }
}