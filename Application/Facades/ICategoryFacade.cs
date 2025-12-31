using FinanceAccounting.Domain;

namespace FinanceAccounting.Application.Facades;

public interface ICategoryFacade
{
    Category Create(string id, MoneyFlowType type, string name);
    void Rename(string id, string name);
    void Delete(string id);
    Category Get(string id);
    IReadOnlyCollection<Category> GetAll();
}
