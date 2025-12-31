namespace FinanceAccounting.Application.Facades;

public interface IImportExportFacade
{
    void Export(string format, string path);
    void Import(string format, string path);
}
