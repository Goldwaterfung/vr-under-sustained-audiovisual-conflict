using System;
using System.Collections.Generic;
using TrustYourEars.Game;

namespace TrustYourEars.Experiment.Models
{
    [Serializable]
    public sealed class TrialJsonRecord
    {
        public string ParticipantID;
        public string SessionStart_UtcIso;

        public int TrialID;
        public ExperimentalCondition Condition;

        public string Timestamp_Start_UtcIso;
        public string Timestamp_End_UtcIso;

        public bool Success;
        public int AttemptsAllowed;

        public List<HitAttemptRecord> Attempts = new List<HitAttemptRecord>();
    }
}
