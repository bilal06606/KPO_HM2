using FinanceAccounting.Application.Commands;
using FinanceAccounting.Application.Facades;
using FinanceAccounting.Application.Statistics;
using FinanceAccounting.Domain;

namespace FinanceAccounting.Presentation;

public sealed class ConsoleApp
{
    private readonly ICommandFactory _commandFactory;
    private readonly IAccountFacade _accounts;
    private readonly ICategoryFacade _categories;
    private readonly IOperationFacade _operations;
    private readonly IAnalyticsFacade _analytics;
    private readonly IImportExportFacade _importExport;
    private readonly IBalanceFacade _balances;
    private readonly IScenarioStatistics _stats;

    public ConsoleApp(
        ICommandFactory commandFactory,
        IAccountFacade accounts,
        ICategoryFacade categories,
        IOperationFacade operations,
        IAnalyticsFacade analytics,
        IImportExportFacade importExport,
        IBalanceFacade balances,
        IScenarioStatistics stats)
    {
        _commandFactory = commandFactory;
        _accounts = accounts;
        _categories = categories;
        _operations = operations;
        _analytics = analytics;
        _importExport = importExport;
        _balances = balances;
        _stats = stats;
    }

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            ConsoleOutput.Header("Учет финансов");
            PrintMenu();

            var choice = ConsoleInput.ReadRequired("Выбор: ");
            if (!int.TryParse(choice, out var n))
            {
                ConsoleOutput.Error("Введите номер пункта.");
                ConsoleOutput.Pause();
                continue;
            }

            if (n == 0) return;

            ICommand? cmd = n switch
            {
                1 => new CreateAccountCommand(_accounts),
                2 => new RenameAccountCommand(_accounts),
                3 => new DeleteAccountCommand(_accounts),
                4 => new ListAccountsCommand(_accounts),

                5 => new CreateCategoryCommand(_categories),
                6 => new RenameCategoryCommand(_categories),
                7 => new DeleteCategoryCommand(_categories),
                8 => new ListCategoriesCommand(_categories),

                9 => new CreateOperationCommand(_operations),
                10 => new UpdateOperationCommand(_operations),
                11 => new DeleteOperationCommand(_operations),
                12 => new ListOperationsCommand(_operations, _accounts, _categories),

                13 => new AnalyticsCommand(_analytics, _categories),
                14 => new ExportDataCommand(_importExport),
                15 => new ImportDataCommand(_importExport),
                16 => new RecalculateBalancesCommand(_balances),
                17 => new ShowStatisticsCommand(_stats),
                _ => null
            };

            if (cmd is null)
            {
                ConsoleOutput.Error("Нет такого пункта.");
                ConsoleOutput.Pause();
                continue;
            }

            var timed = _commandFactory.Create(cmd);

            try
            {
                timed.Execute();
            }
            catch (Exception ex)
            {
                ConsoleOutput.Error(ex.Message);
            }

            ConsoleOutput.Pause();
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("1  Создать счет");
        Console.WriteLine("2  Переименовать счет");
        Console.WriteLine("3  Удалить счет");
        Console.WriteLine("4  Список счетов");
        Console.WriteLine("5  Создать категорию");
        Console.WriteLine("6  Переименовать категорию");
        Console.WriteLine("7  Удалить категорию");
        Console.WriteLine("8  Список категорий");
        Console.WriteLine("9  Создать операцию");
        Console.WriteLine("10 Изменить операцию");
        Console.WriteLine("11 Удалить операцию");
        Console.WriteLine("12 Список операций");
        Console.WriteLine("13 Аналитика");
        Console.WriteLine("14 Экспорт данных");
        Console.WriteLine("15 Импорт данных");
        Console.WriteLine("16 Пересчет балансов");
        Console.WriteLine("17 Статистика сценариев");
        Console.WriteLine("0  Выход");
        Console.WriteLine();
    }
}
