namespace MDD4All.MCP4EA.DataModels.Contracts.Mapping
{
    // Distinguishes what a ChildReference points to, since packages can contain
    // sub-packages, elements and diagrams at the same time.
    public enum ReferenceKind
    {
        Package,
        Element,
        Diagram,
        Connector
    }
}
