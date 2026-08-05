namespace MDD4All.MCP4EA.DataModels.Contracts.Requests
{
    public class CreateElementRequest
    {
        public string ParentGuid { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string? Stereotype { get; set; }
    }
}
