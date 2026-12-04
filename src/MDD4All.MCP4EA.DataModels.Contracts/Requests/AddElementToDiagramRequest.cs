namespace MDD4All.MCP4EA.DataModels.Contracts.Requests
{
    public class AddElementToDiagramRequest
    {
        public string ElementGuid { get; set; } = string.Empty;

        public double? Left { get; set; }

        public double? Top { get; set; }

        public double? Width { get; set; }

        public double? Height { get; set; }
    }
}
