using System.Text.Json;
using FinanceAccounting.Application.Facades;
using FinanceAccounting.Application.ImportExport;

namespace FinanceAccounting.Application.Import;

public sealed class JsonImporter : ImporterBase
{
    public JsonImporter(IImportDataApplier applier) : base(applier) { }

    public override string Format => "json";

    protected override SnapshotDto Parse(string content)
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var dto = JsonSerializer.Deserialize<SnapshotDto>(content, options);
        return dto ?? new SnapshotDto();
    }
}
