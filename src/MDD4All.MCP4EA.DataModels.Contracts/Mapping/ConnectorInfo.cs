using System.Collections.Generic;

namespace MDD4All.MCP4EA.DataModels.Contracts.Mapping
{
    public class ConnectorInfo
    {
        public string Guid { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        // Role at the Client (source) end, e.g. the owning property name in navigable ownership
        // connectors such as Aggregation/Composition.
        public string SourceRole { get; set; } = string.Empty;

        public string SourceElementGuid { get; set; } = string.Empty;

        public string TargetElementGuid { get; set; } = string.Empty;

        public string Direction { get; set; } = string.Empty;

        // Diagrams on which this connector is displayed as a DiagramLink;
        // symmetric to ElementInfo.UsedInDiagrams, can be empty.
        public List<ChildReference> ShownOnDiagrams { get; set; } = new List<ChildReference>();
    }
}
