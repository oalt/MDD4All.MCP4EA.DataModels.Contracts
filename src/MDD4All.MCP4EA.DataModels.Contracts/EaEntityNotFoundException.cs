using System;

namespace MDD4All.MCP4EA.DataModels.Contracts
{
    // Thrown by EaComRepository when a package, element, diagram or
    // connector GUID does not resolve to an existing entity. Shared between
    // MDD4All.MCP4EA.EaServer (where it is thrown) and MDD4All.MCP4EA.Server
    // (where the HTTP proxy re-throws it after a 404 response), so both sides
    // agree on the same exception type.
    public class EaEntityNotFoundException : Exception
    {
        public EaEntityNotFoundException(string message) : base(message)
        {
        }
    }
}
