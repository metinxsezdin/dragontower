using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace DragonTower.Tests
{
    public class TubeMeshTests
    {
        static List<TubeRing> ThreeRings()
        {
            return new List<TubeRing>
            {
                new TubeRing(0f, 0.27f, 0),
                new TubeRing(1f, 0.27f, 1),
                new TubeRing(2f, 0.27f, 1),
            };
        }

        [Test]
        public void VertexAndTriangleCountsFollowRingsAndSubmeshes()
        {
            var tube = new TubeMesh(2);
            tube.Build(ThreeRings());
            int ring = TubeMesh.Sides + 1;
            Assert.AreEqual(3 * ring, tube.VertexCount());
            Assert.AreEqual(3 * ring, tube.Mesh.vertexCount);
            Assert.AreEqual(2, tube.Mesh.subMeshCount);
            Assert.AreEqual(TubeMesh.Sides * 6, tube.TriangleIndexCount(0));
            Assert.AreEqual(TubeMesh.Sides * 6, tube.TriangleIndexCount(1));
            Assert.AreEqual(TubeMesh.Sides * 6, tube.Mesh.GetTriangles(1).Length);
        }

        [Test]
        public void TrianglesFaceOutward()
        {
            var tube = new TubeMesh(2);
            tube.Build(ThreeRings());
            var v = tube.Mesh.vertices;
            var n = tube.Mesh.normals;
            for (int sub = 0; sub < 2; sub++)
            {
                var t = tube.Mesh.GetTriangles(sub);
                for (int i = 0; i < t.Length; i += 3)
                {
                    var face = Vector3.Cross(v[t[i + 1]] - v[t[i]], v[t[i + 2]] - v[t[i]]);
                    Assert.Greater(Vector3.Dot(face, n[t[i]]), 0f, "üçgen " + (i / 3) + " içe bakıyor");
                }
            }
        }

        [Test]
        public void RingVerticesSitOnTubeRadius()
        {
            var tube = new TubeMesh(1);
            tube.Build(new List<TubeRing> { new TubeRing(5f, 0.3f, 0), new TubeRing(6f, 0.15f, 0) });
            var v = tube.Mesh.vertices;
            int ring = TubeMesh.Sides + 1;
            for (int k = 0; k < ring; k++)
            {
                Assert.AreEqual(0.3f, (v[k] - HelixGeometry.Point(5f)).magnitude, 1e-3f);
                Assert.AreEqual(0.15f, (v[ring + k] - HelixGeometry.Point(6f)).magnitude, 1e-3f);
            }
        }

        [Test]
        public void RebuildReplacesPreviousGeometry()
        {
            var tube = new TubeMesh(2);
            tube.Build(ThreeRings());
            tube.Build(new List<TubeRing> { new TubeRing(0f, 0.27f, 0), new TubeRing(1f, 0.27f, 0) });
            Assert.AreEqual(2 * (TubeMesh.Sides + 1), tube.Mesh.vertexCount);
            Assert.AreEqual(0, tube.TriangleIndexCount(1));
        }
    }
}
