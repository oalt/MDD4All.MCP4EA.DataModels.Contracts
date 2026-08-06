using System.Collections.Generic;

namespace MDD4All.MCP4EA.DataModels.Contracts.Mapping
{
    // Recursive element node used by get_package_tree; elements can contain
    // further elements, so this mirrors ElementInfo but nests its children
    // instead of only referencing them.
    public class ElementTreeNode
    {
        public string Guid { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public List<ElementTreeNode> ChildElements { get; set; } = new List<ElementTreeNode>();

        // Elements embedded within this element (e.g. Ports, Pins on an Activity/Part) - kept
        // separate from ChildElements since Enterprise Architect itself distinguishes them from
        // regular nested children (see ElementInfo.EmbeddedElements).
        public List<ElementTreeNode> EmbeddedElements { get; set; } = new List<ElementTreeNode>();

        public List<ConnectorReference> Connectors { get; set; } = new List<ConnectorReference>();
    }
}
