namespace MDD4All.MCP4EA.DataModels.Contracts.Requests
{
    public class AddParameterRequest
    {
        public string Name { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string? ClassifierId { get; set; }

        public string? Notes { get; set; }

        public int? Position { get; set; }
    }
}
