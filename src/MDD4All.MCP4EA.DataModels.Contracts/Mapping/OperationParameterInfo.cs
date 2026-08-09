namespace MDD4All.MCP4EA.DataModels.Contracts.Mapping
{
    public class OperationParameterInfo
    {
        // Empty when this parameter was supplied inline (e.g. as part of add_operation/
        // update_operation's wholesale parameter list) rather than read back from EA.
        public string? Guid { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        // Element ID (as a string, matching EA's own Parameter.ClassifierID), empty if unset.
        public string? ClassifierId { get; set; }

        public string? Notes { get; set; }

        public int? Position { get; set; }
    }
}
