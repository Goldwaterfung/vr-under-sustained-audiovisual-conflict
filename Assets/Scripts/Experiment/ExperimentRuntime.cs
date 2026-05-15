using System;

namespace TrustYourEars.Experiment
{
    [Serializable]
    public sealed class ExperimentRuntime
    {
        public string ParticipantId;
        public DateTime SessionStartUtc;

        public ExperimentRuntime(string participantId, DateTime sessionStartUtc)
        {
            ParticipantId = participantId;
            SessionStartUtc = sessionStartUtc;
        }
    }
}
