using System;
using System.Collections.Generic;
using UnityEngine;
using TrustYourEars.Experiment.Logging;
using TrustYourEars.Experiment.Math;
using TrustYourEars.Experiment.Metrics;
using TrustYourEars.Experiment.Models;
using TrustYourEars.Experiment.Tracking;
using TrustYourEars.Game;

namespace TrustYourEars.Experiment
{
    public sealed class ExperimentTrackingManager : MonoBehaviour
    {
        [Header("Session")]
        [SerializeField] private bool enableLogging = true;
        [SerializeField] private bool writeJsonlAttempts = true;
        [SerializeField] private string participantId = "P000";
        [Tooltip("Optional absolute output folder. If set, logs will be written here instead of Application.persistentDataPath.")]
        [SerializeField] private string outputRootFolderOverride = "";

        [Header("References (optional; auto-found if null)")]
        [SerializeField] private VRPlayerController playerController;
        [SerializeField] private TargetManager targetManager;
        [SerializeField] private LevelManager levelManager;
        [SerializeField] private Transform headTransform;

        [Header("Validity")]
        [SerializeField] private int rtMinMs = 150;
        [SerializeField] private int rtMaxMs = 5000;

        [Header("Attempts")]
        [SerializeField] private int attemptsAllowed = 3;
        [Tooltip("If true, after the last allowed attempt without hitting the real target, the trial is logged as failed and the next trial is spawned.")]
        [SerializeField] private bool autoAdvanceAfterAttemptsExhausted = true;

        private ExperimentRuntime _runtime;
        private ExperimentLogger _logger;

        private HeadTracker _headTracker;
        private TrialRuntime _trial;

        private bool _hasResponseThisTrial;
        private float _trialStartTime;

        private DateTime? _lastConfirmUtc;
        private SphericalAngles? _lastHandAtConfirm;
        private SphericalAngles? _lastHeadAtConfirm;
        private bool _hasCapturedResponseThisTrial;

        private readonly List<HitAttemptRecord> _attempts = new List<HitAttemptRecord>(8);

        private int _scheduledTrials = -1;
        private int _completedCsvRows;
        private bool _invariantReported;

        private void Awake()
        {
            if (headTransform == null)
            {
                Camera cam = Camera.main;
                if (cam != null) headTransform = cam.transform;
            }

            _runtime = new ExperimentRuntime(participantId, DateTime.UtcNow);

            if (enableLogging)
            {
                _logger = new ExperimentLogger(
                    _runtime.ParticipantId,
                    _runtime.SessionStartUtc,
                    outputRootFolderOverride,
                    writeJsonlAttempts);
                Debug.Log($"[Experiment] Logging to CSV: {_logger.TrialsCsvPath}");
                if (_logger.JsonlEnabled)
                {
                    Debug.Log($"[Experiment] Logging to JSONL: {_logger.TrialsJsonlPath}");
                }
                else
                {
                    Debug.Log("[Experiment] JSONL attempts logging is disabled.");
                }
            }

            if (headTransform != null)
            {
                _headTracker = new HeadTracker(headTransform);
            }
        }

        private void OnEnable()
        {
            if (targetManager == null) targetManager = TargetManager.Instance;
            if (levelManager == null) levelManager = LevelManager.Instance;
            if (playerController == null) playerController = FindFirstObjectByType<VRPlayerController>();
        }

        private void Start()
        {
            if (targetManager != null)
            {
                targetManager.StimulusSpawned += OnStimulusSpawned;
            }

            if (playerController != null)
            {
                playerController.ConfirmPerformed += OnConfirm;
                playerController.FireAttempted += OnFireAttempted;
            }

            TargetScript.RealTargetHit += OnRealTargetHit;
        }

        private void OnDisable()
        {
            if (targetManager != null)
            {
                targetManager.StimulusSpawned -= OnStimulusSpawned;
            }

            if (playerController != null)
            {
                playerController.ConfirmPerformed -= OnConfirm;
                playerController.FireAttempted -= OnFireAttempted;
            }

            TargetScript.RealTargetHit -= OnRealTargetHit;
        }

