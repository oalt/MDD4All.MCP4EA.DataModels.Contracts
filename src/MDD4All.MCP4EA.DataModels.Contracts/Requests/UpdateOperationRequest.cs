using System.Collections.Generic;
using MDD4All.MCP4EA.DataModels.Contracts.Mapping;

namespace MDD4All.MCP4EA.DataModels.Contracts.Requests
{
    public class UpdateOperationRequest
    {
        public string? Name { get; set; }

        public string? ReturnType { get; set; }

        public string? Stereotype { get; set; }

        // Element ID (as a string, matching EA's own Method.ClassifierID), or omit to leave unchanged.
        public string? ClassifierId { get; set; }

        public List<OperationParameterInfo>? Parameters { get; set; }
    }
}
