using FinanceAccounting.Application.Commands;
using FinanceAccounting.Application.Facades;
using FinanceAccounting.Application.Statistics;
using FinanceAccounting.Domain;

namespace FinanceAccounting.Presentation;

public sealed class CreateAccountCommand : ICommand
{
    private readonly IAccountFacade _accounts;
    public CreateAccountCommand(IAccountFacade accounts) { _accounts = accounts; }
    public string Name => "CreateAccount";

    public void Execute()
    {
        ConsoleOutput.Header("Создать счет");
        var id = ConsoleInput.ReadId("Id (AAA123): ");
        var name = ConsoleInput.ReadRequired("Название: ");
        var acc = _accounts.Create(id, name);
        ConsoleOutput.Info($"Создан счет: {acc.Id} | {acc.Name} | Баланс: {acc.Balance}");
    }
}

public sealed class RenameAccountCommand : ICommand
{
    private readonly IAccountFacade _accounts;
    public RenameAccountCommand(IAccountFacade accounts) { _accounts = accounts; }
    public string Name => "RenameAccount";

    public void Execute()
    {
        ConsoleOutput.Header("Переименовать счет");
        var id = ConsoleInput.ReadId("Id (AAA123): ");
        var name = ConsoleInput.ReadRequired("Новое название: ");
        _accounts.Rename(id, name);
        var acc = _accounts.Get(id);
        ConsoleOutput.Info($"Обновлено: {acc.Id} | {acc.Name} | Баланс: {acc.Balance}");
    }
}

public sealed class DeleteAccountCommand : ICommand
{
    private readonly IAccountFacade _accounts;
    public DeleteAccountCommand(IAccountFacade accounts) { _accounts = accounts; }
    public string Name => "DeleteAccount";

    public void Execute()
    {
        ConsoleOutput.Header("Удалить счет");
        var id = ConsoleInput.ReadId("Id (AAA123): ");
        _accounts.Delete(id);
        ConsoleOutput.Info("Удалено.");
    }
}

public sealed class ListAccountsCommand : ICommand
{
    private readonly IAccountFacade _accounts;
    public ListAccountsCommand(IAccountFacade accounts) { _accounts = accounts; }
    public string Name => "ListAccounts";

    public void Execute()
    {
        ConsoleOutput.Header("Счета");
        var all = _accounts.GetAll().OrderBy(x => x.Name).ToArray();
        foreach (var a in all)
            Console.WriteLine($"{a.Id} | {a.Name} | Баланс: {a.Balance}");
        if (all.Length == 0) Console.WriteLine("Пусто.");
    }
}

public sealed class CreateCategoryCommand : ICommand
{
    private readonly ICategoryFacade _categories;
    public CreateCategoryCommand(ICategoryFacade categories) { _categories = categories; }
    public string Name => "CreateCategory";

    public void Execute()
    {
        ConsoleOutput.Header("Создать категорию");
        var id = ConsoleInput.ReadId("Id (AAA123): ");
        var type = ConsoleInput.ReadMoneyFlowType("Тип категории: ");
        var name = ConsoleInput.ReadRequired("Название: ");
        var cat = _categories.Create(id, type, name);
        ConsoleOutput.Info($"Создано: {cat.Id} | {cat.Type} | {cat.Name}");
    }
}

public sealed class RenameCategoryCommand : ICommand
{
    private readonly ICategoryFacade _categories;
    public RenameCategoryCommand(ICategoryFacade categories) { _categories = categories; }
    public string Name => "RenameCategory";

    public void Execute()
    {
        ConsoleOutput.Header("Переименовать категорию");
        var id = ConsoleInput.ReadId("Id (AAA123): ");
        var name = ConsoleInput.ReadRequired("Новое название: ");
        _categories.Rename(id, name);
        var cat = _categories.Get(id);
        ConsoleOutput.Info($"Обновлено: {cat.Id} | {cat.Type} | {cat.Name}");
    }
}

