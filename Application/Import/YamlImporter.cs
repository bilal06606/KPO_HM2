using FinanceAccounting.Application.Facades;
using FinanceAccounting.Application.ImportExport;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace FinanceAccounting.Application.Import;

public sealed class YamlImporter : ImporterBase
{
    public YamlImporter(IImportDataApplier applier) : base(applier) { }

    public override string Format => "yaml";

    protected override SnapshotDto Parse(string content)
    {
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .IgnoreUnmatchedProperties()
            .Build();

        var dto = deserializer.Deserialize<SnapshotDto>(content);
        return dto ?? new SnapshotDto();
    }
}
