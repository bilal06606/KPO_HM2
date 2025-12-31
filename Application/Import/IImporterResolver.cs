namespace FinanceAccounting.Application.Import;

public interface IImporterResolver
{
    IImporter Resolve(string format);
}
