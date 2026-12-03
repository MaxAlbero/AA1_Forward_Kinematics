using UnityEngine;
using System;

public class MyQuaternion
{
    public float w;
    public float x, y, z;

    public MyQuaternion(float w, float x, float y, float z)
    {
        this.w = w;
        this.x = x;
        this.y = y;
        this.z = z;
    }

    public MyQuaternion(Vector3 axis, float angle)
    {
        axis.Normalize(); // el eje debe ser unitario
        float halfAngle = angle * 0.5f;
        float s = Mathf.Sin(halfAngle);
        float c = Mathf.Cos(halfAngle);
        this.w = c;
        this.x = axis.x * s;
        this.y = axis.y * s;
        this.z = axis.z * s;
    }

    public static MyQuaternion IdentityQuaternion()
    {
        return new MyQuaternion(1, 0, 0, 0);
    }

    public float Norm()
    {
        return (float)Mathf.Sqrt(w * w + x * x + y * y + z * z);
    }

    public MyQuaternion Normalize()
    {
        float norm = Norm();
        if (norm < 1e-8f)
        {
            throw new InvalidOperationException("Cannot normalize a quaternion with zero norm.");
        }
        return new MyQuaternion(w / norm, x / norm, y / norm, z / norm);
    }

    public MyQuaternion Conjugate()
    {
        return new MyQuaternion(w, -x, -y, -z);
    }

    public static MyQuaternion Multiply(MyQuaternion a, MyQuaternion b)
    {
        return new MyQuaternion(
            a.w * b.w - a.x * b.x - a.y * b.y - a.z * b.z,
            a.w * b.x + a.x * b.w + a.y * b.z - a.z * b.y,
            a.w * b.y - a.x * b.z + a.y * b.w + a.z * b.x,
            a.w * b.z + a.x * b.y - a.y * b.x + a.z * b.w
        );
    }

    public static float ScalarProduct(MyQuaternion a, MyQuaternion b)
    {
        return a.w * b.w + a.x * b.x + a.y * b.y + a.z * b.z;
    }

    public static MyQuaternion ProductByScalar(MyQuaternion q, float scalar)
    {
        return new MyQuaternion(q.w * scalar, q.x * scalar, q.y * scalar, q.z * scalar);
    }

    public static MyQuaternion Sum(MyQuaternion a, MyQuaternion b)
    {
        return new MyQuaternion(a.w + b.w, a.x + b.x, a.y + b.y, a.z + b.z);
    }
    public Quaternion ToUnity()
    {
        return new Quaternion(x, y, z, w);
    }

    public static MyQuaternion FromUnity(Quaternion q)
    {
        return new MyQuaternion(q.w, q.x, q.y, q.z);
    }
}
