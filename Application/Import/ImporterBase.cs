using System.Text;
using FinanceAccounting.Application.Facades;
using FinanceAccounting.Application.ImportExport;

namespace FinanceAccounting.Application.Import;

public abstract class ImporterBase : IImporter
{
    private readonly IImportDataApplier _applier;

    protected ImporterBase(IImportDataApplier applier)
    {
        _applier = applier;
    }

    public abstract string Format { get; }

    public void Import(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Path is required.");
        var content = ReadFile(path);
        var snapshot = Parse(content);
        _applier.Apply(snapshot);
    }

    protected virtual string ReadFile(string path)
        => File.ReadAllText(path, Encoding.UTF8);

    protected abstract SnapshotDto Parse(string content);
}
