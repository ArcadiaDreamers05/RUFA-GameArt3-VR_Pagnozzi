using System.Linq;
using TMPro;
using UnityEngine;

namespace Rufa
{
    /// <summary>
    /// Lesson 11's finale on the headset: on the wrist a button per effect of the roof, to switch it off and on and see what it
    /// costs, and Midnight, a ten-second countdown in the sky that plays the fireworks again from the start at zero.
    /// </summary>
    public sealed class Midnight : WristPanel
    {
        const float Countdown = 10f, Greeting = 4f;
        float left = -1f, shown;
        EffectBudget[] budgets;
        TextMeshPro sky;
        int button;

        public string SkyText => sky != null ? sky.text : "";

        protected override void AddTrials()
        {
            budgets = gameObject.scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<EffectBudget>(true)).ToArray();   // in the Hierarchy's order
            foreach (var budget in budgets)
            {
                var slot = budget.gameObject;
                trials.Add((slot.name, () => slot.activeSelf, on => slot.SetActive(on)));
            }
            button = trials.Count;
            trials.Add(("Mezzanotte!", () => left >= 0f, on => { if (on) StartCountdown(); }));
            sky = Sky();
        }

        protected override string Status => left >= 0f ? $"mezzanotte fra {Mathf.CeilToInt(left)}" : "";

        public void StartCountdown()
        {
            if (left < 0f) left = Countdown;
        }

        protected override void Update()
        {
            base.Update();
            Tick(Time.unscaledDeltaTime);
        }

        /// <summary>The countdown goes on by the given seconds; at zero the greeting, and the fireworks from the start.</summary>
        public void Tick(float seconds)
        {
            if (shown > 0f && (shown -= seconds) <= 0f) sky.text = "";
            if (left < 0f) return;
            left -= seconds;
            if (left > 0f) { sky.text = Mathf.CeilToInt(left).ToString(); return; }
            left = -1f;
            sky.text = "AUGURI!";
            shown = Greeting;
            Refresh(button);
            foreach (var budget in budgets.Where(b => b.atMidnight && b.gameObject.activeInHierarchy))
                foreach (var system in budget.GetComponentsInChildren<ParticleSystem>().Where(s => s.transform.parent.GetComponentInParent<ParticleSystem>() == null))
                {
                    system.Clear(true);
                    system.Play(true);
                }
        }

        // The countdown in big letters over the fireworks' launch point, turned toward whoever watches.
        TextMeshPro Sky()
        {
            var text = new GameObject("Conto alla rovescia").AddComponent<TextMeshPro>();
            var launch = budgets.FirstOrDefault(b => b.atMidnight);
            text.transform.position = (launch != null ? launch.transform.position : Vector3.zero) + Vector3.up * 14f;
            if (Camera.main != null) text.transform.rotation = Quaternion.LookRotation(text.transform.position - Camera.main.transform.position);
            text.fontSize = 60f;
            text.alignment = TextAlignmentOptions.Center;
            text.rectTransform.sizeDelta = new Vector2(30f, 10f);
            text.text = "";
            return text;
        }
    }
}
