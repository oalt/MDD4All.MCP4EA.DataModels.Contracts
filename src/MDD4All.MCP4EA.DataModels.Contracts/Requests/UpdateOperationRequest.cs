using System.Collections.Generic;
using MDD4All.MCP4EA.DataModels.Contracts.Mapping;

namespace MDD4All.MCP4EA.DataModels.Contracts.Requests
{
    public class UpdateOperationRequest
    {
        public string? Name { get; set; }

        public string? ReturnType { get; set; }

        public List<OperationParameterInfo>? Parameters { get; set; }
    }
}