        private void Update()
        {
            _headTracker?.Tick();
        }

        private void OnStimulusSpawned(Transform target, Transform decoy)
        {
            if (levelManager == null)
            {
                Debug.LogWarning("[Experiment] Targets spawned, but LevelManager is missing.");
                return;
            }

            LevelData levelData = levelManager.GetCurrentLevelData();
            if (levelData == null)
            {
                Debug.LogWarning("[Experiment] Targets spawned, but current LevelData is null.");
                return;
            }

            _trialStartTime = Time.time;
            _hasResponseThisTrial = false;
            _hasCapturedResponseThisTrial = false;

            _lastConfirmUtc = null;
            _lastHandAtConfirm = null;
            _lastHeadAtConfirm = null;

            _attempts.Clear();

            _trial = new TrialRuntime
            {
                TrialId = levelManager.GetCurrentTrialNumber1Based(),
                Condition = levelData.experimentalCondition,
                StartUtc = DateTime.UtcNow,
            };

            if (_scheduledTrials <= 0 && levelManager != null)
            {
                _scheduledTrials = levelManager.GetTotalTrialCount();
            }

            if (TryResolveCurrentTargetAngles(out SphericalAngles targetAngles, out string groundTruthSource))
            {
                _trial.TargetAngles = targetAngles;
                _trial.GroundTruthSource = groundTruthSource;
            }

            if (TryResolveCurrentDecoyAngles(out SphericalAngles decoyAngles))
            {
                _trial.DecoyAngles = decoyAngles;
            }

            _headTracker?.BeginTrial(_trialStartTime);
        }

        private void OnConfirm(Transform controller)
        {
            // Hit-driven protocol:
            // - trigger press snapshots intended response direction/time
            // - trial is finalized only when the real target is hit
            if (_trial == null) return;
            if (_hasResponseThisTrial) return;

            CaptureResponseSnapshotIfNeeded(DateTime.UtcNow, controller);
        }

        private void OnFireAttempted(VRPlayerController.FireAttempt attempt)
        {
            if (_trial == null) return;
            if (_hasResponseThisTrial) return;

            CaptureResponseSnapshotIfNeeded(attempt.TimestampUtc, attempt.Controller);

            int index = _attempts.Count + 1;

            // Snapshot head + hand angles at the moment of firing
            SphericalAngles headAngles = default;
            if (headTransform != null)
            {
                headAngles = SphericalUtil.FromDirection(headTransform.forward);
            }

            SphericalAngles handAngles = default;
            if (attempt.Controller != null)
            {
                var handPointer = new HandPointer(attempt.Controller);
                if (handPointer.TryGetAngles(out SphericalAngles ha))
                {
                    handAngles = ha;
                }
            }

            // Record ground-truth target (and decoy if present) at the same moment.
            SphericalAngles targetAngles = default;
            bool hasTarget = TryResolveCurrentTargetAngles(out targetAngles);

            bool hasDecoy = false;
            SphericalAngles decoyAngles = default;
            hasDecoy = TryResolveCurrentDecoyAngles(out decoyAngles);

            var attemptRecord = new HitAttemptRecord
            {
                AttemptIndex = index,
                Timestamp_UtcIso = attempt.TimestampUtc.ToString("o"),
                RayHit = attempt.RayHit,
                Outcome = attempt.Outcome,
                HasHitPoint = attempt.RayHit,
                HitPointX = attempt.HitPoint.x,
                HitPointY = attempt.HitPoint.y,
                HitPointZ = attempt.HitPoint.z,

                Head_Azimuth_deg = headAngles.AzimuthDeg,
                Head_Elevation_deg = headAngles.ElevationDeg,
                Hand_Azimuth_deg = handAngles.AzimuthDeg,
                Hand_Elevation_deg = handAngles.ElevationDeg,

                Target_Azimuth_deg = targetAngles.AzimuthDeg,
                Target_Elevation_deg = targetAngles.ElevationDeg,

                HasDecoy = hasDecoy,
                Decoy_Azimuth_deg = decoyAngles.AzimuthDeg,
                Decoy_Elevation_deg = decoyAngles.ElevationDeg,
                Angular_Error_deg = hasTarget ? MetricsCalculator.AngularErrorDeg(targetAngles, handAngles) : 0f,
            };

            _attempts.Add(attemptRecord);

            // If attempts are exhausted without a real hit, finalize as failure (optional)
            if (attemptsAllowed > 0 && _attempts.Count >= attemptsAllowed)
            {
                bool alreadyHitReal = attempt.Outcome == VRPlayerController.FireOutcome.HitRealTarget;
                if (!alreadyHitReal && autoAdvanceAfterAttemptsExhausted)
                {
                    FinalizeTrial(success: false, endUtc: attempt.TimestampUtc, responseOutcome: attempt.Outcome.ToString());

                    if (LevelManager.Instance != null)
                    {
                        bool hasNext = LevelManager.Instance.AdvanceToNextTrialCondition();
                        if (hasNext && TargetManager.Instance != null)
                        {
                            TargetManager.Instance.RespawnTargets();
                        }
                        else if (!hasNext)
                        {
                            ReportSessionInvariantIfNeeded("attempts exhausted path");
                        }
                    }
                }
            }
        }

