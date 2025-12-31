using FinanceAccounting.Application.ImportExport;

namespace FinanceAccounting.Application.Facades;

public interface IImportDataApplier
{
    void Apply(SnapshotDto snapshot);
}
