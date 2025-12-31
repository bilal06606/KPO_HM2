namespace FinanceAccounting.Domain;

public sealed class Operation : IEntity, IVisitable
{
    public string Id { get; }
    public MoneyFlowType Type { get; }
    public string BankAccountId { get; }
    public string CategoryId { get; }
    public decimal Amount { get; }
    public DateOnly Date { get; }
    public string? Description { get; }

    internal Operation(string id, MoneyFlowType type, string bankAccountId, string categoryId, decimal amount, DateOnly date, string? description)
    {
        Id = id;
        Type = type;
        BankAccountId = bankAccountId;
        CategoryId = categoryId;
        Amount = amount;
        Date = date;
        Description = description;
    }

    public void Accept(IExportVisitor visitor) => visitor.Visit(this);
}
