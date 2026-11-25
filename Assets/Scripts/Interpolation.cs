using UnityEngine;
using System;
public static class Interpolation 
{
    public static MyQuaternion SLERP (MyQuaternion q, MyQuaternion q1, float t)
    {
        float dot = MyQuaternion.ScalarProduct(q,q1);
        dot = Mathf.Clamp(dot, -1f, 1f);
        float omega = Mathf.Acos(dot)*2;
        MyQuaternion result = new MyQuaternion(
            (Mathf.Sin((1 - t) * omega) * q.w + Mathf.Sin(t * omega) * q1.w) / Mathf.Sin(omega),
            (Mathf.Sin((1 - t) * omega) * q.x + Mathf.Sin(t * omega) * q1.x) / Mathf.Sin(omega),
            (Mathf.Sin((1 - t) * omega) * q.y + Mathf.Sin(t * omega) * q1.y) / Mathf.Sin(omega),
            (Mathf.Sin((1 - t) * omega) * q.z + Mathf.Sin(t * omega) * q1.z) / Mathf.Sin(omega)
        );
        return result;
    }


    public static MyQuaternion SLERP(MyQuaternion q, float angle, Vector3 axis, float t)
    {
        MyQuaternion finalQuaternion = new MyQuaternion(axis, angle);
        return SLERP(q, finalQuaternion, t);
    }
}
 