using UnityEngine;

public static class Interpolation
{
    public static MyQuaternion SLERP(MyQuaternion q_0, MyQuaternion q_1, float t)
    {
        float dot = MyQuaternion.ScalarProduct(q_0, q_1);

        // camino corto
        if (dot < 0f)
        {
            q_1 = MyQuaternion.ProductByScalar(q_1, -1f);
            dot = -dot;
        }

        //  LERP + normalizar
        if (dot > 0.9995f)
        {
            return MyQuaternion.Sum(
                MyQuaternion.ProductByScalar(q_0, 1f - t),
                MyQuaternion.ProductByScalar(q_1, t)).Normalize();
        }

        float omega = Mathf.Acos(Mathf.Clamp(dot, -1f, 1f));
        float sOmega = Mathf.Sin(omega);

        float s_tau = Mathf.Sin((1f - t) * omega);
        float s_t = Mathf.Sin(t * omega);

        return MyQuaternion.Sum(
            MyQuaternion.ProductByScalar(q_0, s_tau / sOmega),
            MyQuaternion.ProductByScalar(q_1, s_t / sOmega));
    }

    public static MyQuaternion SLERP(MyQuaternion q_0, float angle, Vector3 axis, float time)
    {
        MyQuaternion finalQuaternion = new MyQuaternion(axis, angle);
        return SLERP(q_0, finalQuaternion, time);
    }

    public static float SmoothStep(float t)
    {
        t = Mathf.Clamp01(t);
        return t * t * (3f - 2f * t);
    }
}
