using FinanceAccounting.Application.Factories;
using FinanceAccounting.Application.Repositories;
using FinanceAccounting.Domain;

namespace FinanceAccounting.Application.Facades;

public sealed class OperationFacade : IOperationFacade
{
    private readonly IRepository<BankAccount> _accounts;
    private readonly IRepository<Category> _categories;
    private readonly IRepository<Operation> _operations;
    private readonly IDomainFactory _factory;

    public OperationFacade(IRepository<BankAccount> accounts, IRepository<Category> categories, IRepository<Operation> operations, IDomainFactory factory)
    {
        _accounts = accounts;
        _categories = categories;
        _operations = operations;
        _factory = factory;
    }

    public Operation Create(string id, MoneyFlowType type, string accountId, string categoryId, decimal amount, DateOnly date, string? description)
    {
        if (_operations.Exists(id)) throw new InvalidOperationException("Operation already exists.");
        EnsureCategoryType(type, categoryId);
        var acc = _accounts.Get(accountId);
        var op = _factory.CreateOperation(id, type, accountId, categoryId, amount, date, description);
        _operations.Add(op);

        acc.Apply(op);
        _accounts.Update(acc);

        return op;
    }

    public void Update(string id, MoneyFlowType type, string accountId, string categoryId, decimal amount, DateOnly date, string? description)
    {
        var old = _operations.Get(id);

        EnsureCategoryType(type, categoryId);
        _accounts.Get(accountId);

        var updated = _factory.CreateOperation(id, type, accountId, categoryId, amount, date, description);

        var oldAcc = _accounts.Get(old.BankAccountId);
        oldAcc.Reverse(old);
        _accounts.Update(oldAcc);

        _operations.Update(updated);

        var newAcc = _accounts.Get(updated.BankAccountId);
        newAcc.Apply(updated);
        _accounts.Update(newAcc);
    }

    public void Delete(string id)
    {
        var op = _operations.Get(id);
        _operations.Remove(id);

        var acc = _accounts.Get(op.BankAccountId);
        acc.Reverse(op);
        _accounts.Update(acc);
    }

    public Operation Get(string id) => _operations.Get(id);

    public IReadOnlyCollection<Operation> GetAll() => _operations.GetAll();

    private void EnsureCategoryType(MoneyFlowType type, string categoryId)
    {
        var cat = _categories.Get(categoryId);
        if (cat.Type != type) throw new InvalidOperationException("Category type must match operation type.");
    }
}
