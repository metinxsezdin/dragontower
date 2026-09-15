using NUnit.Framework;
using UnityEngine;

namespace DragonTower.Tests
{
    public class ThreadFxTests
    {
        Transform root;
        ThreadFx fx;

        [SetUp]
        public void SetUp()
        {
            root = Objects.Create("test_root").transform;
            fx = new ThreadFx(root, null);
        }

        [TearDown] public void TearDown() { Object.DestroyImmediate(root.gameObject); }

        [Test]
        public void SpawnStartsAtSourceAndExpires()
        {
            var from = new Vector3(1f, 3f, -1f);
            fx.Spawn(from, new Vector3(0f, 0.5f, -3.4f), 2);
            Assert.AreEqual(1, fx.ActiveCount());
            var verts = fx.MeshAt(0).vertices;
            Assert.AreEqual(ThreadFx.Points * 2, verts.Length);
            Assert.Less(((verts[0] + verts[1]) * 0.5f - from).magnitude, 1e-3f);

            fx.Tick(ThreadFx.Duration * 0.5f);
            Assert.AreEqual(1, fx.ActiveCount());
            fx.Tick(ThreadFx.Duration);
            Assert.AreEqual(0, fx.ActiveCount());
        }

        [Test]
        public void StrandReachesTargetMidway()
        {
            var to = new Vector3(0f, 0.5f, -3.4f);
            fx.Spawn(new Vector3(1f, 3f, -1f), to, 0);
            fx.Tick(ThreadFx.Duration * 0.7f); // uç 1.12 → 1'e kırpılır
            var verts = fx.MeshAt(0).vertices;
            int last = ThreadFx.Points * 2 - 2;
            Assert.Less(((verts[last] + verts[last + 1]) * 0.5f - to).magnitude, 1e-3f);
        }

        [Test]
        public void PoolIsReusedWhenExhausted()
        {
            for (int i = 0; i < ThreadFx.PoolSize + 5; i++) fx.Spawn(Vector3.zero, Vector3.one, i % 5);
            Assert.AreEqual(ThreadFx.PoolSize, fx.ActiveCount());
        }

        [Test]
        public void NormalsAreUnitLength()
        {
            fx.Spawn(new Vector3(1f, 3f, -1f), new Vector3(0f, 0.5f, -3.4f), 1);
            fx.Tick(ThreadFx.Duration * 0.5f);
            var normals = fx.MeshAt(0).normals;
            Assert.AreEqual(ThreadFx.Points * 2, normals.Length);
            for (int i = 0; i < normals.Length; i++)
                Assert.Less(Mathf.Abs(normals[i].magnitude - 1f), 1e-3f);
        }
    }
}
