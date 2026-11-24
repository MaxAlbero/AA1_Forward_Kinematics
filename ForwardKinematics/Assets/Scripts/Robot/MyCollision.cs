using UnityEngine;

public static class MyCollision
{
    static float Get(Vector3 v, int i) { return i == 0 ? v.x : (i == 1 ? v.y : v.z); }

    // Segmento p0-p1 contra caja alineada a los ejes (metodo de las "slabs").
    public static bool SegmentAABB(Vector3 p0, Vector3 p1, Vector3 min, Vector3 max)
    {
        float tmin = 0f, tmax = 1f;

        for (int i = 0; i < 3; i++)
        {
            float o = Get(p0, i);
            float d = Get(p1, i) - o;
            float lo = Get(min, i);
            float hi = Get(max, i);

            if (System.Math.Abs(d) < 1e-8f)
            {
                if (o < lo || o > hi) return false;   // paralelo y fuera
            }
            else
            {
                float t1 = (lo - o) / d;
                float t2 = (hi - o) / d;
                if (t1 > t2) { float tmp = t1; t1 = t2; t2 = tmp; }
                tmin = System.Math.Max(tmin, t1);
                tmax = System.Math.Min(tmax, t2);
                if (tmin > tmax) return false;
            }
        }
        return true;
    }
}
