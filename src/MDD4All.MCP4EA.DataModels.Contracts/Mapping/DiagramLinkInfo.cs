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
    }
}
