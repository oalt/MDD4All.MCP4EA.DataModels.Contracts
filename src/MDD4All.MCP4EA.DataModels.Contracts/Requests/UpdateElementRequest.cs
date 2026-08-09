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
    }
}
