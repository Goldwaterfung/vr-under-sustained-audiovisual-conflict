using UnityEngine;

namespace TrustYourEars.Experiment.Math
{
    public static class SphericalUtil
    {
        // Protocol convention:
        // - 0° azimuth is Unity +Z
        // - Right (+X) is positive
        // - azimuth = atan2(x, z)
        public static SphericalAngles FromDirection(Vector3 direction)
        {
            if (direction == Vector3.zero)
            {
                return new SphericalAngles(0f, 0f);
            }

            Vector3 v = direction.normalized;
            float azimuthDeg = Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg;
            float elevationDeg = Mathf.Asin(Mathf.Clamp(v.y, -1f, 1f)) * Mathf.Rad2Deg;

            return new SphericalAngles(Wrap180(azimuthDeg), Mathf.Clamp(elevationDeg, -90f, 90f));
        }

        public static float Wrap180(float degrees)
        {
            degrees %= 360f;
            if (degrees > 180f) degrees -= 360f;
            if (degrees < -180f) degrees += 360f;
            return degrees;
        }

        public static float DeltaAzimuthDeg(float fromDeg, float toDeg)
        {
            return Wrap180(toDeg - fromDeg);
        }
    }
}
