using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Rufa
{
    /// <summary>
    /// Lesson 11's meter, in Play in the editor: a line per station in the Game view's top left corner, with the particles alive,
    /// the screens repainted as its judge sees it, the most of both over the last seconds, and the textures' memory on the
    /// headset; green within the station's budget, red over it, and under it what the numbers do not say. Off in builds: on the
    /// headset the wrist panel reads the GPU's own time.
    /// </summary>
    public sealed class EffectsMeter : MonoBehaviour
    {
        /// <summary>The MB of an effect's textures on the headset: only the editor knows the import settings, and sets this.</summary>
        public static Func<GameObject, float> Megabytes;

        /// <summary>The lines of the last measure.</summary>
        public string Lines { get; private set; } = "";

        const float Window = 5f;   // the most is the most seen in the last seconds
        readonly Dictionary<EffectBudget, List<(float time, int particles, float screens)>> seen = new();
        GUIStyle style;

        void Awake() => enabled = Application.isEditor;

        void Update()
        {
            if (Time.frameCount % 5 == 0) Measure(Time.time);   // five times fewer measures, the same numbers to the eye
        }

        public void Measure(float now)
        {
            var text = new StringBuilder();
            foreach (var budget in FindObjectsByType<EffectBudget>(FindObjectsSortMode.None).OrderBy(b => b.name))
            {
                if (budget.judge == null) continue;
                int particles = EffectCost.Particles(budget.gameObject);
                float screens = EffectCost.Screens(budget.gameObject, budget.judge);
                if (!seen.TryGetValue(budget, out var list)) seen[budget] = list = new();
                list.Add((now, particles, screens));
                list.RemoveAll(s => s.time < now - Window);
                int most = list.Max(s => s.particles);
                float wide = list.Max(s => s.screens), megabytes = Megabytes?.Invoke(budget.gameObject) ?? 0f;
                bool over = most > budget.particles || wide > budget.screens || megabytes > budget.megabytes;
                text.AppendLine($"<color={(over ? "#ff6060" : "#70ff70")}><b>{budget.name}</b>   particelle {particles} (max {most} su {budget.particles}) · schermi {screens:0.00} (max {wide:0.00} su {budget.screens:0.00}) · {megabytes:0.0} MB su {budget.megabytes:0.0}</color>");
                foreach (var warning in EffectCost.Warnings(budget.gameObject)) text.AppendLine($"<color=#ffc040>      {warning}</color>");
            }
            Lines = text.ToString();
        }

        void OnGUI()
        {
            if (Lines.Length == 0) return;
            style ??= new GUIStyle(GUI.skin.label) { richText = true, fontSize = 14 };
            var size = style.CalcSize(new GUIContent(Lines));
            GUI.Box(new Rect(8f, 8f, size.x + 16f, size.y + 8f), GUIContent.none);
            GUI.Label(new Rect(16f, 12f, size.x + 8f, size.y + 4f), Lines, style);
        }
    }
}
