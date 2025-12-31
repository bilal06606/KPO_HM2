using System.Diagnostics;
using FinanceAccounting.Application.Statistics;

namespace FinanceAccounting.Application.Commands;

public sealed class TimedCommandDecorator : ICommand
{
    private readonly ICommand _inner;
    private readonly IScenarioStatistics _stats;

    public TimedCommandDecorator(ICommand inner, IScenarioStatistics stats)
    {
        _inner = inner;
        _stats = stats;
    }

    public string Name => _inner.Name;

    public void Execute()
    {
        var sw = Stopwatch.StartNew();
        try
        {
            _inner.Execute();
        }
        finally
        {
            sw.Stop();
            _stats.Record(Name, sw.Elapsed);
        }
    }
}
