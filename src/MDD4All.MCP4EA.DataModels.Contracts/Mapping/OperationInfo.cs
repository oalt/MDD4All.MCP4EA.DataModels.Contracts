using System.Collections.Generic;

namespace MDD4All.MCP4EA.DataModels.Contracts.Mapping
{
    public class OperationInfo
    {
        public string Guid { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string ReturnType { get; set; } = string.Empty;

        public string? Stereotype { get; set; }

        // Element ID (as a string, matching EA's own Method.ClassifierID) of the classifying
        // element for the return type, empty if unset.
        public string ClassifierId { get; set; } = string.Empty;

        public List<OperationParameterInfo> Parameters { get; set; } = new List<OperationParameterInfo>();
    }
}
