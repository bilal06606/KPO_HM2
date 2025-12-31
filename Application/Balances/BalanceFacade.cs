using FinanceAccounting.Application.Facades;
using FinanceAccounting.Application.Repositories;
using FinanceAccounting.Domain;

namespace FinanceAccounting.Application.Balances;

public sealed class BalanceFacade : IBalanceFacade
{
    private readonly IRepository<BankAccount> _accounts;
    private readonly IRepository<Operation> _operations;

    public BalanceFacade(IRepository<BankAccount> accounts, IRepository<Operation> operations)
    {
        _accounts = accounts;
        _operations = operations;
    }

    public void RecalculateAll()
    {
        var accounts = _accounts.GetAll();
        foreach (var a in accounts) a.SetBalance(0m);
        foreach (var op in _operations.GetAll())
        {
            var acc = _accounts.Get(op.BankAccountId);
            acc.Apply(op);
        }
        foreach (var a in accounts) _accounts.Update(a);
    }
}
