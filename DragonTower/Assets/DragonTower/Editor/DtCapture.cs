// Oyun kamerasından 1080×1920 çekim. -nographics OLMADAN koşmalı.
//   unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtCapture.CaptureWorld -logFile Logs/capture.log
// Not: HUD (overlay canvas) ve edit mode'da yönlü ışık gölgesi çekime girmez; bu çekim yerleşim/oran/renk içindir.
using System.IO;
using DragonTower.Logic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DragonTower.EditorTools
{
    public static class DtCapture
    {
        [MenuItem("Dragon Tower/Kompozisyon çek")]
        public static void CaptureWorld()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            WorldBuilder.ApplyEnvironment();
            var world = WorldBuilder.Build(null);
            var session = new Session(GameRoot.Seed, true);
            var body = new DragonBodyView(world.Root, world.Head);
            body.SetBody(session.Body);
            body.Tick(0f);
            new TrayView(world.Root, session);
            Render(world.Camera, "Logs/capture-start.png");

            session.Body.Advance(50f);
            body.Tick(0f);
            Render(world.Camera, "Logs/capture-danger.png");
            Debug.Log("[DragonTower] çekimler: Logs/capture-start.png, Logs/capture-danger.png");
        }

        public static void Render(Camera cam, string path)
        {
            const int w = 1080, h = 1920;
            var rt = new RenderTexture(w, h, 24);
            cam.targetTexture = rt;
            cam.aspect = (float)w / h;
            cam.Render(); // ısınma: ilk karede shader'lar henüz derlenmemiş olabilir
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            RenderTexture.active = null;
            cam.targetTexture = null;
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(tex);
        }
    }
}
