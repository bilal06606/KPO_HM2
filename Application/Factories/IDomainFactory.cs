using FinanceAccounting.Domain;

namespace FinanceAccounting.Application.Factories;

public interface IDomainFactory
{
    BankAccount CreateAccount(string id, string name);
    Category CreateCategory(string id, MoneyFlowType type, string name);
    Operation CreateOperation(string id, MoneyFlowType type, string bankAccountId, string categoryId, decimal amount, DateOnly date, string? description);
}
