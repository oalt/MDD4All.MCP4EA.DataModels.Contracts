namespace MDD4All.MCP4EA.DataModels.Contracts.Mapping
{
    // Lightweight pointer to a package, element, diagram or connector, used
    // wherever a container just needs to list its children or usages
    // instead of returning the full object.
    public class ChildReference
    {
        public string Guid { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public ReferenceKind Kind { get; set; }
    }
}
