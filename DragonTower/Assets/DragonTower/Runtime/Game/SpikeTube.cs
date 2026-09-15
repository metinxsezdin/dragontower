using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DragonTower
{
    /// Playworks spike'ı: 300 birimlik 5 submesh'li tüpü her kare yeniden kurar; FPS ve kurma süresini yazar.
    /// Bantlar yukarı kayar (oyundaki tırmanma gibi), yani her kare bütün vertex'ler değişir.
    public sealed class SpikeTube : MonoBehaviour
    {
        const int Units = 300;
        const int Band = 12;

        TubeMesh tube;
        readonly List<TubeRing> rings = new List<TubeRing>(Units * 2 + 1);
        Text label;
        float fps = 60f, buildMs, phase, labelTimer;

        void Start()
        {
            var go = Objects.Create("tube", typeof(MeshFilter), typeof(MeshRenderer));
            tube = new TubeMesh(Palette.Yarn.Length);
            go.GetComponent<MeshFilter>().sharedMesh = tube.Mesh;
            var mats = new Material[Palette.Yarn.Length];
            for (int i = 0; i < mats.Length; i++) mats[i] = Mats.Solid(Palette.Yarn[i], 0.3f);
            go.GetComponent<MeshRenderer>().sharedMaterials = mats;
            label = BuildLabel();
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            fps = Mathf.Lerp(fps, 1f / Mathf.Max(dt, 1e-4f), 0.05f);
            phase += dt * 4f;

            float t0 = Time.realtimeSinceStartup;
            rings.Clear();
            float head = Units - 2 + (phase % 1f);
            int shift = (int)phase;
            for (int j = Units - 1; j >= 0; j--)
            {
                float p = head - j;
                int sub = ((j + shift) / Band) % Palette.Yarn.Length;
                rings.Add(new TubeRing(p - 0.5f, HelixGeometry.TubeRadius, sub));
                rings.Add(new TubeRing(p, HelixGeometry.TubeRadius, sub));
            }
            rings.Add(new TubeRing(head + 0.5f, HelixGeometry.TubeRadius, 0));
            tube.Build(rings);
            buildMs = Mathf.Lerp(buildMs, (Time.realtimeSinceStartup - t0) * 1000f, 0.1f);

            labelTimer -= dt;
            if (labelTimer > 0f) return;
            labelTimer = 0.25f;
            label.text = "FPS " + fps.ToString("0") + "   vert " + tube.VertexCount() + "   build " + buildMs.ToString("0.00") + " ms";
        }

        Text BuildLabel()
        {
            var canvasGo = Objects.Create("canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.referencePixelsPerUnit = 100f;
            canvas.referencePixelsPerUnit = 100f;

            var go = Objects.Create("label", typeof(RectTransform));
            go.transform.SetParent(canvasGo.transform, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -60f);
            rect.sizeDelta = new Vector2(0f, 120f);
            var text = go.AddComponent<Text>();
            text.font = Resources.Load<Font>("Fonts/Fredoka-Bold");
            text.fontSize = 56;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }
    }
}
