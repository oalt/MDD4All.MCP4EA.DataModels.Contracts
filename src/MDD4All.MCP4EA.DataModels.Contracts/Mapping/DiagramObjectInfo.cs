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

        // Display/tab order of this element among its siblings on the diagram.
        public int Sequence { get; set; }

        // Offset (OX/OY) and size (CX/CY) of the element's label, e.g. of a Port; 0 if not stored.
        public int LabelOffsetX { get; set; }

        public int LabelOffsetY { get; set; }

        public int LabelWidth { get; set; }

        public int LabelHeight { get; set; }
    }
}
