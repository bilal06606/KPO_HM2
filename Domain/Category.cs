namespace FinanceAccounting.Domain;

public sealed class Category : IEntity, IVisitable
{
    public string Id { get; }
    public MoneyFlowType Type { get; }
    public string Name { get; private set; }

    internal Category(string id, MoneyFlowType type, string name)
    {
        Id = id;
        Type = type;
        Name = name;
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Category name is required.");
        Name = name.Trim();
    }

    public void Accept(IExportVisitor visitor) => visitor.Visit(this);
}
