using System.Text.Json;
using FinanceAccounting.Application.ImportExport;
using FinanceAccounting.Domain;

namespace FinanceAccounting.Application.Export;

public sealed class JsonExportWriter : IExportWriter
{
    private readonly SnapshotDto _snapshot = new();

    public string Format => "json";

    public void Visit(BankAccount account)
        => _snapshot.Accounts.Add(new AccountDto { Id = account.Id, Name = account.Name, Balance = account.Balance });

    public void Visit(Category category)
        => _snapshot.Categories.Add(new CategoryDto { Id = category.Id, Type = category.Type, Name = category.Name });

    public void Visit(Operation operation)
        => _snapshot.Operations.Add(new OperationDto
        {
            Id = operation.Id,
            Type = operation.Type,
            BankAccountId = operation.BankAccountId,
            CategoryId = operation.CategoryId,
            Amount = operation.Amount,
            Date = operation.Date.ToString("yyyy-MM-dd"),
            Description = operation.Description
        });

    public void WriteTo(string path)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        var json = JsonSerializer.Serialize(_snapshot, options);
        File.WriteAllText(path, json);
    }
}
