using System;
using UnityEngine;

namespace TrustYourEars.Game
{
    [Serializable]
    public readonly struct StimulusPlacement
    {
        public readonly Transform Target;
        public readonly Transform Decoy;

        public StimulusPlacement(Transform target, Transform decoy)
        {
            Target = target;
            Decoy = decoy;
        }
    }
}
