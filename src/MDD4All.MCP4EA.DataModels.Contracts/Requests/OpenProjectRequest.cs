namespace MDD4All.MCP4EA.DataModels.Contracts.Requests
{
    public class OpenProjectRequest
    {
        public string ProjectSource { get; set; } = string.Empty;

        public string? Username { get; set; }

        public string? Password { get; set; }
    }
}
