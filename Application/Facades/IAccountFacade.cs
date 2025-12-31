using FinanceAccounting.Domain;

namespace FinanceAccounting.Application.Facades;

public interface IAccountFacade
{
    BankAccount Create(string id, string name);
    void Rename(string id, string name);
    void Delete(string id);
    BankAccount Get(string id);
    IReadOnlyCollection<BankAccount> GetAll();
}
