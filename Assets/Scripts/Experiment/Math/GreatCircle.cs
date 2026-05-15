using UnityEngine;

namespace TrustYourEars.Experiment.Math
{
    public static class GreatCircle
    {
        public static float DistanceDeg(in SphericalAngles a, in SphericalAngles b)
        {
            float aAz = a.AzimuthDeg * Mathf.Deg2Rad;
            float aEl = a.ElevationDeg * Mathf.Deg2Rad;
            float bAz = b.AzimuthDeg * Mathf.Deg2Rad;
            float bEl = b.ElevationDeg * Mathf.Deg2Rad;

            // Great-circle distance formula (spherical law of cosines)
            float inner =
                Mathf.Sin(aEl) * Mathf.Sin(bEl) +
                Mathf.Cos(aEl) * Mathf.Cos(bEl) * Mathf.Cos(aAz - bAz);

            inner = Mathf.Clamp(inner, -1f, 1f);
            float dRad = Mathf.Acos(inner);
            return dRad * Mathf.Rad2Deg;
        }
    }
}
