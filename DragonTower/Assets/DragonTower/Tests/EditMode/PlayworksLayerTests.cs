using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace DragonTower.Tests
{
    public class PlayworksLayerTests
    {
        // Playworks'te `new GameObject` düğümünün layerMask'i 0 kalıyor → gölge haritasına yazılmıyor.
        [Test]
        public void RuntimeCodeCreatesGameObjectsThroughObjects()
        {
            var root = Path.Combine(Application.dataPath, "DragonTower/Runtime");
            var offenders = new List<string>();
            foreach (var file in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
            {
                if (Path.GetFileName(file) == "Objects.cs") continue;
                var lines = File.ReadAllLines(file);
                for (int i = 0; i < lines.Length; i++)
                    if (lines[i].Contains("new GameObject(") || lines[i].Contains("GameObject.CreatePrimitive("))
                        offenders.Add(Path.GetFileName(file) + ":" + (i + 1));
            }
            Assert.IsEmpty(offenders);
        }
    }
}
