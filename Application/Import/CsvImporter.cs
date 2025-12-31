using System.Globalization;
using FinanceAccounting.Application.Facades;
using FinanceAccounting.Application.ImportExport;
using FinanceAccounting.Domain;

namespace FinanceAccounting.Application.Import;

public sealed class CsvImporter : ImporterBase
{
    public CsvImporter(IImportDataApplier applier) : base(applier) { }

    public override string Format => "csv";

    protected override SnapshotDto Parse(string content)
    {
        var lines = content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        var snapshot = new SnapshotDto();

        var section = "";
        foreach (var raw in lines)
        {
            var line = raw.Trim();
            if (line.Length == 0) continue;
            if (line.StartsWith("#", StringComparison.Ordinal))
            {
                section = line.ToUpperInvariant();
                continue;
            }

            var parts = line.Split(';');
            if (section == "#ACCOUNTS")
            {
                if (parts.Length < 2) continue;
                var id = parts[0].Trim();
                var name = parts[1];
                var balance = parts.Length >= 3 ? decimal.Parse(parts[2], CultureInfo.InvariantCulture) : 0m;
                snapshot.Accounts.Add(new AccountDto { Id = id, Name = name, Balance = balance });
            }
            else if (section == "#CATEGORIES")
            {
                if (parts.Length < 3) continue;
                var id = parts[0].Trim();
                var type = Enum.Parse<MoneyFlowType>(parts[1], true);
                var name = parts[2];
                snapshot.Categories.Add(new CategoryDto { Id = id, Type = type, Name = name });
            }
            else if (section == "#OPERATIONS")
            {
                if (parts.Length < 7) continue;
                snapshot.Operations.Add(new OperationDto
                {
                    Id = parts[0].Trim(),
                    Type = Enum.Parse<MoneyFlowType>(parts[1], true),
                    BankAccountId = parts[2].Trim(),
                    CategoryId = parts[3].Trim(),
                    Amount = decimal.Parse(parts[4], CultureInfo.InvariantCulture),
                    Date = parts[5].Trim(),
                    Description = string.IsNullOrWhiteSpace(parts[6]) ? null : parts[6]
                });
            }
        }

        return snapshot;
    }
}
