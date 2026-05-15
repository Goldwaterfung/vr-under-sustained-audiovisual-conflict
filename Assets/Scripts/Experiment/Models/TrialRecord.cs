using System;
using TrustYourEars.Game;

namespace TrustYourEars.Experiment.Models
{
    [Serializable]
    public sealed class TrialRecord
    {
        public int TrialID;
        public ExperimentalCondition Condition;
        public string ParticipantID;

        public string Timestamp_Start_UtcIso;
        public string Timestamp_Click_UtcIso;
        public int Response_Time_ms;
        public bool Trial_Success;
        public string Response_Outcome;

        public float? Target_Azimuth_deg;
        public float? Target_Elevation_deg;
        public string GroundTruth_Source;
        public float? Decoy_Azimuth_deg;
        public float? Decoy_Elevation_deg;

        public float? Head_Azimuth_AtClick_deg;
        public float? Head_Elevation_AtClick_deg;
        public float? Head_Azimuth_Mean_deg;
        public float? Head_Azimuth_StdDev_deg;
        public bool? Visual_Attention_Valid;
        public float? Head_Decoy_Distance_deg;

        public float? Hand_Azimuth_deg;
        public float? Hand_Elevation_deg;

        public float? Angular_Error_deg;
        public float? Azimuth_Error_deg;
        public float? Elevation_Error_deg;
        public bool? Front_Back_Confusion;
        public float? Decoy_Distance_deg;
        public float? Visual_Bias_Index;
        public float? Head_Hand_Dissociation_deg;

        public bool RT_Outlier;
        public bool Missing_Data;
    }
}
