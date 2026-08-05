namespace MDD4All.MCP4EA.DataModels.Contracts.Requests
{
    public class CreateDiagramRequest
    {
        public string ParentPackageGuid { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string DiagramType { get; set; } = string.Empty;
    }
}
