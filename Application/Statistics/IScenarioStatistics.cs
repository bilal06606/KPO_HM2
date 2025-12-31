namespace FinanceAccounting.Application.Statistics;

public interface IScenarioStatistics
{
    void Record(string scenarioName, TimeSpan elapsed);
    IReadOnlyCollection<ScenarioStat> GetAll();
}

public sealed record ScenarioStat(string Name, int Count, TimeSpan Total, TimeSpan Min, TimeSpan Max)
{
    public TimeSpan Average => Count == 0 ? TimeSpan.Zero : TimeSpan.FromTicks(Total.Ticks / Count);
}
