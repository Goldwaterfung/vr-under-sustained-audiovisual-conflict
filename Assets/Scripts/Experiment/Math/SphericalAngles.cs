using System;

namespace TrustYourEars.Experiment.Math
{
    [Serializable]
    public readonly struct SphericalAngles
    {
        public readonly float AzimuthDeg;
        public readonly float ElevationDeg;

        public SphericalAngles(float azimuthDeg, float elevationDeg)
        {
            AzimuthDeg = azimuthDeg;
            ElevationDeg = elevationDeg;
        }

        public override string ToString() => $"(Az={AzimuthDeg:F1}°, El={ElevationDeg:F1}°)";
    }
}
