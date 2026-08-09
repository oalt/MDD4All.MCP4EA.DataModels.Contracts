namespace MDD4All.MCP4EA.DataModels.Contracts.Requests
{
    public class UpdateParameterRequest
    {
        public string? Name { get; set; }

        public string? Type { get; set; }

        public string? ClassifierId { get; set; }

        public string? Notes { get; set; }

        public int? Position { get; set; }
    }
}
