namespace MDD4All.MCP4EA.DataModels.Contracts.Mapping
{
    // Represents a DiagramObject: the placement of one element on one diagram.
    public class DiagramObjectInfo
    {
        public string ElementGuid { get; set; } = string.Empty;

        public double Left { get; set; }

        public double Top { get; set; }

        public double Width { get; set; }

        public double Height { get; set; }
    }
}
