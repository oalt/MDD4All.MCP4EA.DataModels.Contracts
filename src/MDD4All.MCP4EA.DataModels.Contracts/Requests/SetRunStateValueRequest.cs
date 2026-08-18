namespace MDD4All.MCP4EA.DataModels.Contracts.Requests
{
    public class SetRunStateValueRequest
    {
        public string Variable { get; set; } = string.Empty;

        public string Value { get; set; } = string.Empty;

        public string Operator { get; set; } = "=";
    }
}
