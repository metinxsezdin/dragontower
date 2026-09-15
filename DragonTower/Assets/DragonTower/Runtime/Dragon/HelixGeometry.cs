using DragonTower.Logic;
using UnityEngine;

namespace DragonTower
{
    /// Mantıktaki helis konumunu (s, birim) dünya uzayına çevirir. Kule ekseni dünya Y;
    /// s = 0 kameraya bakan yüzde (−Z); s arttıkça üstten bakınca saat yönünün tersine döner.
    public static class HelixGeometry
    {
        public const float Radius = 1.25f;
        public const float TurnHeight = 0.72f;
        public const float TubeRadius = 0.27f;
        public const float BaseY = 1.2f;

        static float Theta(float s) { return s / Helix.UnitsPerTurn * Mathf.PI * 2f; }

        public static Vector3 Point(float s)
        {
            float th = Theta(s);
            return new Vector3(Radius * Mathf.Sin(th), BaseY + s / Helix.UnitsPerTurn * TurnHeight, -Radius * Mathf.Cos(th));
        }

        public static Vector3 Outward(float s)
        {
            float th = Theta(s);
            return new Vector3(Mathf.Sin(th), 0f, -Mathf.Cos(th));
        }

        public static Vector3 Tangent(float s)
        {
            float th = Theta(s);
            float k = Mathf.PI * 2f / Helix.UnitsPerTurn;
            return new Vector3(Radius * k * Mathf.Cos(th), TurnHeight / Helix.UnitsPerTurn, Radius * k * Mathf.Sin(th)).normalized;
        }

        public static float TopY() { return Point(Helix.TopS).y; }
    }
}
