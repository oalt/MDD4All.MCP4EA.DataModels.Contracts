namespace MDD4All.MCP4EA.DataModels.Contracts.Requests
{
    public class UpdateConnectorRequest
    {
        public string? Type { get; set; }

        public string? Name { get; set; }

        public string? Stereotype { get; set; }

        public string? Direction { get; set; }
    }
}
