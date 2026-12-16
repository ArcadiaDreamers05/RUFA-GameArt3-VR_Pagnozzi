using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Rufa
{
    /// <summary>
    /// Lesson 10, the trials from the wrist: over the cured scene, each button puts back one of the studio's choices (the look,
    /// the live screens, a bigger render scale, no MSAA, HDR, the copies, no foveation) and the line on top shows what the
    /// headset measures, frames per second and GPU time over the last second. A world-space panel on the left wrist (VR) or in
    /// front of the camera on F1 (PC). At start the scene's look also decides the camera's post-processing: the studio turned
    /// it on for its look, and the cure turns it off with the look.
    /// </summary>
    public sealed class RenderingTrials : WristPanel
    {
        UniversalRenderPipelineAsset asset;
        int msaa; float scale; bool hdr, depth, opaque;

        protected override void AddTrials()
        {
            asset = UniversalRenderPipeline.asset;   // the headset's: in the editor, ScenePipeline has already made it current
            (msaa, scale, hdr, depth, opaque) = (asset.msaaSampleCount, asset.renderScale, asset.supportsHDR, asset.supportsCameraDepthTexture, asset.supportsCameraOpaqueTexture);
            var volumes = FindObjectsByType<Volume>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var live = FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(c => c.targetTexture != null).ToArray();

            trials.Add(("Look VHS", () => volumes.Any(v => v.isActiveAndEnabled), on =>
            {
                foreach (var v in volumes) { v.enabled = on; if (on) v.gameObject.SetActive(true); }
                Post(on);
            }));
            trials.Add(("TV vive", () => live.Any(c => c.isActiveAndEnabled), on =>
            {
                foreach (var c in live) { c.enabled = on; if (on) c.gameObject.SetActive(true); }
            }));
            trials.Add(("Scala 1,5", () => asset.renderScale > 1.25f, on => asset.renderScale = on ? 1.5f : scale));
            trials.Add(("MSAA spento", () => asset.msaaSampleCount == 1, on => asset.msaaSampleCount = on ? 1 : msaa));
            trials.Add(("HDR", () => asset.supportsHDR, on => asset.supportsHDR = on || hdr));
            trials.Add(("Copie", () => asset.supportsCameraDepthTexture && asset.supportsCameraOpaqueTexture, on =>
            {
                asset.supportsCameraDepthTexture = on || depth;
                asset.supportsCameraOpaqueTexture = on || opaque;
            }));
            // Back to the level of the scene's FoveationLevel; a scene without it has no foveation to switch off.
            trials.Add(("Foveazione spenta", () => Foveation.GetLevel() == 0f,
                on => Foveation.SetLevel(on || FindAnyObjectByType<FoveationLevel>() is not FoveationLevel f ? 0f : f.level)));

            Post(trials[0].get());
        }

        protected override string Status => $"scala {asset.renderScale:0.0#} · foveazione {Foveation.GetLevel():0.##}";

        static void Post(bool on)
        {
            if (Camera.main != null) Camera.main.GetUniversalAdditionalCameraData().renderPostProcessing = on;
        }

        // In the editor the trials write into the URP asset, and an asset changed during Play stays changed: put it back.
        void OnDestroy()
        {
            if (asset != null)
                (asset.msaaSampleCount, asset.renderScale, asset.supportsHDR, asset.supportsCameraDepthTexture, asset.supportsCameraOpaqueTexture) = (msaa, scale, hdr, depth, opaque);
        }
    }
}
