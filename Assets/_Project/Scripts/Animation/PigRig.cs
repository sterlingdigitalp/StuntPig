using UnityEngine;

namespace StuntPig.Integrations.Animation
{
    /// <summary>
    /// Transform references for the placeholder pig hierarchy.
    /// </summary>
    public sealed class PigRig : MonoBehaviour
    {
        public Transform PigRoot;
        public Transform Body;
        public Transform Head;
        public Transform Snout;
        public Transform EarLeft;
        public Transform EarRight;
        public Transform Tail;
        public Transform[] Legs;
        public Renderer BodyRenderer;
    }
}