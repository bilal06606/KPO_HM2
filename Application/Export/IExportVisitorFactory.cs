namespace FinanceAccounting.Application.Export;

public interface IExportVisitorFactory
{
    IExportWriter Create(string format);
}
