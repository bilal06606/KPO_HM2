namespace FinanceAccounting.Application.Import;

public sealed class ImporterResolver : IImporterResolver
{
    private readonly IReadOnlyCollection<IImporter> _importers;

    public ImporterResolver(IEnumerable<IImporter> importers)
    {
        _importers = importers.ToArray();
    }

    public IImporter Resolve(string format)
    {
        if (string.IsNullOrWhiteSpace(format)) throw new ArgumentException("Format is required.");
        var key = format.Trim().ToLowerInvariant();
        var importer = _importers.FirstOrDefault(i => i.Format.Equals(key, StringComparison.OrdinalIgnoreCase));
        return importer ?? throw new InvalidOperationException("Unsupported format.");
    }
}
