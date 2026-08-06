using System.Collections.Generic;

namespace MDD4All.MCP4EA.DataModels.Contracts.Mapping
{
    public class OperationInfo
    {
        public string Guid { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string ReturnType { get; set; } = string.Empty;

        public List<OperationParameterInfo> Parameters { get; set; } = new List<OperationParameterInfo>();
    }
}
