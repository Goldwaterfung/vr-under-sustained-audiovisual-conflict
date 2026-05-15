using System;
using TrustYourEars.Experiment.Math;
using TrustYourEars.Game;

namespace TrustYourEars.Experiment
{
    [Serializable]
    public sealed class TrialRuntime
    {
        public int TrialId;
        public ExperimentalCondition Condition;

        public DateTime StartUtc;
        public DateTime? ClickUtc;

        public SphericalAngles? TargetAngles;
        public SphericalAngles? DecoyAngles;

        public SphericalAngles? HeadAtClick;
        public SphericalAngles? HandAtClick;

        public string GroundTruthSource;

        public float? HeadAzimuthMean;
        public float? HeadAzimuthStdDev;
    }
}
