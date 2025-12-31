using FinanceAccounting.Application.Factories;
using FinanceAccounting.Application.Repositories;
using FinanceAccounting.Domain;

namespace FinanceAccounting.Application.Facades;

public sealed class AccountFacade : IAccountFacade
{
    private readonly IRepository<BankAccount> _accounts;
    private readonly IRepository<Operation> _operations;
    private readonly IDomainFactory _factory;

    public AccountFacade(IRepository<BankAccount> accounts, IRepository<Operation> operations, IDomainFactory factory)
    {
        _accounts = accounts;
        _operations = operations;
        _factory = factory;
    }

    public BankAccount Create(string id, string name)
    {
        if (_accounts.Exists(id)) throw new InvalidOperationException("Account already exists.");
        var account = _factory.CreateAccount(id, name);
        _accounts.Add(account);
        return account;
    }

    public void Rename(string id, string name)
    {
        var acc = _accounts.Get(id);
        acc.Rename(name);
        _accounts.Update(acc);
    }

    public void Delete(string id)
    {
        foreach (var op in _operations.GetAll())
        {
            if (op.BankAccountId.Equals(id, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Cannot delete account with operations.");
        }
        _accounts.Remove(id);
    }

    public BankAccount Get(string id) => _accounts.Get(id);

    public IReadOnlyCollection<BankAccount> GetAll() => _accounts.GetAll();
}
