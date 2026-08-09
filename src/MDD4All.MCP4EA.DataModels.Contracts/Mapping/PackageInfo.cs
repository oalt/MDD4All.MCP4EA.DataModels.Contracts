using System.Collections.Generic;

namespace MDD4All.MCP4EA.DataModels.Contracts.Mapping
{
    public class PackageInfo
    {
        public string Guid { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Notes { get; set; } = string.Empty;

        public string? Stereotype { get; set; }

        public string? ParentPackageGuid { get; set; }

        public List<ChildReference> SubPackages { get; set; } = new List<ChildReference>();

        public List<ChildReference> Elements { get; set; } = new List<ChildReference>();

        public List<ChildReference> Diagrams { get; set; } = new List<ChildReference>();
    }
}
