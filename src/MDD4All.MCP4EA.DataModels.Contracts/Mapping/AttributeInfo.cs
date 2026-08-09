namespace MDD4All.MCP4EA.DataModels.Contracts.Mapping
{
    public class AttributeInfo
    {
        public string Guid { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string? Stereotype { get; set; }

        // Element ID of the classifying element (e.g. for a typed attribute), 0 if unset.
        public int ClassifierId { get; set; }

        public string Visibility { get; set; } = string.Empty;

        public bool IsStatic { get; set; }

        public string LowerBound { get; set; } = string.Empty;

        public string UpperBound { get; set; } = string.Empty;

        public bool IsCollection { get; set; }

        public int Pos { get; set; }

        public string Default { get; set; } = string.Empty;
    }
}
