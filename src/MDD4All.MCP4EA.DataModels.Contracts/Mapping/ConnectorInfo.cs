using System.Collections.Generic;

namespace MDD4All.MCP4EA.DataModels.Contracts.Mapping
{
    public class ConnectorInfo
    {
        public string Guid { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Stereotype { get; set; } = string.Empty;

        public string SourceElementGuid { get; set; } = string.Empty;

        public string TargetElementGuid { get; set; } = string.Empty;

        public string Direction { get; set; } = string.Empty;

        public List<TaggedValueInfo> TaggedValues { get; set; } = new List<TaggedValueInfo>();

        // Diagrams on which this connector is displayed as a DiagramLink;
        // symmetric to ElementInfo.UsedInDiagrams, can be empty.
        public List<ChildReference> ShownOnDiagrams { get; set; } = new List<ChildReference>();
    }
}
