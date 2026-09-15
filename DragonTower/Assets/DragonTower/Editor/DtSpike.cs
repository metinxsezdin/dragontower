//   unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtSpike.Create -logFile Logs/spike.log
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace DragonTower.EditorTools
{
    public static class DtSpike
    {
        public const string ScenePath = "Assets/DragonTower/Scenes/Spike.unity";

        [MenuItem("Dragon Tower/Spike sahnesini üret")]
        public static void Create()
        {
            DtSetup.Configure();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Playworks shader stripping'i Base malzemesini atmasın.
            var keep = GameObject.CreatePrimitive(PrimitiveType.Quad);
            keep.name = "Playworks_Shader_Keep";
            keep.GetComponent<MeshRenderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(DtSetup.BaseMatPath);
            keep.transform.position = new Vector3(0f, -1000f, 0f);

            var cam = new GameObject("Main Camera").AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.fieldOfView = 35f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Palette.Background;
            cam.transform.position = new Vector3(0f, 4.6f, -14f);
            cam.transform.LookAt(new Vector3(0f, 4.2f, 0f));

            var key = new GameObject("Key").AddComponent<Light>();
            key.type = LightType.Directional;
            key.shadows = LightShadows.Soft;
            key.intensity = 1.2f;
            key.transform.rotation = Quaternion.Euler(48f, -35f, 0f);

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.35f, 0.33f, 0.5f);
            RenderSettings.fog = false;

            new GameObject("SpikeTube").AddComponent<SpikeTube>();
            System.IO.Directory.CreateDirectory("Assets/DragonTower/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("[DragonTower] spike sahnesi: " + ScenePath);
        }
    }
}
