namespace MDD4All.MCP4EA.DataModels.Contracts.Mapping
{
    // Represents a DiagramLink: the placement of one connector on one diagram.
    public class DiagramLinkInfo
    {
        public string ConnectorGuid { get; set; } = string.Empty;

        public bool Hidden { get; set; }
    }
}
