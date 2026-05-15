using System;
using UnityEngine;
using TrustYourEars.Experiment.Math;

namespace TrustYourEars.Experiment.Tracking
{
    public sealed class HeadTracker
    {
        private readonly Transform _head;

        private bool _active;
        private float _trialStartTime;

        private int _count;
        private float _sumElev;
        private float _sumElevSq;

        // Circular stats for azimuth
        private float _sumSinAz;
        private float _sumCosAz;

        public HeadTracker(Transform head)
        {
            _head = head;
        }

        public void BeginTrial(float trialStartTime)
        {
            _active = true;
            _trialStartTime = trialStartTime;

            _count = 0;
            _sumElev = 0f;
            _sumElevSq = 0f;
            _sumSinAz = 0f;
            _sumCosAz = 0f;
        }

        public void EndTrial()
        {
            _active = false;
        }

        public void Tick()
        {
            if (!_active || _head == null) return;

            SphericalAngles angles = SphericalUtil.FromDirection(_head.forward);
            float t = Time.time - _trialStartTime;

            AddSample(t, angles);
        }

        private void AddSample(float tSec, SphericalAngles angles)
        {
            _count++;

            float azRad = angles.AzimuthDeg * Mathf.Deg2Rad;
            _sumSinAz += Mathf.Sin(azRad);
            _sumCosAz += Mathf.Cos(azRad);

            _sumElev += angles.ElevationDeg;
            _sumElevSq += angles.ElevationDeg * angles.ElevationDeg;
        }

        public bool TryGetAzimuthMeanStdDev(out float meanAzimuthDeg, out float stdDevAzimuthDeg)
        {
            meanAzimuthDeg = 0f;
            stdDevAzimuthDeg = 0f;

            if (_count <= 0) return false;

            float meanRad = Mathf.Atan2(_sumSinAz, _sumCosAz);
            meanAzimuthDeg = SphericalUtil.Wrap180(meanRad * Mathf.Rad2Deg);

            float R = Mathf.Sqrt(_sumSinAz * _sumSinAz + _sumCosAz * _sumCosAz) / _count;
            R = Mathf.Clamp(R, 0.000001f, 1f);

            // Circular standard deviation (radians): sqrt(-2 ln R)
            float circStdRad = Mathf.Sqrt(-2f * Mathf.Log(R));
            stdDevAzimuthDeg = circStdRad * Mathf.Rad2Deg;
            return true;
        }
    }
}