public sealed class DeleteCategoryCommand : ICommand
{
    private readonly ICategoryFacade _categories;
    public DeleteCategoryCommand(ICategoryFacade categories) { _categories = categories; }
    public string Name => "DeleteCategory";

    public void Execute()
    {
        ConsoleOutput.Header("Удалить категорию");
        var id = ConsoleInput.ReadId("Id (AAA123): ");
        _categories.Delete(id);
        ConsoleOutput.Info("Удалено.");
    }
}

public sealed class ListCategoriesCommand : ICommand
{
    private readonly ICategoryFacade _categories;
    public ListCategoriesCommand(ICategoryFacade categories) { _categories = categories; }
    public string Name => "ListCategories";

    public void Execute()
    {
        ConsoleOutput.Header("Категории");
        var all = _categories.GetAll().OrderBy(x => x.Type).ThenBy(x => x.Name).ToArray();
        foreach (var c in all)
            Console.WriteLine($"{c.Id} | {c.Type} | {c.Name}");
        if (all.Length == 0) Console.WriteLine("Пусто.");
    }
}

public sealed class CreateOperationCommand : ICommand
{
    private readonly IOperationFacade _operations;
    public CreateOperationCommand(IOperationFacade operations) { _operations = operations; }
    public string Name => "CreateOperation";

    public void Execute()
    {
        ConsoleOutput.Header("Создать операцию");
        var id = ConsoleInput.ReadId("Id (AAA123): ");
        var type = ConsoleInput.ReadMoneyFlowType("Тип операции: ");
        var accountId = ConsoleInput.ReadId("BankAccountId (AAA123): ");
        var categoryId = ConsoleInput.ReadId("CategoryId (AAA123): ");
        var amount = ConsoleInput.ReadPositiveDecimal("Сумма: ");
        var date = ConsoleInput.ReadDate("Дата: ");
        var desc = ConsoleInput.ReadOptional("Описание (опционально): ");
        var op = _operations.Create(id, type, accountId, categoryId, amount, date, desc);
        ConsoleOutput.Info($"Создано: {op.Id}");
    }
}

public sealed class UpdateOperationCommand : ICommand
{
    private readonly IOperationFacade _operations;
    public UpdateOperationCommand(IOperationFacade operations) { _operations = operations; }
    public string Name => "UpdateOperation";

    public void Execute()
    {
        ConsoleOutput.Header("Изменить операцию");
        var id = ConsoleInput.ReadId("Id (AAA123): ");
        var type = ConsoleInput.ReadMoneyFlowType("Тип операции: ");
        var accountId = ConsoleInput.ReadId("BankAccountId (AAA123): ");
        var categoryId = ConsoleInput.ReadId("CategoryId (AAA123): ");
        var amount = ConsoleInput.ReadPositiveDecimal("Сумма: ");
        var date = ConsoleInput.ReadDate("Дата: ");
        var desc = ConsoleInput.ReadOptional("Описание (опционально): ");
        _operations.Update(id, type, accountId, categoryId, amount, date, desc);
        ConsoleOutput.Info("Обновлено.");
    }
}

public sealed class DeleteOperationCommand : ICommand
{
    private readonly IOperationFacade _operations;
    public DeleteOperationCommand(IOperationFacade operations) { _operations = operations; }
    public string Name => "DeleteOperation";

    public void Execute()
    {
        ConsoleOutput.Header("Удалить операцию");
        var id = ConsoleInput.ReadId("Id (AAA123): ");
        _operations.Delete(id);
        ConsoleOutput.Info("Удалено.");
    }
}

public sealed class ListOperationsCommand : ICommand
{
    private readonly IOperationFacade _operations;
    private readonly IAccountFacade _accounts;
    private readonly ICategoryFacade _categories;

    public ListOperationsCommand(IOperationFacade operations, IAccountFacade accounts, ICategoryFacade categories)
    {
        _operations = operations;
        _accounts = accounts;
        _categories = categories;
    }

    public string Name => "ListOperations";

