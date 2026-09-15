using UnityEngine;
using UnityEngine.Rendering;

namespace DragonTower
{
    public sealed class World
    {
        public Transform Root;
        public Camera Camera;
        public Light Key;
        public TowerView Tower;
        public ModelSlot Head;
        public Transform SlotBar;
        public Transform TrayBase;
        public Transform Background;
    }

    public static class WorldBuilder
    {
        public const string KeyLightName = "Key";
        public const float CameraFov = 32f;
        /// Task 14'te referans kareyle ayarlandı: kule genişliği kadrajın ~%60'ı olacak şekilde geri çekildi.
        public static readonly Vector3 CameraPosition = new Vector3(0f, 6.2f, -17.6f);
        public static readonly Vector3 CameraTarget = new Vector3(0f, 1.3f, 0f);

        public static World Build(Transform parent)
        {
            var w = new World();
            w.Root = Objects.Create("world").transform;
            if (parent != null) w.Root.SetParent(parent, false);

            var camGo = Objects.Create("Main Camera");
            camGo.transform.SetParent(w.Root, false);
            camGo.tag = "MainCamera";
            w.Camera = camGo.AddComponent<Camera>();
            w.Camera.fieldOfView = CameraFov;
            w.Camera.nearClipPlane = 0.3f;
            w.Camera.farClipPlane = 60f;
            w.Camera.clearFlags = CameraClearFlags.SolidColor;
            w.Camera.backgroundColor = Palette.Background;
            camGo.transform.position = CameraPosition;
            camGo.transform.LookAt(CameraTarget);

            w.Key = FindSceneKey();
            if (w.Key == null)
            {
                // Sahnesiz kurulum (testler, editör çekimi). Export'ta ışık Main.unity'deki Key'den gelir.
                var keyGo = Objects.Create(KeyLightName);
                keyGo.transform.SetParent(w.Root, false);
                w.Key = keyGo.AddComponent<Light>();
#if !UNITY_LUNA
                w.Key.type = LightType.Directional;
#endif
            }
            ConfigureKey(w.Key);

            w.Background = Placeholders.Background(w.Root);
            w.Tower = new TowerView(w.Root);
            w.Head = Placeholders.DragonHead(w.Root);
            w.SlotBar = Placeholders.SlotBar(w.Root);
            w.TrayBase = Placeholders.TrayBase(w.Root);
            return w;
        }

        static Light FindSceneKey()
        {
#pragma warning disable 0618
            var lights = Object.FindObjectsOfType<Light>();
#pragma warning restore 0618
            foreach (var l in lights) if (l.name == KeyLightName) return l;
            return null;
        }

        public static void ConfigureKey(Light key)
        {
            key.intensity = 1.2f;
            key.color = new Color(1f, 0.97f, 0.92f);
#if !UNITY_LUNA
            // Playworks gölge tipinin runtime'da değişmesini desteklemiyor; export'ta sahnedeki Key'in ayarı geçer.
            key.shadows = LightShadows.Soft;
#endif
            key.shadowStrength = 0.8f;
            key.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
        }

        /// Editör araçlarından çağrılır; sahneye kaydedilir.
        public static void ApplyEnvironment()
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.36f, 0.33f, 0.52f);
            RenderSettings.fog = false;
        }
    }
}
