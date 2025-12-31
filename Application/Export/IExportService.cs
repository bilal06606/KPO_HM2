namespace FinanceAccounting.Application.Export;

public interface IExportService
{
    void Export(string format, string path);
}
