namespace MDD4All.MCP4EA.DataModels.Contracts.Requests
{
    public class UpdateElementRequest
    {
        public string? Name { get; set; }

        public string? Stereotype { get; set; }

        public string? Notes { get; set; }

        public int? ClassifierId { get; set; }

        // Element ID of the new nesting parent element, or 0 to move this element back to being
        // a direct child of its package. Omit to leave the current parent unchanged.
        public int? ParentId { get; set; }

        // Numeric subtype qualifying Type, e.g. for StateNode 100 = ActivityInitial, 101 =
        // ActivityFinal; for Class 1 = Parameterised, 2 = Instantiated, 3 = Both; for Activity
        // 8 = composite. Meaning depends entirely on the element's Type - see EA's own Element.Subtype
        // documentation for the full table.
        public int? SubType { get; set; }
    }
}
