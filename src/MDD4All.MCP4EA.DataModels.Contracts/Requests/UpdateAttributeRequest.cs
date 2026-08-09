namespace MDD4All.MCP4EA.DataModels.Contracts.Requests
{
    public class UpdateAttributeRequest
    {
        public string? Name { get; set; }

        public string? Type { get; set; }

        public string? Stereotype { get; set; }

        // Element ID of the classifying element, or omit to leave unchanged.
        public int? ClassifierId { get; set; }

        public string? Visibility { get; set; }

        public bool? IsStatic { get; set; }

        public string? LowerBound { get; set; }

        public string? UpperBound { get; set; }

        public bool? IsCollection { get; set; }

        public int? Pos { get; set; }

        public string? Default { get; set; }
    }
}
