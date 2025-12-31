namespace FinanceAccounting.Application.Statistics;

public sealed class ScenarioStatistics : IScenarioStatistics
{
    private sealed class Bucket
    {
        public int Count;
        public TimeSpan Total;
        public TimeSpan Min = TimeSpan.MaxValue;
        public TimeSpan Max = TimeSpan.Zero;

        public void Add(TimeSpan elapsed)
        {
            Count++;
            Total += elapsed;
            if (elapsed < Min) Min = elapsed;
            if (elapsed > Max) Max = elapsed;
        }

        public ScenarioStat ToStat(string name)
        {
            var min = Min == TimeSpan.MaxValue ? TimeSpan.Zero : Min;
            return new ScenarioStat(name, Count, Total, min, Max);
        }
    }

    private readonly Dictionary<string, Bucket> _buckets = new(StringComparer.OrdinalIgnoreCase);

    public void Record(string scenarioName, TimeSpan elapsed)
    {
        if (!_buckets.TryGetValue(scenarioName, out var b))
        {
            b = new Bucket();
            _buckets[scenarioName] = b;
        }
        b.Add(elapsed);
    }

    public IReadOnlyCollection<ScenarioStat> GetAll()
        => _buckets.OrderBy(k => k.Key).Select(k => k.Value.ToStat(k.Key)).ToArray();
}
