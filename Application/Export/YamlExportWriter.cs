using FinanceAccounting.Application.ImportExport;
using FinanceAccounting.Domain;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace FinanceAccounting.Application.Export;

public sealed class YamlExportWriter : IExportWriter
{
    private readonly SnapshotDto _snapshot = new();

    public string Format => "yaml";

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
        var serializer = new SerializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .ConfigureDefaultValuesHandling(DefaultValuesHandling.OmitNull)
            .Build();

        var yaml = serializer.Serialize(_snapshot);
        File.WriteAllText(path, yaml);
    }
}
