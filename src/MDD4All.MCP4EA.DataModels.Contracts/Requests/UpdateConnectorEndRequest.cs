namespace MDD4All.MCP4EA.DataModels.Contracts.Requests
{
    public class UpdateConnectorEndRequest
    {
        public string? Role { get; set; }

        // 0 = None, 1 = Shared (hollow diamond), 2 = Composite (filled diamond).
        public int? Aggregation { get; set; }

        public string? Cardinality { get; set; }

        public string? Visibility { get; set; }

        // "Unspecified", "Navigable" or "Non-Navigable" - drives the connector's displayed Direction
        // for Aggregation/Composition connectors, which EA computes from this rather than accepting
        // a directly-set Connector.Direction.
        public string? Navigable { get; set; }
    }
}
