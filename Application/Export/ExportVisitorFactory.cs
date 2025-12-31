namespace FinanceAccounting.Application.Export;

public sealed class ExportVisitorFactory : IExportVisitorFactory
{
    public IExportWriter Create(string format)
    {
        if (string.IsNullOrWhiteSpace(format)) throw new ArgumentException("Format is required.");
        var key = format.Trim().ToLowerInvariant();
        return key switch
        {
            "json" => new JsonExportWriter(),
            "yaml" => new YamlExportWriter(),
            "csv" => new CsvExportWriter(),
            _ => throw new InvalidOperationException("Unsupported format.")
        };
    }
}
