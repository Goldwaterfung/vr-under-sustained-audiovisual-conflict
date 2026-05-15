using System;
using System.IO;
using UnityEngine;

namespace TrustYourEars.Experiment.Logging
{
    public static class PathUtil
    {
        public static string GetSessionFolder(string participantId, DateTime sessionStartUtc)
        {
            return GetSessionFolder(participantId, sessionStartUtc, outputRootOverride: null);
        }

        public static string GetSessionFolder(string participantId, DateTime sessionStartUtc, string outputRootOverride)
        {
            string safeParticipant = MakeSafeFileName(participantId);
            string utc = sessionStartUtc.ToString("yyyyMMdd_HHmmss");

            string root = string.IsNullOrWhiteSpace(outputRootOverride)
                ? Application.persistentDataPath
                : outputRootOverride;

            return Path.Combine(
                root,
                $"Participant_{safeParticipant}",
                $"Session_{utc}");
        }

        public static string MakeSafeFileName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "Unknown";

            foreach (char c in Path.GetInvalidFileNameChars())
            {
                name = name.Replace(c, '_');
            }

            return name.Trim();
        }
    }
}
