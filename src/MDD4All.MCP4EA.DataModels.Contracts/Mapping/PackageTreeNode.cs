using System.Collections.Generic;

namespace MDD4All.MCP4EA.DataModels.Contracts.Mapping
{
    // Recursive package node returned by get_package_tree, so a whole
    // sub-tree can be fetched in a single call instead of navigating
    // package by package.
    public class PackageTreeNode
    {
        public string Guid { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public List<PackageTreeNode> SubPackages { get; set; } = new List<PackageTreeNode>();

        public List<ElementTreeNode> Elements { get; set; } = new List<ElementTreeNode>();

        public List<ChildReference> Diagrams { get; set; } = new List<ChildReference>();

        // Connectors of the package itself, only filled if connectors are requested.
        public List<ConnectorReference> Connectors { get; set; } = new List<ConnectorReference>();

        // True for a package below the maximum depth, whose content has not been loaded. Null otherwise.
        public bool? ContentOmitted { get; set; }
    }
}
