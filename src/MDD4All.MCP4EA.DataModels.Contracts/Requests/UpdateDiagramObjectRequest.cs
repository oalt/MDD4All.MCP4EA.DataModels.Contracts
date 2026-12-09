namespace MDD4All.MCP4EA.DataModels.Contracts.Requests
{
    public class UpdateDiagramObjectRequest
    {
        public double? Left { get; set; }

        public double? Top { get; set; }

        public double? Width { get; set; }

        public double? Height { get; set; }

        public int? Sequence { get; set; }

        // Position (offset from the element's default label position) and size of the element's
        // label, e.g. of a Port. Stored in the OX/OY and CX/CY values of the LBL= token in ObjectStyle.
        public int? LabelOffsetX { get; set; }

        public int? LabelOffsetY { get; set; }

        public int? LabelWidth { get; set; }

        public int? LabelHeight { get; set; }
    }
}
