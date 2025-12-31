namespace FinanceAccounting.Domain;

public sealed class BankAccount : IEntity, IVisitable
{
    public string Id { get; }
    public string Name { get; private set; }
    public decimal Balance { get; private set; }

    internal BankAccount(string id, string name, decimal balance)
    {
        Id = id;
        Name = name;
        Balance = balance;
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Account name is required.");
        Name = name.Trim();
    }

    internal void Apply(Operation operation)
    {
        Balance = operation.Type == MoneyFlowType.Income ? Balance + operation.Amount : Balance - operation.Amount;
    }

    internal void Reverse(Operation operation)
    {
        Balance = operation.Type == MoneyFlowType.Income ? Balance - operation.Amount : Balance + operation.Amount;
    }

    internal void SetBalance(decimal balance)
    {
        Balance = balance;
    }

    public void Accept(IExportVisitor visitor) => visitor.Visit(this);
}
