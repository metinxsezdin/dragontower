// Örgü dokuları, gövde malzemeleri ve arka plan deseni. Batchmode:
//   unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtArt.Generate -logFile Logs/art.log
using System.IO;
using UnityEditor;
using UnityEngine;

namespace DragonTower.EditorTools
{
    public static class DtArt
    {
        const string TexDir = "Assets/DragonTower/Resources/Textures";
        const string MatDir = "Assets/DragonTower/Resources/Materials";
        public const string AlbedoPath = TexDir + "/knit_albedo.png";
        public const string NormalPath = TexDir + "/knit_normal.png";
        public const string BgPath = TexDir + "/bg_pattern.png";
        public const string KnitMatPath = MatDir + "/Knit.mat";
        public const string KnitGlowMatPath = MatDir + "/KnitGlow.mat";
        public const string BackgroundMatPath = MatDir + "/Background.mat";

        [MenuItem("Dragon Tower/Sanat varlıklarını üret")]
        public static void Generate()
        {
            Directory.CreateDirectory(TexDir);
            Directory.CreateDirectory(MatDir);
            WritePng(AlbedoPath, KnitAlbedo());
            WritePng(NormalPath, KnitNormal());
            WritePng(BgPath, BackgroundPattern());
            AssetDatabase.Refresh();
            ConfigureTexture(AlbedoPath, false, TextureWrapMode.Repeat);
            ConfigureTexture(NormalPath, true, TextureWrapMode.Repeat);
            ConfigureTexture(BgPath, false, TextureWrapMode.Clamp);

            var lit = Shader.Find("Universal Render Pipeline/Lit");
            var albedo = AssetDatabase.LoadAssetAtPath<Texture2D>(AlbedoPath);
            var normal = AssetDatabase.LoadAssetAtPath<Texture2D>(NormalPath);
            SetupKnit(EnsureMaterial(KnitMatPath, lit, "Knit"), albedo, normal, false);
            SetupKnit(EnsureMaterial(KnitGlowMatPath, lit, "KnitGlow"), albedo, normal, true);

            var bg = EnsureMaterial(BackgroundMatPath, Shader.Find("Universal Render Pipeline/Unlit"), "Background");
            bg.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(BgPath));
            bg.SetColor("_BaseColor", Color.white);
            EditorUtility.SetDirty(bg);

            AssetDatabase.SaveAssets();
            Debug.Log("[DragonTower] sanat varlıkları üretildi: knit_albedo, knit_normal, bg_pattern, Knit, KnitGlow, Background");
        }

        static void SetupKnit(Material m, Texture2D albedo, Texture2D normal, bool glow)
        {
            m.SetTexture("_BaseMap", albedo);
            m.SetTexture("_BumpMap", normal);
            m.EnableKeyword("_NORMALMAP");
            m.SetFloat("_BumpScale", 1.2f);
            m.SetFloat("_Smoothness", 0.15f);
            m.SetColor("_BaseColor", Color.white);
            if (glow)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", new Color(0.35f, 0.35f, 0.35f));
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            }
            EditorUtility.SetDirty(m);
        }

        static Material EnsureMaterial(string path, Shader shader, string name)
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(shader) { name = name };
                AssetDatabase.CreateAsset(m, path);
            }
            else m.shader = shader;
            return m;
        }

        static Texture2D KnitAlbedo()
        {
            int n = KnitPattern.Size;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var pixels = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    // İlmek arası oluklar koyu: renk malzemede, doku yalnızca açıklık verir.
                    byte g = (byte)((0.45f + 0.55f * KnitPattern.Height(x + 0.5f, y + 0.5f)) * 255f);
                    pixels[y * n + x] = new Color32(g, g, g, 255);
                }
            tex.SetPixels32(pixels);
            tex.Apply();
            return tex;
        }

        static Texture2D KnitNormal()
        {
            int n = KnitPattern.Size;
            const float strength = 8f;
            var heights = new float[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++) heights[y * n + x] = KnitPattern.Height(x + 0.5f, y + 0.5f);

            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false, true);
            var pixels = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (heights[y * n + (x + 1) % n] - heights[y * n + (x - 1 + n) % n]) * 0.5f * strength;
                    float dy = (heights[((y + 1) % n) * n + x] - heights[((y - 1 + n) % n) * n + x]) * 0.5f * strength;
                    var v = new Vector3(-dx, -dy, 1f).normalized;
                    pixels[y * n + x] = new Color32(
                        (byte)((v.x * 0.5f + 0.5f) * 255f), (byte)((v.y * 0.5f + 0.5f) * 255f), (byte)((v.z * 0.5f + 0.5f) * 255f), 255);
                }
            tex.SetPixels32(pixels);
            tex.Apply();
            return tex;
        }

        /// 2 × 4 hücrede dönüşümlü dolgu D ve T harfleri (bizim harflerimiz; referanstaki desen alınmaz).
        static Texture2D BackgroundPattern()
        {
            const int w = 512, h = 1024, cell = 256;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var pixels = new Color32[w * h];
            Color32 bg = Palette.Background, glyph = Palette.BackgroundGlyph;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float lx = x % cell + 0.5f, ly = y % cell + 0.5f;
                    float d = ((x / cell) + (y / cell)) % 2 == 0 ? GlyphD(lx, ly) : GlyphT(lx, ly);
                    pixels[y * w + x] = Color32.Lerp(bg, glyph, Mathf.Clamp01(0.5f - d));
                }
            tex.SetPixels32(pixels);
            tex.Apply();
            return tex;
        }

        static float GlyphD(float x, float y)
        {
            float bar = Capsule(x, y, 72f, 52f, 72f, 204f, 24f);
            float top = Capsule(x, y, 72f, 204f, 120f, 204f, 24f);
            float bottom = Capsule(x, y, 72f, 52f, 120f, 52f, 24f);
            float ring = Mathf.Abs(Mathf.Sqrt((x - 120f) * (x - 120f) + (y - 128f) * (y - 128f)) - 76f) - 24f;
            if (x < 120f) ring = 1e3f;
            return Mathf.Min(Mathf.Min(bar, ring), Mathf.Min(top, bottom));
        }

        static float GlyphT(float x, float y)
        {
            return Mathf.Min(Capsule(x, y, 48f, 200f, 208f, 200f, 24f), Capsule(x, y, 128f, 200f, 128f, 52f, 24f));
        }

        static float Capsule(float px, float py, float ax, float ay, float bx, float by, float r)
        {
            float pax = px - ax, pay = py - ay, bax = bx - ax, bay = by - ay;
            float t = Mathf.Clamp01((pax * bax + pay * bay) / (bax * bax + bay * bay));
            float dx = pax - bax * t, dy = pay - bay * t;
            return Mathf.Sqrt(dx * dx + dy * dy) - r;
        }

        static void WritePng(string path, Texture2D tex)
        {
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }

        static void ConfigureTexture(string path, bool normalMap, TextureWrapMode wrap)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = normalMap ? TextureImporterType.NormalMap : TextureImporterType.Default;
            importer.sRGBTexture = !normalMap;
            importer.wrapMode = wrap;
            importer.mipmapEnabled = true;
            importer.maxTextureSize = 1024;
            importer.isReadable = false;
            importer.SaveAndReimport();
        }
    }
}
