using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Rufa
{
    /// <summary>
    /// Lesson 11, what an effect costs. The particles alive, sub-emitters included; and the screens it repaints as a camera sees
    /// it: the area its particles and trails cover on that camera's picture, over the picture's area. The GPU colours every pixel
    /// of a particle's quad, the transparent ones too, once per layer: the quads' area is what it pays for.
    /// </summary>
    public static class EffectCost
    {
        /// <summary>The proportions of every judge's picture, the 16:9 of the tutorial's Game view, whatever the window.</summary>
        public const float Aspect = 16f / 9f;

        /// <summary>Every Particle System of the effect: the ones under the root, and the sub-emitters they name.</summary>
        public static List<ParticleSystem> Systems(GameObject root)
        {
            var systems = root.GetComponentsInChildren<ParticleSystem>().ToList();
            for (int i = 0; i < systems.Count; i++)   // the list grows while it is walked: sub-emitters of sub-emitters count too
            {
                var sub = systems[i].subEmitters;
                if (!sub.enabled) continue;
                for (int s = 0; s < sub.subEmittersCount; s++)
                    if (sub.GetSubEmitterSystem(s) is ParticleSystem child && !systems.Contains(child)) systems.Add(child);
            }
            return systems;
        }

        public static int Particles(GameObject root) => Systems(root).Sum(s => s.particleCount);

        static Mesh baked;

        /// <summary>How many times the effect repaints the camera's whole picture, right now.</summary>
        public static float Screens(GameObject root, Camera camera)
        {
            if (baked == null) baked = new Mesh { hideFlags = HideFlags.HideAndDontSave };
            var worldToClip = Matrix4x4.Perspective(camera.fieldOfView, Aspect, camera.nearClipPlane, camera.farClipPlane) * camera.worldToCameraMatrix;
            const ParticleSystemBakeMeshOptions inTheWorld = ParticleSystemBakeMeshOptions.BakePosition | ParticleSystemBakeMeshOptions.BakeRotationAndScale;
            float total = 0f;
            foreach (var system in Systems(root))
            {
                if (system.particleCount == 0 || !system.TryGetComponent(out ParticleSystemRenderer renderer) || !renderer.enabled) continue;
                if (renderer.renderMode != ParticleSystemRenderMode.None)
                {
                    renderer.BakeMesh(baked, camera, inTheWorld);
                    total += Area(baked.vertices, baked.triangles, worldToClip);
                }
                if (system.trails.enabled)
                {
                    renderer.BakeTrailsMesh(baked, camera, inTheWorld);
                    total += Area(baked.vertices, baked.triangles, worldToClip);
                }
            }
            return total;
        }

        // The picture's four edges and the near plane, in clip space: a point is in front of the camera and inside the picture
        // when its dot product with every plane is not negative.
        static readonly Vector4[] Planes = { new(1, 0, 0, 1), new(-1, 0, 0, 1), new(0, 1, 0, 1), new(0, -1, 0, 1), new(0, 0, 1, 1) };

        /// <summary>The area the triangles cover on the picture, each clipped to the picture, over the picture's area.</summary>
        public static float Area(Vector3[] vertices, int[] triangles, Matrix4x4 worldToClip)
        {
            var clip = new Vector4[vertices.Length];
            for (int i = 0; i < vertices.Length; i++) clip[i] = worldToClip * new Vector4(vertices[i].x, vertices[i].y, vertices[i].z, 1f);
            List<Vector4> polygon = new(8), next = new(8);
            double area = 0;
            for (int t = 0; t + 2 < triangles.Length; t += 3)
            {
                polygon.Clear();
                polygon.Add(clip[triangles[t]]);
                polygon.Add(clip[triangles[t + 1]]);
                polygon.Add(clip[triangles[t + 2]]);
                foreach (var plane in Planes)
                {
                    Clip(polygon, next, plane);
                    (polygon, next) = (next, polygon);
                    if (polygon.Count < 3) break;
                }
                if (polygon.Count < 3) continue;
                double twice = 0;   // the shoelace formula, on the picture's coordinates from -1 to 1
                for (int i = 0; i < polygon.Count; i++)
                {
                    Vector4 a = polygon[i], b = polygon[(i + 1) % polygon.Count];
                    twice += (double)a.x / a.w * (b.y / b.w) - (double)b.x / b.w * (a.y / a.w);
                }
                area += System.Math.Abs(twice) / 2;
            }
            return (float)(area / 4);   // the picture is 2 by 2
        }

        // One step of Sutherland-Hodgman: keeps the part of the polygon on the plane's positive side.
        static void Clip(List<Vector4> input, List<Vector4> output, Vector4 plane)
        {
            output.Clear();
            for (int i = 0; i < input.Count; i++)
            {
                Vector4 a = input[i], b = input[(i + 1) % input.Count];
                float da = Vector4.Dot(plane, a), db = Vector4.Dot(plane, b);
                if (da >= 0f) output.Add(a);
                if ((da >= 0f) != (db >= 0f)) output.Add(a + (b - a) * (da / (da - db)));
            }
        }

        /// <summary>
        /// What the numbers do not say, each from Unity's documentation: real lights on the particles, collisions with the world, a
        /// high quality noise, and the shader features that need a texture the headset does not make.
        /// </summary>
        public static IEnumerable<string> Warnings(GameObject root)
        {
            foreach (var system in Systems(root))
            {
                if (system.lights.enabled) yield return $"{system.name}: il modulo Lights attacca luci vere alle particelle";
                if (system.collision.enabled && system.collision.type == ParticleSystemCollisionType.World) yield return $"{system.name}: Collision sul mondo (World) costa più dei piani (Planes)";
                if (system.noise.enabled && system.noise.quality == ParticleSystemNoiseQuality.High) yield return $"{system.name}: il Noise in qualità alta";
                if (!system.TryGetComponent(out ParticleSystemRenderer renderer)) continue;
                foreach (var material in new[] { renderer.sharedMaterial, renderer.trailMaterial }.Where(m => m != null).Distinct())
                {
                    if (material.HasProperty("_SoftParticlesEnabled") && material.GetFloat("_SoftParticlesEnabled") > 0.5f)
                        yield return $"{material.name}: le Soft Particles vogliono la Depth Texture, spenta sul visore";
                    if (material.HasProperty("_DistortionEnabled") && material.GetFloat("_DistortionEnabled") > 0.5f)
                        yield return $"{material.name}: la Distortion vuole la Opaque Texture, spenta sul visore";
                }
            }
        }
    }
}
