using System;
using TrustYourEars.Experiment.Math;

namespace TrustYourEars.Experiment.Models
{
    [Serializable]
    public sealed class HeadSample
    {
        public float TimeSec;
        public float AzimuthDeg;
        public float ElevationDeg;

        public HeadSample() { }

        public HeadSample(float timeSec, SphericalAngles angles)
        {
            TimeSec = timeSec;
            AzimuthDeg = angles.AzimuthDeg;
            ElevationDeg = angles.ElevationDeg;
        }
    }
}
