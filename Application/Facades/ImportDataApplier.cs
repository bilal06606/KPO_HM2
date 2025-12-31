using FinanceAccounting.Application.Balances;
using FinanceAccounting.Application.Factories;
using FinanceAccounting.Application.ImportExport;
using FinanceAccounting.Application.Repositories;
using FinanceAccounting.Domain;

namespace FinanceAccounting.Application.Facades;

public sealed class ImportDataApplier : IImportDataApplier
{
    private readonly IRepository<BankAccount> _accounts;
    private readonly IRepository<Category> _categories;
    private readonly InMemoryRepository<Operation> _operationsInner;
    private readonly IRepository<Operation> _operations;
    private readonly IDomainFactory _factory;
    private readonly IBalanceFacade _balances;

    public ImportDataApplier(
        IRepository<BankAccount> accounts,
        IRepository<Category> categories,
        InMemoryRepository<Operation> operationsInner,
        IRepository<Operation> operations,
        IDomainFactory factory,
        IBalanceFacade balances)
    {
        _accounts = accounts;
        _categories = categories;
        _operationsInner = operationsInner;
        _operations = operations;
        _factory = factory;
        _balances = balances;
    }

    public void Apply(SnapshotDto snapshot)
    {
        if (snapshot is null) throw new ArgumentNullException(nameof(snapshot));

        if (_accounts is InMemoryRepository<BankAccount> accMem) accMem.Clear();
        if (_categories is InMemoryRepository<Category> catMem) catMem.Clear();
        _operationsInner.Clear();

        foreach (var a in snapshot.Accounts)
        {
            var account = _factory.CreateAccount(a.Id, a.Name);
            _accounts.Add(account);
        }

        foreach (var c in snapshot.Categories)
        {
            var category = _factory.CreateCategory(c.Id, c.Type, c.Name);
            _categories.Add(category);
        }

        foreach (var o in snapshot.Operations)
        {
            var date = DateOnly.ParseExact(o.Date, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            var cat = _categories.Get(o.CategoryId);
            if (cat.Type != o.Type) throw new InvalidOperationException("Category type must match operation type.");
            var op = _factory.CreateOperation(o.Id, o.Type, o.BankAccountId, o.CategoryId, o.Amount, date, o.Description);
            _operationsInner.Add(op);
        }

        _balances.RecalculateAll();
        if (_operations is CachedRepositoryProxy<Operation> proxy) proxy.Invalidate();
    }
}
