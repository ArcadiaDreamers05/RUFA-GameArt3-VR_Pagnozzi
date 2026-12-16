using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Rufa.Editor
{
    /// <summary>
    /// Lesson 11's tools: the bill of every effect of the open scene against its station's budget, and the flipbook, the frames
    /// rendered in Blender put in one texture in the order the Texture Sheet Animation reads them.
    /// </summary>
    public static class EffectTools
    {
        // The meter in Play learns the textures' memory on the headset from the editor: the runtime does not see the import settings.
        [InitializeOnLoadMethod]
        static void Hook() => EffectsMeter.Megabytes = EffectChecks.Megabytes;

        [MenuItem("RUFA/Strumenti/Effetti: il conto (scena aperta)")]
        public static void Bill() => Debug.Log(BillOf(Object.FindObjectsByType<EffectBudget>(FindObjectsSortMode.None)));

        public static string BillOf(EffectBudget[] budgets)
        {
            var table = new StringBuilder("RUFA: il conto degli effetti, visti dalla camera del giudice\neffetto | particelle | schermi | MB sul visore\n");
            foreach (var budget in budgets.OrderBy(b => b.name))
            {
                if (budget.judge == null) { table.AppendLine($"{budget.name} | senza camera del giudice"); continue; }
                var (particles, screens, megabytes) = EffectChecks.Measure(budget.gameObject, budget.judge);
                table.AppendLine($"{budget.name} | {particles} su {budget.particles} | {screens:0.00} su {budget.screens:0.00} | {megabytes:0.0} su {budget.megabytes:0.0}");
                foreach (var warning in EffectCost.Warnings(budget.gameObject)) table.AppendLine("  attenzione: " + warning);
            }
            return table.ToString();
        }

        [MenuItem("RUFA/Strumenti/Flipbook: unisci i fotogrammi (cartella selezionata)")]
        public static void PackSelected()
        {
            string folder = AssetDatabase.GetAssetPath(Selection.activeObject);
            if (!AssetDatabase.IsValidFolder(folder)) { Debug.LogWarning("RUFA: nella finestra Project seleziona la cartella dei fotogrammi."); return; }
            string sheet = Pack(folder);
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<Texture2D>(sheet);
            Debug.Log($"RUFA: il flipbook è pronto, {sheet}");
        }

        /// <summary>
        /// The PNGs of the folder, in name order, in one texture next to the folder: the first frame top left, then row by row,
        /// as the Texture Sheet Animation reads it. 16 frames of 256 pixels make a 1024 sheet of 4 × 4.
        /// </summary>
        public static string Pack(string folder)
        {
            var frames = Directory.GetFiles(folder, "*.png").OrderBy(Path.GetFileName, StringComparer.Ordinal).ToArray();
            if (frames.Length < 2) throw new ArgumentException($"In {folder} servono almeno due fotogrammi PNG.");
            int columns = Mathf.CeilToInt(Mathf.Sqrt(frames.Length)), rows = Mathf.CeilToInt(frames.Length / (float)columns);
            var first = Load(frames[0]);
            int w = first.width, h = first.height;
            var sheet = new Texture2D(w * columns, h * rows, TextureFormat.RGBA32, false);
            sheet.SetPixels32(new Color32[sheet.width * sheet.height]);   // the empty cells stay transparent
            for (int i = 0; i < frames.Length; i++)
            {
                var frame = i == 0 ? first : Load(frames[i]);
                if (frame.width != w || frame.height != h) throw new ArgumentException($"{Path.GetFileName(frames[i])} non è grande come il primo fotogramma.");
                sheet.SetPixels32(i % columns * w, (rows - 1 - i / columns) * h, w, h, frame.GetPixels32());   // a texture's rows start at the bottom
            }
            string output = $"{Path.GetDirectoryName(folder).Replace('\\', '/')}/{Path.GetFileName(folder)} {columns}x{rows}.png";
            File.WriteAllBytes(output, sheet.EncodeToPNG());
            AssetDatabase.ImportAsset(output);
            var importer = (TextureImporter)AssetImporter.GetAtPath(output);
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.Compressed;
            importer.maxTextureSize = Mathf.NextPowerOfTwo(Mathf.Max(sheet.width, sheet.height));
            importer.SaveAndReimport();
            return output;
        }

        static Texture2D Load(string path)
        {
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            texture.LoadImage(File.ReadAllBytes(path));
            return texture;
        }
    }
}
