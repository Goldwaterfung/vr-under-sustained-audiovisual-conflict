using System.IO;
using System.Text;
using UnityEngine;

namespace TrustYourEars.Experiment.Logging
{
    public sealed class JsonlTrialWriter
    {
        public void Append(string filePath, object record)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filePath) ?? ".");

            string json = JsonUtility.ToJson(record, false);
            using var stream = new FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.Read);
            using var writer = new StreamWriter(stream, Encoding.UTF8);
            writer.WriteLine(json);
        }
    }
}
