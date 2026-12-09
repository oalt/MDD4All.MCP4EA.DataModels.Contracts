namespace MDD4All.MCP4EA.DataModels.Contracts.Mapping
{
    // Represents a DiagramLink: the placement of one connector on one diagram.
    public class DiagramLinkInfo
    {
        public string ConnectorGuid { get; set; } = string.Empty;

        public bool Hidden { get; set; }

        public string Path { get; set; } = string.Empty;

        public string Geometry { get; set; } = string.Empty;

        public string Style { get; set; } = string.Empty;

        public int InstanceId { get; set; }

        // Line color as #RRGGBB (null if the link uses the default color) and line width (null
        // if not set), read from the Color and LWidth keys of Style.
        public string? LineColor { get; set; }

        public int? LineWidth { get; set; }
    }
}
