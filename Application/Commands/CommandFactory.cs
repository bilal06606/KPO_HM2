using FinanceAccounting.Application.Statistics;

namespace FinanceAccounting.Application.Commands;

public sealed class CommandFactory : ICommandFactory
{
    private readonly IScenarioStatistics _stats;

    public CommandFactory(IScenarioStatistics stats)
    {
        _stats = stats;
    }

    public ICommand Create(ICommand command) => new TimedCommandDecorator(command, _stats);
}
