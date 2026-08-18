namespace MDD4All.MCP4EA.DataModels.Contracts.Mapping
{
    public class ConnectorEndInfo
    {
        public string ConnectorGuid { get; set; } = string.Empty;

        // "Source" (the connector's Client end) or "Target" (the connector's Supplier end),
        // matching the source/target naming used by create_connector and update_connector.
        public string End { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        // 0 = None, 1 = Shared (hollow diamond), 2 = Composite (filled diamond).
        public int Aggregation { get; set; }

        public string Cardinality { get; set; } = string.Empty;

        public string Visibility { get; set; } = string.Empty;

        public string Navigable { get; set; } = string.Empty;
    }
}
