using System.Globalization;
using System.Text;
using FinanceAccounting.Domain;

namespace FinanceAccounting.Application.Export;

public sealed class CsvExportWriter : IExportWriter
{
    private readonly List<string> _lines = new();
    private bool _started;

    public string Format => "csv";

    public void Visit(BankAccount account)
    {
        EnsureStarted();
        _lines.Add($"{account.Id};{Escape(account.Name)};{account.Balance.ToString(CultureInfo.InvariantCulture)}");
    }

    public void Visit(Category category)
    {
        EnsureStarted();
        _lines.Add($"{category.Id};{category.Type};{Escape(category.Name)}");
    }

    public void Visit(Operation operation)
    {
        EnsureStarted();
        var desc = operation.Description is null ? "" : Escape(operation.Description);
        _lines.Add($"{operation.Id};{operation.Type};{operation.BankAccountId};{operation.CategoryId};{operation.Amount.ToString(CultureInfo.InvariantCulture)};{operation.Date:yyyy-MM-dd};{desc}");
    }

    public void WriteTo(string path)
    {
        File.WriteAllLines(path, _lines, Encoding.UTF8);
    }

    public void StartSection(string name)
    {
        EnsureStarted();
        _lines.Add(name);
    }

    private void EnsureStarted()
    {
        if (_started) return;
        _started = true;
    }

    private static string Escape(string value) => value.Replace(";", ",").Replace("\r", " ").Replace("\n", " ").Trim();
}
