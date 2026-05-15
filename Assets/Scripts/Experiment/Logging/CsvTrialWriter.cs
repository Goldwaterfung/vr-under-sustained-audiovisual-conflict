using System;
using System.Globalization;
using System.IO;
using System.Text;
using TrustYourEars.Experiment.Models;

namespace TrustYourEars.Experiment.Logging
{
    public sealed class CsvTrialWriter
    {
        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

        public void EnsureHeader(string filePath)
        {
            if (File.Exists(filePath)) return;

            Directory.CreateDirectory(Path.GetDirectoryName(filePath) ?? ".");
            File.WriteAllText(filePath, GetHeaderLine() + "\n", Encoding.UTF8);
        }

        public void Append(string filePath, TrialRecord r)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filePath) ?? ".");

            using var stream = new FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.Read);
            using var writer = new StreamWriter(stream, Encoding.UTF8);
            writer.WriteLine(ToCsvLine(r));
        }

        private static string GetHeaderLine()
        {
            return string.Join(",",
                "TrialID",
                "Condition",
                "ParticipantID",
                "Timestamp_Start",
                "Timestamp_Click",
                "Response_Time_ms",
                "Trial_Success",
                "Response_Outcome",
                "Target_Azimuth_deg",
                "Target_Elevation_deg",
                "GroundTruth_Source",
                "Decoy_Azimuth_deg",
                "Decoy_Elevation_deg",
                "Head_Azimuth_AtClick_deg",
                "Head_Elevation_AtClick_deg",
                "Head_Azimuth_Mean_deg",
                "Head_Azimuth_StdDev_deg",
                "Visual_Attention_Valid",
                "Head_Decoy_Distance_deg",
                "Hand_Azimuth_deg",
                "Hand_Elevation_deg",
                "Angular_Error_deg",
                "Azimuth_Error_deg",
                "Elevation_Error_deg",
                "Front_Back_Confusion",
                "Decoy_Distance_deg",
                "Visual_Bias_Index",
                "Head_Hand_Dissociation_deg",
                "RT_Outlier",
                "Missing_Data");
        }

        private static string ToCsvLine(TrialRecord r)
        {
            // Keep it simple: values are numeric/bool/ISO strings without commas.
            return string.Join(",",
                r.TrialID.ToString(Invariant),
                r.Condition.ToString(),
                Escape(r.ParticipantID),
                Escape(r.Timestamp_Start_UtcIso),
                Escape(r.Timestamp_Click_UtcIso),
                r.Response_Time_ms.ToString(Invariant),
                r.Trial_Success ? "True" : "False",
                Escape(r.Response_Outcome),
                F(r.Target_Azimuth_deg),
                F(r.Target_Elevation_deg),
                Escape(r.GroundTruth_Source),
                F(r.Decoy_Azimuth_deg),
                F(r.Decoy_Elevation_deg),
                F(r.Head_Azimuth_AtClick_deg),
                F(r.Head_Elevation_AtClick_deg),
                F(r.Head_Azimuth_Mean_deg),
                F(r.Head_Azimuth_StdDev_deg),
                B(r.Visual_Attention_Valid),
                F(r.Head_Decoy_Distance_deg),
                F(r.Hand_Azimuth_deg),
                F(r.Hand_Elevation_deg),
                F(r.Angular_Error_deg),
                F(r.Azimuth_Error_deg),
                F(r.Elevation_Error_deg),
                B(r.Front_Back_Confusion),
                F(r.Decoy_Distance_deg),
                F(r.Visual_Bias_Index),
                F(r.Head_Hand_Dissociation_deg),
                r.RT_Outlier ? "True" : "False",
                r.Missing_Data ? "True" : "False");
        }

        private static string F(float? v) => v.HasValue ? v.Value.ToString("0.###", Invariant) : "";
        private static string B(bool? v) => v.HasValue ? (v.Value ? "True" : "False") : "";

        private static string Escape(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            if (!s.Contains(",") && !s.Contains("\"") && !s.Contains("\n")) return s;
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        }
    }
}
