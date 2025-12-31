using FinanceAccounting.Application.Analytics;
using FinanceAccounting.Application.Balances;
using FinanceAccounting.Application.Commands;
using FinanceAccounting.Application.Export;
using FinanceAccounting.Application.Facades;
using FinanceAccounting.Application.Factories;
using FinanceAccounting.Application.Import;
using FinanceAccounting.Application.Repositories;
using FinanceAccounting.Application.Statistics;
using FinanceAccounting.Domain;
using FinanceAccounting.Presentation;
using Microsoft.Extensions.DependencyInjection;

namespace FinanceAccounting;

public static class Di
{
    public static IServiceCollection AddFinanceAccounting(this IServiceCollection services)
    {
        services.AddSingleton<IDomainFactory, DomainFactory>();

        services.AddSingleton<IRepository<BankAccount>, InMemoryRepository<BankAccount>>();
        services.AddSingleton<IRepository<Category>, InMemoryRepository<Category>>();

        services.AddSingleton<InMemoryRepository<Operation>>();
        services.AddSingleton<IRepository<Operation>>(sp => new CachedRepositoryProxy<Operation>(sp.GetRequiredService<InMemoryRepository<Operation>>()));

        services.AddSingleton<IBalanceFacade, BalanceFacade>();
        services.AddSingleton<IAccountFacade, AccountFacade>();
        services.AddSingleton<ICategoryFacade, CategoryFacade>();
        services.AddSingleton<IOperationFacade, OperationFacade>();
        services.AddSingleton<IAnalyticsFacade, AnalyticsFacade>();

        services.AddSingleton<IImportDataApplier, ImportDataApplier>();
        services.AddSingleton<IImporterResolver, ImporterResolver>();
        services.AddSingleton<IImporter, JsonImporter>();
        services.AddSingleton<IImporter, CsvImporter>();
        services.AddSingleton<IImporter, YamlImporter>();

        services.AddSingleton<IExportVisitorFactory, ExportVisitorFactory>();
        services.AddSingleton<IExportService, ExportService>();
        services.AddSingleton<IImportExportFacade, ImportExportFacade>();

        services.AddSingleton<IScenarioStatistics, ScenarioStatistics>();

        services.AddSingleton<ICommandFactory, CommandFactory>();

        services.AddSingleton<ConsoleApp>();

        return services;
    }
}
