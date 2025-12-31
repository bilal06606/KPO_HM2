using System.Globalization;
using System.Text.RegularExpressions;
using FinanceAccounting.Domain;

namespace FinanceAccounting.Presentation;

public static class ConsoleInput
{
    private static readonly Regex IdRegex = new("^[A-Z]{3}[0-9]{3}$", RegexOptions.Compiled);

    public static string ReadRequired(string label)
    {
        while (true)
        {
            Console.Write(label);
            var s = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
            Console.WriteLine("Введите значение.");
        }
    }

    public static string? ReadOptional(string label)
    {
        Console.Write(label);
        var s = Console.ReadLine();
        return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
    }

    public static string ReadId(string label)
    {
        while (true)
        {
            var s = ReadRequired(label).Trim().ToUpperInvariant();
            if (IdRegex.IsMatch(s)) return s;
            Console.WriteLine("Id должен быть в формате: AAA123");
        }
    }

    public static decimal ReadPositiveDecimal(string label)
    {
        while (true)
        {
            var s = ReadRequired(label);
            if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out var v) && v > 0m) return v;
            if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.CurrentCulture, out v) && v > 0m) return v;
            Console.WriteLine("Введите положительное число.");
        }
    }

    public static DateOnly ReadDate(string label)
    {
        while (true)
        {
            var s = ReadRequired(label);
            if (DateOnly.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)) return d;
            if (DateOnly.TryParse(s, CultureInfo.CurrentCulture, DateTimeStyles.None, out d)) return d;
            Console.WriteLine("Введите дату (например 2025-12-31).");
        }
    }

    public static MoneyFlowType ReadMoneyFlowType(string label)
    {
        while (true)
        {
            Console.Write(label);
            Console.WriteLine("1 - Доход, 2 - Расход");
            Console.Write("Выбор: ");
            var s = Console.ReadLine()?.Trim();
            if (s == "1") return MoneyFlowType.Income;
            if (s == "2") return MoneyFlowType.Expense;
            Console.WriteLine("Неверный выбор.");
        }
    }

    public static string ReadFormat(string label)
    {
        while (true)
        {
            var s = ReadRequired(label).ToLowerInvariant();
            if (s is "json" or "yaml" or "csv") return s;
            Console.WriteLine("Формат: json | yaml | csv");
        }
    }
}
