using System;
using System.IO;
using TrustYourEars.Experiment.Models;
using TrustYourEars.Experiment.Logging;

namespace TrustYourEars.Experiment.Logging
{
    public sealed class ExperimentLogger
    {
        private readonly CsvTrialWriter _csvWriter = new CsvTrialWriter();
        private readonly JsonlTrialWriter _jsonlWriter = new JsonlTrialWriter();
        private readonly string _trialCsvPath;
        private readonly string _trialJsonlPath;
        private readonly bool _enableJsonl;

        public string SessionFolder { get; }
        public string TrialsCsvPath => _trialCsvPath;
        public string TrialsJsonlPath => _trialJsonlPath;
        public bool JsonlEnabled => _enableJsonl;

        public ExperimentLogger(string participantId, DateTime sessionStartUtc, string outputRootOverride = null, bool enableJsonl = true)
        {
            SessionFolder = PathUtil.GetSessionFolder(participantId, sessionStartUtc, outputRootOverride);
            _trialCsvPath = Path.Combine(SessionFolder, "trials.csv");
            _trialJsonlPath = Path.Combine(SessionFolder, "trials.jsonl");
            _enableJsonl = enableJsonl;

            _csvWriter.EnsureHeader(_trialCsvPath);
        }

        public void Append(TrialRecord record)
        {
            _csvWriter.Append(_trialCsvPath, record);
        }

        public void AppendJson(TrialJsonRecord record)
        {
            if (!_enableJsonl) return;
            _jsonlWriter.Append(_trialJsonlPath, record);
        }
    }
}
