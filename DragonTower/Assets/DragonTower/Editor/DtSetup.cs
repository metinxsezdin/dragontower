// Dragon Tower — proje ayarları. Batchmode:
//   unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtSetup.Configure -logFile Logs/setup.log
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace DragonTower.EditorTools
{
    public static class DtSetup
    {
        public const string BaseMatPath = "Assets/DragonTower/Resources/Materials/Base.mat";
        public const string EmissiveMatPath = "Assets/DragonTower/Resources/Materials/BaseEmissive.mat";

        [MenuItem("Dragon Tower/Projeyi ayarla")]
        public static void Configure()
        {
            PlayerSettings.companyName = "Playable Demos";
            PlayerSettings.productName = "Dragon Tower";
            PlayerSettings.colorSpace = ColorSpace.Linear;

            var webgl = NamedBuildTarget.WebGL;
            PlayerSettings.SetScriptingBackend(webgl, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetManagedStrippingLevel(webgl, ManagedStrippingLevel.High);
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.dataCaching = false;
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.None;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.stripUnusedMeshComponents = true;
            Physics.simulationMode = SimulationMode.Script;
            SetLegacyInput();
            SetShaderStripping();
            SetShadowQuality();

            EnsureBaseMaterials();
            UrpSetup.EnsureUrpSettings();
            AssetDatabase.SaveAssets();
            Debug.Log("[DragonTower] proje ayarlari yazildi.");
        }

        /// Playworks UnityEngine.Input'u destekler; yeni Input System'e güvenmiyoruz.
        static void SetLegacyInput()
        {
            var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            if (assets == null || assets.Length == 0) return;
            var so = new SerializedObject(assets[0]);
            var prop = so.FindProperty("activeInputHandler");
            if (prop == null || prop.intValue == 0) return;
            prop.intValue = 0;
            so.ApplyModifiedProperties();
        }

        /// Playworks LP1001: otomatik stripping sis/lightmap varyantlarını atabilir; Custom + hepsi dahil.
        static void SetShaderStripping()
        {
            var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset");
            if (assets == null || assets.Length == 0) return;
            var so = new SerializedObject(assets[0]);
            string[] custom = { "m_LightmapStripping", "m_FogStripping" };
            string[] keep =
            {
                "m_LightmapKeepPlain", "m_LightmapKeepDirCombined", "m_LightmapKeepDynamicPlain",
                "m_LightmapKeepDynamicDirCombined", "m_LightmapKeepShadowMask", "m_LightmapKeepSubtractive",
                "m_FogKeepLinear", "m_FogKeepExp", "m_FogKeepExp2",
            };
            foreach (var name in custom) { var p = so.FindProperty(name); if (p != null) p.intValue = 1; }
            foreach (var name in keep) { var p = so.FindProperty(name); if (p != null) p.boolValue = true; }
            so.ApplyModifiedProperties();
        }

        /// Playworks Realtime Shadows dokümanı: Shadowmask Mode = Shadowmask, Stable Fit; bütün seviyeler.
        static void SetShadowQuality()
        {
            int current = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.shadows = ShadowQuality.All;
                QualitySettings.shadowResolution = ShadowResolution.Low;
                QualitySettings.shadowCascades = 0;
                QualitySettings.shadowProjection = ShadowProjection.StableFit;
                QualitySettings.shadowNearPlaneOffset = 0f;
                QualitySettings.shadowDistance = 30f;
                QualitySettings.shadowmaskMode = ShadowmaskMode.Shadowmask;
                QualitySettings.antiAliasing = 2;
            }
            QualitySettings.SetQualityLevel(current, false);
        }

        /// Oyun malzemeleri bu asset'lerden klonlanır. Emisyonlu varyant ayrı asset olmalı:
        /// yoksa _EMISSION varyantı build'den atılır. (Shader.Find burada editörde; oyun kodunda yasak.)
        static void EnsureBaseMaterials()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(BaseMatPath));
            var lit = Shader.Find("Universal Render Pipeline/Lit");
            var mat = AssetDatabase.LoadAssetAtPath<Material>(BaseMatPath);
            if (mat == null)
            {
                mat = new Material(lit) { name = "Base" };
                mat.SetFloat("_Smoothness", 0.55f);
                AssetDatabase.CreateAsset(mat, BaseMatPath);
            }
            else mat.shader = lit;

            var emissive = AssetDatabase.LoadAssetAtPath<Material>(EmissiveMatPath);
            if (emissive == null)
            {
                emissive = new Material(lit) { name = "BaseEmissive" };
                emissive.EnableKeyword("_EMISSION");
                emissive.SetColor("_EmissionColor", Color.white);
                emissive.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                AssetDatabase.CreateAsset(emissive, EmissiveMatPath);
            }
            else emissive.shader = lit;
        }
    }
}
