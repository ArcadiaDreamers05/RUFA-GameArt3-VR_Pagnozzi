using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Rufa.Editor
{
    /// <summary>
    /// What the lesson 11 tutorial checks on the New Year's roof: each effect within its station's budget, played from the start
    /// outside Play and watched for some seconds; the steam that feels the wind; the fire that leafs through the lab's flipbook;
    /// fireworks whose rocket leaves a trail and bursts, with no real light per spark; two effects in the student's project.
    /// </summary>
    public static class EffectChecks
    {
        /// <summary>How long an effect is watched, and how often it is measured, in seconds.</summary>
        public const float Seconds = 8f, Step = 0.25f;

        /// <summary>The sample's folder: the project's effects are the ones of a scene outside it.</summary>
        public const string SampleFolder = "Lezione 11 - Effetti";

        /// <summary>
        /// Plays a copy of the effect from the start, outside Play, and keeps the most particles and screens seen from the judge.
        /// The copy lives in a preview scene of its own and is thrown away: the tutorial checks its lists every 2 seconds while
        /// the student works, and the effect in the Scene view must stay as it is. The MB are its textures' on the headset.
        /// </summary>
        public static (int particles, float screens, float megabytes) Measure(GameObject root, Camera judge)
        {
            var scene = EditorSceneManager.NewPreviewScene();
            var copy = Object.Instantiate(root, root.transform.position, root.transform.rotation);
            copy.transform.localScale = root.transform.lossyScale;
            SceneManager.MoveGameObjectToScene(copy, scene);   // a preview scene: the student's scene is not even marked as changed
            int particles = 0;
            float screens = 0f;
            try
            {
                var systems = EffectCost.Systems(copy).Where(s => s.transform.IsChildOf(copy.transform)).ToList();
                var tops = systems.Where(s => !systems.Any(o => o != s && s.transform.IsChildOf(o.transform))).ToList();   // the others play with them
                var children = systems.Except(tops).ToList();
                foreach (var s in tops) s.Simulate(0f, true, true, true);
                for (float t = Step; t <= Seconds + 0.001f; t += Step)
                {
                    foreach (var s in tops) s.Simulate(Step, true, false, true);
                    // Outside Play, the particles a parent's step gives to a sub-emitter bake only after a step of the
                    // sub-emitter's own, even a step of no time: without it Unity's bake fails.
                    foreach (var s in children) s.Simulate(0f, false, false, true);
                    particles = Mathf.Max(particles, EffectCost.Particles(copy));
                    screens = Mathf.Max(screens, EffectCost.Screens(copy, judge));
                }
            }
            finally
            {
                Object.DestroyImmediate(copy);
                EditorSceneManager.ClosePreviewScene(scene);
            }
            return (particles, screens, Megabytes(root));
        }

        /// <summary>The MB the textures of the effect's materials take on the headset: the lesson 9 meter's count.</summary>
        public static float Megabytes(GameObject root) => EffectCost.Systems(root)
            .Select(s => s.GetComponent<ParticleSystemRenderer>()).Where(r => r != null)
            .SelectMany(r => new[] { r.sharedMaterial, r.trailMaterial }).Where(m => m != null)
            .SelectMany(m => m.GetTexturePropertyNameIDs().Select(m.GetTexture)).Where(t => t != null).Distinct()
            .Select(t => AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(t)) as TextureImporter).Where(i => i != null)
            .Sum(i => TextureTools.QuestBytes(i)) / (1024f * 1024f);

        static EffectBudget Budget(string name) => GameObject.Find(name) is GameObject go && go.TryGetComponent(out EffectBudget b) ? b : null;

        /// <summary>The student's effect under the station's object plays and stays within the budget; the lab may ask for less.</summary>
        public static bool InBudget(string name, int? particles = null, float? screens = null)
        {
            if (Budget(name) is not EffectBudget budget || budget.judge == null || EffectCost.Systems(budget.gameObject).Count == 0) return false;
            var cost = Measure(budget.gameObject, budget.judge);
            return cost.particles > 0 && cost.particles <= (particles ?? budget.particles) && cost.screens <= (screens ?? budget.screens) && cost.megabytes <= budget.megabytes;
        }

        public static bool FeelsWind(string name) => GameObject.Find(name) is GameObject go && EffectCost.Systems(go).Any(s => s.externalForces.enabled);

        /// <summary>A system of the effect leafs through a 4 × 4 sheet of the lab, the student's or the spare one.</summary>
        public static bool Flipbook(string name) => GameObject.Find(name) is GameObject go && EffectCost.Systems(go).Any(s =>
            s.textureSheetAnimation is var sheet && sheet.enabled && sheet.mode == ParticleSystemAnimationMode.Grid && sheet.numTilesX == 4 && sheet.numTilesY == 4
            && s.GetComponent<ParticleSystemRenderer>() is ParticleSystemRenderer r && r.sharedMaterial != null && r.sharedMaterial.HasProperty("_BaseMap")
            && r.sharedMaterial.GetTexture("_BaseMap") is Texture t && AssetDatabase.GetAssetPath(t).Contains("/Laboratorio/"));

        /// <summary>A rocket that leaves a trail and bursts with a sub-emitter, and no real light per spark.</summary>
        public static bool RealFireworks(string name) => GameObject.Find(name) is GameObject go && EffectCost.Systems(go) is var all
            && all.Any(s => s.subEmitters.enabled && s.subEmitters.subEmittersCount > 0) && all.Any(s => s.trails.enabled) && all.All(s => !s.lights.enabled);

        /// <summary>At least the given number of Particle Systems in the open scene, the student's own, none with real lights.</summary>
        public static bool EffectsInProject(int count)
        {
            if (SceneManager.GetActiveScene().path.Contains("/" + SampleFolder + "/")) return false;
            var all = Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None);
            return all.Length >= count && all.All(s => !s.lights.enabled);
        }

        public const string MeasuresTemplate =
@"# Le misure della lezione 11

Al posto di ogni segnaposto tra « » scrivi il tuo numero o il tuo testo. I numeri li dà il contatore, in alto a sinistra nella Game view.

## La gara
Il fuoco: particelle, schermi e MB al momento della passerella: «da scrivere»
La neve: «da scrivere»
Il vapore: «da scrivere»
I fuochi d'artificio, al culmine: «da scrivere»
I tuoi punti nella classifica: «da scrivere»

## Il laboratorio
Il fuoco prima del flipbook, particelle e schermi: «da scrivere»
Il fuoco col flipbook, particelle e schermi: «da scrivere»
Le tue scelte da artista nel fuoco di Blender: «da scrivere»

## La finale sul visore
FPS e tempo della GPU con tutto acceso: «da scrivere»
Il tempo della GPU con ogni effetto spento, uno alla volta: «da scrivere»

## Il tuo progetto
I due effetti che hai messo, e dove: «da scrivere»
Il loro conto: particelle, schermi, MB: «da scrivere»
";
    }
}
