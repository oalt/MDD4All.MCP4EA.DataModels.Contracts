namespace MDD4All.MCP4EA.DataModels.Contracts.Requests
{
    public class UpdateDiagramLinkRequest
    {
        public bool? Hidden { get; set; }

        public string? Path { get; set; }

        public string? Geometry { get; set; }

        public string? Style { get; set; }

        public int? InstanceId { get; set; }
    }
}
