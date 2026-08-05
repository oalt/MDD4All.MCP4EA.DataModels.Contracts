namespace MDD4All.MCP4EA.DataModels.Contracts.Mapping
{
    // Summary of a connector as seen from one of the elements it touches;
    // the full connector details are available via ea://connector/{guid}.
    public class ConnectorReference
    {
        public string Guid { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string SourceElementGuid { get; set; } = string.Empty;

        public string TargetElementGuid { get; set; } = string.Empty;
    }
}
