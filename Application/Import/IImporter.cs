namespace FinanceAccounting.Application.Import;

public interface IImporter
{
    string Format { get; }
    void Import(string path);
}
