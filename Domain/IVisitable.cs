namespace FinanceAccounting.Domain;

public interface IVisitable
{
    void Accept(IExportVisitor visitor);
}
