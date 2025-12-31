namespace FinanceAccounting.Presentation;

public static class ConsoleOutput
{
    public static void Header(string text)
    {
        Console.WriteLine();
        Console.WriteLine(text);
        Console.WriteLine(new string('-', Math.Min(60, text.Length)));
    }

    public static void Error(string text)
    {
        Console.WriteLine();
        Console.WriteLine($"Ошибка: {text}");
    }

    public static void Info(string text)
    {
        Console.WriteLine(text);
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("Нажмите Enter");
        Console.ReadLine();
    }
}
