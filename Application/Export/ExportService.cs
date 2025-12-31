using FinanceAccounting.Application.Repositories;
using FinanceAccounting.Domain;

namespace FinanceAccounting.Application.Export;

public sealed class ExportService : IExportService
{
    private readonly IRepository<BankAccount> _accounts;
    private readonly IRepository<Category> _categories;
    private readonly IRepository<Operation> _operations;
    private readonly IExportVisitorFactory _factory;

    public ExportService(IRepository<BankAccount> accounts, IRepository<Category> categories, IRepository<Operation> operations, IExportVisitorFactory factory)
    {
        _accounts = accounts;
        _categories = categories;
        _operations = operations;
        _factory = factory;
    }

    public void Export(string format, string path)
    {
        var writer = _factory.Create(format);

        if (writer is CsvExportWriter csv)
        {
            csv.StartSection("#ACCOUNTS");
            foreach (var a in _accounts.GetAll()) a.Accept(writer);
            csv.StartSection("#CATEGORIES");
            foreach (var c in _categories.GetAll()) c.Accept(writer);
            csv.StartSection("#OPERATIONS");
            foreach (var o in _operations.GetAll()) o.Accept(writer);
            writer.WriteTo(path);
            return;
        }

        foreach (var a in _accounts.GetAll()) a.Accept(writer);
        foreach (var c in _categories.GetAll()) c.Accept(writer);
        foreach (var o in _operations.GetAll()) o.Accept(writer);
        writer.WriteTo(path);
    }
}
