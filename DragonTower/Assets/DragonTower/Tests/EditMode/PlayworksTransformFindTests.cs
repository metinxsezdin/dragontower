using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace DragonTower.Tests
{
    public class PlayworksTransformFindTests
    {
        // Playworks'te Transform.Find düz Transform döndürüyor; (RectTransform) cast'i patlıyor.
        [Test]
        public void RuntimeCodeDoesNotUseTransformFind()
        {
            var root = Path.Combine(Application.dataPath, "DragonTower/Runtime");
            var offenders = new List<string>();
            foreach (var file in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
            {
                var lines = File.ReadAllLines(file);
                for (int i = 0; i < lines.Length; i++)
                    if (lines[i].Contains("transform.Find(")) offenders.Add(Path.GetFileName(file) + ":" + (i + 1));
            }
            Assert.IsEmpty(offenders);
        }
    }
}