        private void OnRealTargetHit(TargetScript hitTarget)
        {
            if (_trial == null) return;
            if (_hasResponseThisTrial) return;

            // Only finalize if the hit object is the current real target (safety).
            if (targetManager != null && targetManager.RealTargetTransform != null)
            {
                if (hitTarget == null || hitTarget.transform != targetManager.RealTargetTransform) return;
            }

            DateTime clickUtc = _lastConfirmUtc ?? DateTime.UtcNow;
            CaptureResponseSnapshotIfNeeded(clickUtc, playerController != null ? playerController.ActiveController : null);
            FinalizeTrial(success: true, endUtc: clickUtc, responseOutcome: VRPlayerController.FireOutcome.HitRealTarget.ToString());
        }

        private void FinalizeTrial(bool success, DateTime endUtc, string responseOutcome)
        {
            if (_trial == null) return;
            if (_hasResponseThisTrial) return;

            // Ensure we only finalize once
            if (_hasResponseThisTrial == false)
            {
                _hasResponseThisTrial = true;
                _headTracker?.EndTrial();
            }

            if (!_trial.ClickUtc.HasValue)
            {
                _trial.ClickUtc = _lastConfirmUtc ?? endUtc;
            }

            if (!_trial.HeadAtClick.HasValue && _lastHeadAtConfirm.HasValue)
            {
                _trial.HeadAtClick = _lastHeadAtConfirm;
            }

            if (!_trial.HandAtClick.HasValue && _lastHandAtConfirm.HasValue)
            {
                _trial.HandAtClick = _lastHandAtConfirm;
            }

            if (!_trial.TargetAngles.HasValue && TryResolveCurrentTargetAngles(out SphericalAngles targetAngles, out string groundTruthSource))
            {
                _trial.TargetAngles = targetAngles;
                _trial.GroundTruthSource = groundTruthSource;
            }

            if (!_trial.DecoyAngles.HasValue && TryResolveCurrentDecoyAngles(out SphericalAngles decoyAngles))
            {
                _trial.DecoyAngles = decoyAngles;
            }

            if (_headTracker != null && _headTracker.TryGetAzimuthMeanStdDev(out float meanAz, out float stdAz))
            {
                _trial.HeadAzimuthMean = meanAz;
                _trial.HeadAzimuthStdDev = stdAz;
            }

            if (enableLogging && _logger != null)
            {
                TrialRecord record = BuildRecord(_trial, success, responseOutcome);
                _logger.Append(record);
                _completedCsvRows++;

                if (_scheduledTrials > 0 && record.TrialID >= _scheduledTrials)
                {
                    ReportSessionInvariantIfNeeded("last scheduled trial finalized");
                }
            }

            if (enableLogging && _logger != null)
            {
                var json = new TrialJsonRecord
                {
                    ParticipantID = _runtime.ParticipantId,
                    SessionStart_UtcIso = _runtime.SessionStartUtc.ToString("o"),
                    TrialID = _trial.TrialId,
                    Condition = _trial.Condition,
                    Timestamp_Start_UtcIso = _trial.StartUtc.ToString("o"),
                    Timestamp_End_UtcIso = endUtc.ToString("o"),
                    Success = success,
                    AttemptsAllowed = attemptsAllowed,
                };

                json.Attempts.AddRange(_attempts);
                _logger.AppendJson(json);
            }

            _trial = null;
        }

