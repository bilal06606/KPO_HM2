using FinanceAccounting.Application.Export;
using FinanceAccounting.Application.Import;

namespace FinanceAccounting.Application.Facades;

public sealed class ImportExportFacade : IImportExportFacade
{
    private readonly IExportService _export;
    private readonly IImporterResolver _importerResolver;

    public ImportExportFacade(IExportService export, IImporterResolver importerResolver)
    {
        _export = export;
        _importerResolver = importerResolver;
    }

    public void Export(string format, string path) => _export.Export(format, path);

    public void Import(string format, string path) => _importerResolver.Resolve(format).Import(path);
}
