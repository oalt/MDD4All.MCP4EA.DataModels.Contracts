using System.Collections.Generic;

namespace MDD4All.MCP4EA.DataModels.Contracts.Mapping
{
    public class ElementInfo
    {
        public string Guid { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string? Stereotype { get; set; }

        public string Notes { get; set; } = string.Empty;

        public string? ParentPackageGuid { get; set; }

        public string? ParentElementGuid { get; set; }

        public List<ChildReference> ChildElements { get; set; } = new List<ChildReference>();

        // Elements embedded within this element (e.g. Ports, Pins on an Activity/Part) - kept
        // separate from ChildElements since Enterprise Architect itself distinguishes them from
        // regular nested children.
        public List<ChildReference> EmbeddedElements { get; set; } = new List<ChildReference>();

        public List<AttributeInfo> Attributes { get; set; } = new List<AttributeInfo>();

        public List<OperationInfo> Operations { get; set; } = new List<OperationInfo>();

        public List<TaggedValueInfo> TaggedValues { get; set; } = new List<TaggedValueInfo>();

        public List<ConnectorReference> Connectors { get; set; } = new List<ConnectorReference>();

        // Diagrams on which this element is displayed; can be empty since
        // model and view are separate concerns in Enterprise Architect.
        public List<ChildReference> UsedInDiagrams { get; set; } = new List<ChildReference>();
    }
}