        private TrialRecord BuildRecord(TrialRuntime t, bool success, string responseOutcome)
        {
            bool missing = !t.TargetAngles.HasValue || !t.HandAtClick.HasValue || !t.ClickUtc.HasValue;

            int rtMs = 0;
            if (t.ClickUtc.HasValue)
            {
                rtMs = (int)System.Math.Round((t.ClickUtc.Value - t.StartUtc).TotalMilliseconds);
            }

            var record = new TrialRecord
            {
                TrialID = t.TrialId,
                Condition = t.Condition,
                ParticipantID = _runtime.ParticipantId,

                Timestamp_Start_UtcIso = t.StartUtc.ToString("o"),
                Timestamp_Click_UtcIso = t.ClickUtc?.ToString("o") ?? "",
                Response_Time_ms = rtMs,
                Trial_Success = success,
                Response_Outcome = responseOutcome ?? "",

                Target_Azimuth_deg = t.TargetAngles?.AzimuthDeg,
                Target_Elevation_deg = t.TargetAngles?.ElevationDeg,
                GroundTruth_Source = t.GroundTruthSource ?? "",
                Decoy_Azimuth_deg = t.DecoyAngles?.AzimuthDeg,
                Decoy_Elevation_deg = t.DecoyAngles?.ElevationDeg,

                Head_Azimuth_AtClick_deg = t.HeadAtClick?.AzimuthDeg,
                Head_Elevation_AtClick_deg = t.HeadAtClick?.ElevationDeg,
                Head_Azimuth_Mean_deg = t.HeadAzimuthMean,
                Head_Azimuth_StdDev_deg = t.HeadAzimuthStdDev,

                Hand_Azimuth_deg = t.HandAtClick?.AzimuthDeg,
                Hand_Elevation_deg = t.HandAtClick?.ElevationDeg,

                RT_Outlier = (rtMs < rtMinMs || rtMs > rtMaxMs),
                Missing_Data = missing,
            };

            if (t.TargetAngles.HasValue && t.HandAtClick.HasValue)
            {
                record.Angular_Error_deg = MetricsCalculator.AngularErrorDeg(t.TargetAngles.Value, t.HandAtClick.Value);
                record.Azimuth_Error_deg = MetricsCalculator.AzimuthErrorDeg(t.TargetAngles.Value, t.HandAtClick.Value);
                record.Elevation_Error_deg = MetricsCalculator.ElevationErrorDeg(t.TargetAngles.Value, t.HandAtClick.Value);
                record.Front_Back_Confusion = MetricsCalculator.FrontBackConfusion(t.TargetAngles.Value, t.HandAtClick.Value);
            }

            if (t.DecoyAngles.HasValue && t.HandAtClick.HasValue)
            {
                record.Decoy_Distance_deg = GreatCircle.DistanceDeg(t.HandAtClick.Value, t.DecoyAngles.Value);
            }

            if (t.DecoyAngles.HasValue && t.HandAtClick.HasValue)
            {
                float dDecoy = GreatCircle.DistanceDeg(t.DecoyAngles.Value, t.HandAtClick.Value);
                record.Visual_Bias_Index = MetricsCalculator.VisualBiasIndex(record.Angular_Error_deg, dDecoy);
            }

            if (t.DecoyAngles.HasValue && t.HeadAtClick.HasValue && t.Condition == ExperimentalCondition.Incongruent)
            {
                float headDecoy = GreatCircle.DistanceDeg(t.DecoyAngles.Value, t.HeadAtClick.Value);
                record.Head_Decoy_Distance_deg = headDecoy;
                record.Visual_Attention_Valid = headDecoy < 30f;
            }

            if (t.HeadAtClick.HasValue && t.HandAtClick.HasValue)
            {
                record.Head_Hand_Dissociation_deg = GreatCircle.DistanceDeg(t.HeadAtClick.Value, t.HandAtClick.Value);
            }

            return record;
        }

