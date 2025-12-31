using FinanceAccounting.Domain;

namespace FinanceAccounting.Application.Facades;

public interface IAnalyticsFacade
{
    decimal NetForPeriod(DateOnly from, DateOnly to);
    IReadOnlyCollection<(Category Category, decimal Total)> TotalsByCategory(DateOnly from, DateOnly to, MoneyFlowType type);
}
