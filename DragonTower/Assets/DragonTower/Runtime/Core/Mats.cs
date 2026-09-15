using System.Collections.Generic;
using UnityEngine;

namespace DragonTower
{
    /// Malzemeler Resources'taki URP/Lit asset'lerinden klonlanır (Shader.Find build'de
    /// shader'ı bulamayabilir). Aynı renge aynı malzeme: batching bozulmaz.
    /// Playworks MaterialPropertyBlock referansını paylaşıyor: renk her zaman malzeme klonuyla verilir.
    public static class Mats
    {
        static Material baseMat, emissiveMat;
        static readonly Dictionary<long, Material> Cache = new Dictionary<long, Material>();

        public static Material Base
        {
            get
            {
                if (baseMat == null) baseMat = Resources.Load<Material>("Materials/Base");
                return baseMat;
            }
        }

        public static Material Solid(Color c, float gloss = 0.55f)
        {
            Color32 k = c;
            long key = ((long)k.r << 32) | ((long)k.g << 24) | ((long)k.b << 16) | ((long)k.a << 8) | (long)(gloss * 100f);
            Material m;
            if (Cache.TryGetValue(key, out m) && m != null) return m;
            m = new Material(Base);
            m.color = c;
            m.SetColor("_BaseColor", c);
            m.SetFloat("_Smoothness", gloss);
            Cache[key] = m;
            return m;
        }

        /// BaseEmissive.mat'ten klonlanır (_EMISSION varyantı build'de kalsın).
        public static Material Emissive(Color c, Color emission)
        {
            if (emissiveMat == null) emissiveMat = Resources.Load<Material>("Materials/BaseEmissive");
            var m = new Material(emissiveMat);
            m.color = c;
            m.SetColor("_BaseColor", c);
            m.SetColor("_EmissionColor", emission);
            return m;
        }

        static Material knitMat, knitGlowMat, backgroundMat;
        static readonly Material[] KnitCache = new Material[Palette.Yarn.Length * 2];

        /// Gövde dilimi malzemesi. Submesh indeksi = color * 2 + (glow ? 1 : 0).
        /// KnitGlow.mat ayrı asset: _EMISSION varyantı build'de kalsın.
        public static Material Knit(int color, bool glow)
        {
            int index = color * 2 + (glow ? 1 : 0);
            if (KnitCache[index] != null) return KnitCache[index];
            if (knitMat == null) knitMat = Resources.Load<Material>("Materials/Knit");
            if (knitGlowMat == null) knitGlowMat = Resources.Load<Material>("Materials/KnitGlow");
            var m = new Material(glow ? knitGlowMat : knitMat);
            var c = Palette.Yarn[color];
            m.SetColor("_BaseColor", c);
            if (glow) m.SetColor("_EmissionColor", c * 0.35f);
            KnitCache[index] = m;
            return m;
        }

        public static Material[] KnitSet()
        {
            var set = new Material[KnitCache.Length];
            for (int i = 0; i < set.Length; i++) set[i] = Knit(i / 2, i % 2 == 1);
            return set;
        }

        public static Material Background
        {
            get
            {
                if (backgroundMat == null) backgroundMat = Resources.Load<Material>("Materials/Background");
                return backgroundMat;
            }
        }
    }
}