        private bool CaptureResponseSnapshotIfNeeded(DateTime timestampUtc, Transform controller)
        {
            if (_trial == null) return false;
            if (_hasCapturedResponseThisTrial) return false;

            _hasCapturedResponseThisTrial = true;
            _lastConfirmUtc = timestampUtc;
            _trial.ClickUtc = timestampUtc;

            if (headTransform != null)
            {
                _lastHeadAtConfirm = SphericalUtil.FromDirection(headTransform.forward);
                _trial.HeadAtClick = _lastHeadAtConfirm;
            }

            if (controller != null)
            {
                var handPointer = new HandPointer(controller);
                if (handPointer.TryGetAngles(out SphericalAngles handAngles))
                {
                    _lastHandAtConfirm = handAngles;
                    _trial.HandAtClick = handAngles;
                }
            }

            if (TryResolveCurrentTargetAngles(out SphericalAngles targetAngles, out string groundTruthSource))
            {
                _trial.TargetAngles = targetAngles;
                _trial.GroundTruthSource = groundTruthSource;
            }

            if (TryResolveCurrentDecoyAngles(out SphericalAngles decoyAngles))
            {
                _trial.DecoyAngles = decoyAngles;
            }

            return true;
        }

        private bool TryResolveCurrentTargetAngles(out SphericalAngles angles)
        {
            return TryResolveCurrentTargetAngles(out angles, out _);
        }

        private bool TryResolveCurrentTargetAngles(out SphericalAngles angles, out string sourceName)
        {
            angles = default;
            sourceName = "";

            if (headTransform == null || targetManager == null || targetManager.RealTargetTransform == null)
            {
                return false;
            }

            Transform sourceTransform = targetManager.RealTargetTransform;
            string sourceTag = "realTarget";
            if (_trial != null && _trial.Condition == ExperimentalCondition.Incongruent)
            {
                NavLoop navLoop = targetManager.RealTargetTransform.GetComponent<NavLoop>();
                if (navLoop != null && navLoop.SoundEmitterTransform != null)
                {
                    sourceTransform = navLoop.SoundEmitterTransform;
                    sourceTag = "soundEmitter";
                }
            }

            Vector3 dirToTarget = sourceTransform.position - headTransform.position;
            angles = SphericalUtil.FromDirection(dirToTarget);
            sourceName = sourceTag;
            return true;
        }

        private void ReportSessionInvariantIfNeeded(string context)
        {
            if (_invariantReported) return;
            if (_scheduledTrials <= 0) return;

            _invariantReported = true;
            int delta = _scheduledTrials - _completedCsvRows;

            if (delta == 0)
            {
                Debug.Log($"[Experiment] Session invariant OK ({context}): scheduled={_scheduledTrials}, csvRows={_completedCsvRows}.");
            }
            else
            {
                Debug.LogWarning($"[Experiment] Session invariant mismatch ({context}): scheduled={_scheduledTrials}, csvRows={_completedCsvRows}, delta={delta}.");
            }
        }

        private bool TryResolveCurrentDecoyAngles(out SphericalAngles angles)
        {
            angles = default;

            if (headTransform == null || targetManager == null || targetManager.DecoyTargetTransform == null)
            {
                return false;
            }

            Vector3 dirToDecoy = targetManager.DecoyTargetTransform.position - headTransform.position;
            angles = SphericalUtil.FromDirection(dirToDecoy);
            return true;
        }
    }
}
