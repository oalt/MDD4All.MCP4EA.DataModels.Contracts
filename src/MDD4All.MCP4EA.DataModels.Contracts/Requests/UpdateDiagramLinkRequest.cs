namespace MDD4All.MCP4EA.DataModels.Contracts.Requests
{
    public class UpdateDiagramLinkRequest
    {
        public bool? Hidden { get; set; }

        public string? Path { get; set; }

        public string? Geometry { get; set; }

        public string? Style { get; set; }

        public int? InstanceId { get; set; }

        // Line color as #RRGGBB and line width; they only change the Color and LWidth keys of the
        // link's style and keep all other style keys.
        public string? LineColor { get; set; }

        public int? LineWidth { get; set; }
    }
}
