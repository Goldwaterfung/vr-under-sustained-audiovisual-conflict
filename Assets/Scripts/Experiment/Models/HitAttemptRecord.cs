using System;
using UnityEngine;
using TrustYourEars.Game;

namespace TrustYourEars.Experiment.Models
{
    [Serializable]
    public sealed class HitAttemptRecord
    {
        public int AttemptIndex;
        public string Timestamp_UtcIso;

        public bool RayHit;
        public VRPlayerController.FireOutcome Outcome;

        public bool HasHitPoint;
        public float HitPointX;
        public float HitPointY;
        public float HitPointZ;

        public float Head_Azimuth_deg;
        public float Head_Elevation_deg;

        public float Hand_Azimuth_deg;
        public float Hand_Elevation_deg;

        public float Target_Azimuth_deg;
        public float Target_Elevation_deg;

        public bool HasDecoy;
        public float Decoy_Azimuth_deg;
        public float Decoy_Elevation_deg;

        public float Angular_Error_deg;
    }
}
