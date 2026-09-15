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
    }
}
