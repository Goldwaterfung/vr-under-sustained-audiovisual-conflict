using TrustYourEars.Experiment.Math;

namespace TrustYourEars.Experiment.Metrics
{
    public static class MetricsCalculator
    {
        public static float AngularErrorDeg(in SphericalAngles target, in SphericalAngles hand)
        {
            return GreatCircle.DistanceDeg(target, hand);
        }

        public static float AzimuthErrorDeg(in SphericalAngles target, in SphericalAngles hand)
        {
            return SphericalUtil.DeltaAzimuthDeg(target.AzimuthDeg, hand.AzimuthDeg);
        }

        public static float ElevationErrorDeg(in SphericalAngles target, in SphericalAngles hand)
        {
            return hand.ElevationDeg - target.ElevationDeg;
        }

        // Proposal-defined FBC rule:
        // - Front hemisphere: |theta| <= 90
        // - Back hemisphere:  |theta| > 90
        // - Mirror azimuth: wrap180(180 - thetaTarget)
        // - FBC if pointing is opposite hemisphere AND |wrap180(thetaHand - thetaMirror)| < mirrorTolerance
        public static bool FrontBackConfusion(in SphericalAngles target, in SphericalAngles hand, float mirrorToleranceDeg = 30f)
        {
            bool targetFront = System.MathF.Abs(target.AzimuthDeg) <= 90f;
            bool handFront = System.MathF.Abs(hand.AzimuthDeg) <= 90f;
            if (targetFront == handFront) return false;

            float mirror = SphericalUtil.Wrap180(180f - target.AzimuthDeg);
            float diffToMirror = System.MathF.Abs(SphericalUtil.Wrap180(hand.AzimuthDeg - mirror));
            return diffToMirror < mirrorToleranceDeg;
        }

        public static float? VisualBiasIndex(float? dTargetDeg, float? dDecoyDeg)
        {
            if (!dTargetDeg.HasValue || !dDecoyDeg.HasValue) return null;

            float denom = dTargetDeg.Value + dDecoyDeg.Value;
            if (denom <= 0.0001f) return 0f;
            return (dTargetDeg.Value - dDecoyDeg.Value) / denom;
        }
    }
}
