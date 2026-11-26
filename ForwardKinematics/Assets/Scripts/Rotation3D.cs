using UnityEngine;

public static class Rotation3D
{
    public static Vector3 QuaternionRot(Vector3 p, float angle, Vector3 axis)
    {
        MyQuaternion q = new MyQuaternion(axis, angle); // normaliza el eje
        return QuaternionRot(p, q);
    }

    public static Vector3 QuaternionRot(Vector3 p, MyQuaternion q)
    {
        q = q.Normalize();
        MyQuaternion pQuat = new MyQuaternion(0, p.x, p.y, p.z);
        MyQuaternion inverse_q = q.Conjugate();
        MyQuaternion result = MyQuaternion.Multiply(q, MyQuaternion.Multiply(pQuat, inverse_q));
        return new Vector3(result.x, result.y, result.z);
    }
}