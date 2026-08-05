namespace MDD4All.MCP4EA.DataModels.Contracts.Requests
{
    public class SetTaggedValueRequest
    {
        public string Tag { get; set; } = string.Empty;

        public string Value { get; set; } = string.Empty;
    }
}
