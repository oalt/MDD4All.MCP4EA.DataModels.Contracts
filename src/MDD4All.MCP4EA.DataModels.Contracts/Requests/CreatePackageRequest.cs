namespace MDD4All.MCP4EA.DataModels.Contracts.Requests
{
    public class CreatePackageRequest
    {
        public string ParentPackageGuid { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;
    }
}
