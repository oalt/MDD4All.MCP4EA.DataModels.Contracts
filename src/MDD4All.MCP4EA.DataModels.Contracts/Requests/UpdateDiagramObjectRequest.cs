namespace MDD4All.MCP4EA.DataModels.Contracts.Requests
{
    public class UpdateDiagramObjectRequest
    {
        public double? Left { get; set; }

        public double? Top { get; set; }

        public double? Width { get; set; }

        public double? Height { get; set; }

        public int? Sequence { get; set; }
    }
}
