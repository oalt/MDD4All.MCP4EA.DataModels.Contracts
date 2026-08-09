using System.Collections.Generic;

namespace MDD4All.MCP4EA.DataModels.Contracts.Mapping
{
    public class DiagramInfo
    {
        public string Guid { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Notes { get; set; } = string.Empty;

        public string? Stereotype { get; set; }

        public string DiagramType { get; set; } = string.Empty;

        public string ParentPackageGuid { get; set; } = string.Empty;

        public List<DiagramObjectInfo> Objects { get; set; } = new List<DiagramObjectInfo>();

        public List<DiagramLinkInfo> Links { get; set; } = new List<DiagramLinkInfo>();
    }
}
