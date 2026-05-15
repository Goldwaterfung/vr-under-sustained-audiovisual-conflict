using UnityEngine;
using TrustYourEars.Experiment.Math;

namespace TrustYourEars.Experiment.Tracking
{
    public sealed class HandPointer
    {
        private readonly Transform _controller;

        public HandPointer(Transform controller)
        {
            _controller = controller;
        }

        public bool TryGetAngles(out SphericalAngles angles)
        {
            angles = default;
            if (_controller == null) return false;

            angles = SphericalUtil.FromDirection(_controller.forward);
            return true;
        }
    }
}
