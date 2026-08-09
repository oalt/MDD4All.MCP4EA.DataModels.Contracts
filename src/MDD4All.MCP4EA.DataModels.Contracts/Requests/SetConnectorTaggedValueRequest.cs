namespace MDD4All.MCP4EA.DataModels.Contracts.Requests
{
    public class SetConnectorTaggedValueRequest
    {
        public string Tag { get; set; } = string.Empty;

        public string Value { get; set; } = string.Empty;

        public string? Notes { get; set; }
    }
}