    public void Execute()
    {
        ConsoleOutput.Header("Операции");
        var ops = _operations.GetAll().OrderByDescending(o => o.Date).ThenBy(o => o.Type).ToArray();
        foreach (var o in ops)
        {
            var acc = _accounts.Get(o.BankAccountId);
            var cat = _categories.Get(o.CategoryId);
            Console.WriteLine($"{o.Id} | {o.Date:yyyy-MM-dd} | {o.Type} | {o.Amount} | {acc.Name} | {cat.Name} | {o.Description}");
        }
        if (ops.Length == 0) Console.WriteLine("Пусто.");
    }
}

public sealed class AnalyticsCommand : ICommand
{
    private readonly IAnalyticsFacade _analytics;
    private readonly ICategoryFacade _categories;
    public AnalyticsCommand(IAnalyticsFacade analytics, ICategoryFacade categories) { _analytics = analytics; _categories = categories; }
    public string Name => "Analytics";

    public void Execute()
    {
        ConsoleOutput.Header("Аналитика");
        var from = ConsoleInput.ReadDate("Дата с: ");
        var to = ConsoleInput.ReadDate("Дата по: ");
        var net = _analytics.NetForPeriod(from, to);
        ConsoleOutput.Info($"Доходы - расходы: {net}");

        Console.WriteLine();
        Console.WriteLine("Расходы по категориям:");
        var exp = _analytics.TotalsByCategory(from, to, MoneyFlowType.Expense);
        foreach (var (cat, total) in exp) Console.WriteLine($"{cat.Name}: {total}");
        if (exp.Count == 0) Console.WriteLine("Пусто.");

        Console.WriteLine();
        Console.WriteLine("Доходы по категориям:");
        var inc = _analytics.TotalsByCategory(from, to, MoneyFlowType.Income);
        foreach (var (cat, total) in inc) Console.WriteLine($"{cat.Name}: {total}");
        if (inc.Count == 0) Console.WriteLine("Пусто.");
    }
}

public sealed class ExportDataCommand : ICommand
{
    private readonly IImportExportFacade _io;
    public ExportDataCommand(IImportExportFacade io) { _io = io; }
    public string Name => "ExportData";

    public void Execute()
    {
        ConsoleOutput.Header("Экспорт");
        var format = ConsoleInput.ReadFormat("Формат (json|yaml|csv): ");
        var path = ConsoleInput.ReadRequired("Путь к файлу: ");
        _io.Export(format, path);
        ConsoleOutput.Info("Готово.");
    }
}

public sealed class ImportDataCommand : ICommand
{
    private readonly IImportExportFacade _io;
    public ImportDataCommand(IImportExportFacade io) { _io = io; }
    public string Name => "ImportData";

    public void Execute()
    {
        ConsoleOutput.Header("Импорт");
        var format = ConsoleInput.ReadFormat("Формат (json|yaml|csv): ");
        var path = ConsoleInput.ReadRequired("Путь к файлу: ");
        _io.Import(format, path);
        ConsoleOutput.Info("Готово.");
    }
}

public sealed class RecalculateBalancesCommand : ICommand
{
    private readonly IBalanceFacade _balances;
    public RecalculateBalancesCommand(IBalanceFacade balances) { _balances = balances; }
    public string Name => "RecalculateBalances";

    public void Execute()
    {
        ConsoleOutput.Header("Пересчет балансов");
        _balances.RecalculateAll();
        ConsoleOutput.Info("Готово.");
    }
}

public sealed class ShowStatisticsCommand : ICommand
{
    private readonly IScenarioStatistics _stats;
    public ShowStatisticsCommand(IScenarioStatistics stats) { _stats = stats; }
    public string Name => "ShowStatistics";

    public void Execute()
    {
        ConsoleOutput.Header("Статистика сценариев");
        var all = _stats.GetAll();
        foreach (var s in all)
        {
            Console.WriteLine($"{s.Name} | Count: {s.Count} | Avg: {s.Average.TotalMilliseconds:F2} ms | Min: {s.Min.TotalMilliseconds:F2} ms | Max: {s.Max.TotalMilliseconds:F2} ms");
        }
        if (all.Count == 0) Console.WriteLine("Пусто.");
    }
}
