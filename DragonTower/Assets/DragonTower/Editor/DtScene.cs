//   unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtScene.Create -logFile Logs/scene.log
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DragonTower.EditorTools
{
    public static class DtScene
    {
        public const string ScenePath = "Assets/DragonTower/Scenes/Main.unity";

        /// Runtime'da klonlanan malzemelerin shader varyantları stripping'e takılmasın diye sahnede birer kopya.
        static readonly string[] KeepMaterials =
        {
            DtSetup.BaseMatPath, DtSetup.EmissiveMatPath, DtArt.KnitMatPath, DtArt.KnitGlowMatPath, DtArt.BackgroundMatPath,
        };

        [MenuItem("Dragon Tower/Ana sahneyi üret")]
        public static void Create()
        {
            DtSetup.Configure();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            for (int i = 0; i < KeepMaterials.Length; i++)
            {
                var keep = GameObject.CreatePrimitive(PrimitiveType.Quad);
                keep.name = "Playworks_Shader_Keep" + i;
                Object.DestroyImmediate(keep.GetComponent<Collider>());
                keep.GetComponent<MeshRenderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(KeepMaterials[i]);
                keep.transform.position = new Vector3(i * 2f, -1000f, 0f);
            }

            WorldBuilder.ApplyEnvironment();
            // Işık sahnede: Playworks'te Light.type koddan ayarlanamıyor.
            var key = new GameObject(WorldBuilder.KeyLightName).AddComponent<Light>();
            key.type = LightType.Directional;
            WorldBuilder.ConfigureKey(key);
            new GameObject("GameRoot").AddComponent<GameRoot>();

            System.IO.Directory.CreateDirectory("Assets/DragonTower/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("[DragonTower] ana sahne: " + ScenePath);
        }
    }
}
