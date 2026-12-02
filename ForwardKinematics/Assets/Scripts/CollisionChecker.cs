using System.Collections.Generic;
using UnityEngine;

public static class CollisionChecker
{
    public static bool SphereBox(Vector3 c, float r, Vector3 boxCenter, Vector3 half)
    {
        float dx = Mathf.Max(Mathf.Abs(c.x - boxCenter.x) - half.x, 0f);
        float dy = Mathf.Max(Mathf.Abs(c.y - boxCenter.y) - half.y, 0f);
        float dz = Mathf.Max(Mathf.Abs(c.z - boxCenter.z) - half.z, 0f);
        return dx * dx + dy * dy + dz * dz < r * r;
    }

    // Devuelve el obstaculo con el que choca la esfera (o null). El suelo no tiene Transform.
    public static Transform WhoHits(Vector3 c, float r, List<Transform> obstacles)
    {
        for (int i = 0; i < obstacles.Count; i++)
        {
            Transform o = obstacles[i];
            if (o == null) continue;

            // Centro de la esfera en el marco del obstaculo, en unidades de mundo
            // (asi se respeta la rotacion del obstaculo).
            Vector3 s = o.lossyScale;
            Vector3 local = Vector3.Scale(o.InverseTransformPoint(c), s);
            Vector3 half = new Vector3(Mathf.Abs(s.x), Mathf.Abs(s.y), Mathf.Abs(s.z)) * 0.5f;

            if (SphereBox(local, r, Vector3.zero, half)) return o;
        }
        return null;
    }

    public static bool SphereHits(Vector3 c, float r, List<Transform> obstacles, float floorY)
    {
        if (c.y - r < floorY) return true;
        return WhoHits(c, r, obstacles) != null;
    }

    public static bool ChainCollides(
        Vector3[] positions,
        float radius,
        int samplesPerLink,
        int skipLinks,
        List<Transform> obstacles,
        float floorY)
    {
        for (int i = skipLinks; i < positions.Length - 1; i++)
        {
            Vector3 a = positions[i];
            Vector3 b = positions[i + 1];

            for (int s = 0; s <= samplesPerLink; s++)
            {
                float t = s / (float)samplesPerLink;
                Vector3 p = a + (b - a) * t;
                if (SphereHits(p, radius, obstacles, floorY)) return true;
            }
        }
        return false;
    }

    public static float SupportHeight(Vector3 p, List<Transform> obstacles, float floorY, float maxTop)
    {
        float best = floorY;

        for (int i = 0; i < obstacles.Count; i++)
        {
            Transform o = obstacles[i];
            if (o == null) continue;

            Vector3 c = o.position;
            Vector3 half = o.lossyScale * 0.5f;

            if (Mathf.Abs(p.x - c.x) <= half.x && Mathf.Abs(p.z - c.z) <= half.z)
            {
                float top = c.y + half.y;
                if (top <= maxTop && top > best) best = top;
            }
        }
        return best;
    }
}
