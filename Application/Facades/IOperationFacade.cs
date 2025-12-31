using FinanceAccounting.Domain;

namespace FinanceAccounting.Application.Facades;

public interface IOperationFacade
{
    Operation Create(string id, MoneyFlowType type, string accountId, string categoryId, decimal amount, DateOnly date, string? description);
    void Update(string id, MoneyFlowType type, string accountId, string categoryId, decimal amount, DateOnly date, string? description);
    void Delete(string id);
    Operation Get(string id);
    IReadOnlyCollection<Operation> GetAll();
}
