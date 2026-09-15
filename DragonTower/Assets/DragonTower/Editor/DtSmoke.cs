// Ana sahneyi açar, GameRoot'u edit mode'da boot eder, ipucunu izleyen botla 20 sn oynatır ve ölçer.
//   unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtSmoke.Run -logFile Logs/smoke.log
using System.Collections.Generic;
using DragonTower.Logic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DragonTower.EditorTools
{
    public static class DtSmoke
    {
        [MenuItem("Dragon Tower/Duman testi")]
        public static void Run()
        {
            EditorSceneManager.OpenScene(DtScene.ScenePath);
            var root = Object.FindFirstObjectByType<GameRoot>();
            var errors = new List<string>();
            if (root == null) { Fail("GameRoot sahnede yok"); return; }

            root.Boot();
            if (root.Flow.State != AdState.Tutorial) errors.Add("başlangıç durumu " + root.Flow.State);
            if (!root.Tap(TutorialSetup.HintColumn)) errors.Add("tutorial dokunuşu reddedildi");

            const float dt = 1f / 30f;
            float t = 0f, next = 0f, minH = float.MaxValue, maxH = 0f;
            int taps = 1, maxVerts = 0;
            while (t < 20f && root.Flow.State == AdState.Playing)
            {
                root.Step(dt);
                t += dt;
                minH = Mathf.Min(minH, root.Session.Body.H);
                maxH = Mathf.Max(maxH, root.Session.Body.H);
                maxVerts = Mathf.Max(maxVerts, root.BodyView.Tube().VertexCount());
                if (t < next) continue;
                int col = root.Session.HintColumn();
                if (col >= 0 && root.Tap(col)) taps++;
                next = t + 0.6f;
            }

            var cam = root.World.Camera;
            cam.aspect = 1080f / 1920f;
            Vector3 cap = root.TrayView.QueueView(1, 0).CapWorld();
            Vector3 right = cam.transform.right * 0.22f;
            float capPx = Mathf.Abs(cam.WorldToViewportPoint(cap + right).x - cam.WorldToViewportPoint(cap - right).x) * 1080f;

            int renderers = 0, tris = 0;
            var materials = new HashSet<Material>();
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            {
                if (!r.enabled || !r.gameObject.activeInHierarchy) continue;
                renderers++;
                var mf = r.GetComponent<MeshFilter>();
                if (mf != null && mf.sharedMesh != null) tris += mf.sharedMesh.triangles.Length / 3;
                foreach (var m in r.sharedMaterials) materials.Add(m);
            }

            Debug.Log("[DragonTower] smoke: durum=" + root.Flow.State + " süre=" + t.ToString("0.0") + " dokunuş=" + taps
                + " H=" + minH.ToString("0.0") + ".." + maxH.ToString("0.0") + " tüp vertex=" + maxVerts
                + " renderer=" + renderers + " üçgen=" + tris + " malzeme=" + materials.Count + " kapak px=" + capPx.ToString("0"));

            if (t < 20f) errors.Add("20 sn dolmadan tur bitti (" + root.Flow.State + "): denge ayarı gerekebilir");
            if (taps < 8) errors.Add("dokunuş sayısı düşük: " + taps);
            if (maxVerts > 8000) errors.Add("tüp vertex bütçesi aşıldı: " + maxVerts);
            if (tris > 60000) errors.Add("üçgen bütçesi aşıldı: " + tris);
            if (materials.Count > 40) errors.Add("malzeme sayısı yüksek: " + materials.Count);
            if (capPx < 60f) errors.Add("makara sayı diski küçük: " + capPx.ToString("0") + " px (1080 genişlikte)");

            if (errors.Count > 0) { Fail(string.Join("; ", errors.ToArray())); return; }
            Debug.Log("[DragonTower] smoke OK");
        }

        static void Fail(string message)
        {
            Debug.LogError("[DragonTower] smoke FAIL: " + message);
            if (Application.isBatchMode) EditorApplication.Exit(1);
        }
    }
}
