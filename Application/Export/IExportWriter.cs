using FinanceAccounting.Domain;

namespace FinanceAccounting.Application.Export;

public interface IExportWriter : IExportVisitor
{
    void WriteTo(string path);
    string Format { get; }
}
