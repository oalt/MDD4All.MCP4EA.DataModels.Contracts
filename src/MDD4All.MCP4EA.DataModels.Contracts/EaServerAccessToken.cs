using System;
using System.IO;
using System.Security.Cryptography;

namespace MDD4All.MCP4EA.DataModels.Contracts
{
    // The secret which the MCP server sends with every request to the EA server. Both processes
    // run as the same user and share it through a file in the user's local application data,
    // which other users of the computer and web pages cannot read.
    public static class EaServerAccessToken
    {
        public const string HeaderName = "X-MCP4EA-Token";

        private static string FilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                                       "MCP4EA", "easerver.token");

        // Returns the token of the current user and creates it on first use.
        public static string GetOrCreate()
        {
            string filePath = FilePath;

            if (!File.Exists(filePath))
            {
                Create(filePath);
            }

            return File.ReadAllText(filePath).Trim();
        }

        // Writes to a temporary file first, so the other process never reads a partial token.
        private static void Create(string filePath)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

            string temporaryFile = $"{filePath}.{Guid.NewGuid():N}.tmp";
            File.WriteAllText(temporaryFile, Convert.ToHexString(RandomNumberGenerator.GetBytes(32)));

            try
            {
                File.Move(temporaryFile, filePath);
            }
            catch (IOException) when (File.Exists(filePath))
            {
                // The other process has created the token in the meantime.
                File.Delete(temporaryFile);
            }
        }
    }
}
