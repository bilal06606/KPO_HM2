using FinanceAccounting.Domain;

namespace FinanceAccounting.Application.ImportExport;

public sealed class SnapshotDto
{
    public List<AccountDto> Accounts { get; set; } = new();
    public List<CategoryDto> Categories { get; set; } = new();
    public List<OperationDto> Operations { get; set; } = new();
}

public sealed class AccountDto
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public decimal Balance { get; set; }
}

public sealed class CategoryDto
{
    public string Id { get; set; } = "";
    public MoneyFlowType Type { get; set; }
    public string Name { get; set; } = "";
}

public sealed class OperationDto
{
    public string Id { get; set; } = "";
    public MoneyFlowType Type { get; set; }
    public string BankAccountId { get; set; } = "";
    public string CategoryId { get; set; } = "";
    public decimal Amount { get; set; }
    public string Date { get; set; } = "";
    public string? Description { get; set; }
}
