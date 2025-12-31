using FinanceAccounting.Application.Facades;
using FinanceAccounting.Application.Repositories;
using FinanceAccounting.Domain;

namespace FinanceAccounting.Application.Analytics;

public sealed class AnalyticsFacade : IAnalyticsFacade
{
    private readonly IRepository<Category> _categories;
    private readonly IRepository<Operation> _operations;

    public AnalyticsFacade(IRepository<Category> categories, IRepository<Operation> operations)
    {
        _categories = categories;
        _operations = operations;
    }

    public decimal NetForPeriod(DateOnly from, DateOnly to)
    {
        if (to < from) throw new ArgumentException("Invalid period.");
        decimal income = 0m;
        decimal expense = 0m;
        foreach (var op in _operations.GetAll())
        {
            if (op.Date < from || op.Date > to) continue;
            if (op.Type == MoneyFlowType.Income) income += op.Amount;
            else expense += op.Amount;
        }
        return income - expense;
    }

    public IReadOnlyCollection<(Category Category, decimal Total)> TotalsByCategory(DateOnly from, DateOnly to, MoneyFlowType type)
    {
        if (to < from) throw new ArgumentException("Invalid period.");
        var totals = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        foreach (var op in _operations.GetAll())
        {
            if (op.Type != type) continue;
            if (op.Date < from || op.Date > to) continue;
            totals[op.CategoryId] = totals.TryGetValue(op.CategoryId, out var cur) ? cur + op.Amount : op.Amount;
        }

        var result = new List<(Category, decimal)>();
        foreach (var (catId, total) in totals.OrderByDescending(x => x.Value))
        {
            var cat = _categories.Get(catId);
            result.Add((cat, total));
        }
        return result;
    }
}
