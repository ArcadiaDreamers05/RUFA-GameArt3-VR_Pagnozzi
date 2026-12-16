using UnityEngine;

namespace Rufa
{
    /// <summary>
    /// Lesson 11: what an effect may cost at its station of the roof, and the fixed camera it is judged from, so that everyone's
    /// numbers compare alike. It sits on the empty object the student fills with Particle Systems.
    /// </summary>
    public sealed class EffectBudget : MonoBehaviour
    {
        [Tooltip("The most particles alive at once, sub-emitters included.")]
        public int particles = 40;

        [Tooltip("How many times the effect may repaint the judge's whole picture: 1 is the whole image once more.")]
        public float screens = 0.5f;

        [Tooltip("The memory its textures may take on the headset, in MB.")]
        public float megabytes = 1f;

        [Tooltip("The fixed camera the effect is judged from.")]
        public Camera judge;

        [Tooltip("Played again from the start when the wrist panel's Midnight countdown ends.")]
        public bool atMidnight;
    }
}
