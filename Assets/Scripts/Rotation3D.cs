using UnityEngine;
using System;
using UnityEngine.UIElements;
public static class Rotation3D 
{
    public static Vector3 MatrixRot(Vector3 p, string axis, float angle)
    {
        float c = (float)Mathf.Cos(angle);
        float s = (float)Mathf.Sin(angle);

        if (axis == "z")
        {
            float newX = c * p.x - s * p.y;
            float newY = s * p.x + c * p.y;
            return new Vector3(newX, newY, p.z);

        }
        if (axis == "x")
        {
            float newY = c * p.y - s * p.z;
            float newZ = s * p.y + c * p.z;
            return new Vector3(p.x, newY, newZ);
        }
        if (axis == "y")
        {
            float newX = c * p.x + s * p.z;
            float newZ = -s * p.x + c * p.z;
            return new Vector3(newX, p.y, newZ);
        }
        throw new ArgumentException("Axis must be 'x', 'y', or 'z'"); 
    }

    public static Vector3 QuaternionRot(Vector3 p, float angle, Vector3 axis)
    {

        axis.Normalize();
        MyQuaternion a = new MyQuaternion(Mathf.Cos(angle/2), axis.x * Mathf.Sin(angle / 2), axis.y * Mathf.Sin(angle / 2), axis.z * Mathf.Sin(angle / 2));
         MyQuaternion aConjugate = a.Conjugate();
         MyQuaternion pQuat = new MyQuaternion(0, p.x, p.y, p.z);
         MyQuaternion rotatedQuat = MyQuaternion.Multiply(MyQuaternion.Multiply(a, pQuat), aConjugate);
         return new Vector3(rotatedQuat.x, rotatedQuat.y, rotatedQuat.z);


    }

    public static Vector3 QuaternionRot(Vector3 p, MyQuaternion q)
    {
        q = q.Normalize();
        MyQuaternion pQuat = new MyQuaternion(0, p.x, p.y, p.z);
        MyQuaternion inverse_q = q.Conjugate();
        MyQuaternion result = MyQuaternion.Multiply(q,MyQuaternion.Multiply(pQuat, inverse_q));
        return new Vector3(result.x, result.y, result.z);
    }




}
