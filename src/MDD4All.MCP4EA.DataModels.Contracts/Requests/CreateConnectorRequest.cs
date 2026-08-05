namespace MDD4All.MCP4EA.DataModels.Contracts.Requests
{
    public class CreateConnectorRequest
    {
        public string SourceElementGuid { get; set; } = string.Empty;

        public string TargetElementGuid { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string? Name { get; set; }
    }
}
