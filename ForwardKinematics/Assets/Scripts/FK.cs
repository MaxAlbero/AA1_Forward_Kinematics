using UnityEngine;

public static class FK
{
    public static void Chain(
        Vector3 basePosition,
        MyQuaternion baseRotation,
        Vector3[] axes,
        Vector3[] links,
        float[] angles,
        Vector3[] positions,
        MyQuaternion[] rotations)
    {
        int n = angles.Length;
        positions[0] = basePosition;
        MyQuaternion current = baseRotation;

        for (int i = 0; i < n; i++)
        {
            MyQuaternion local = new MyQuaternion(axes[i], angles[i]);
            current = MyQuaternion.Multiply(current, local).Normalize();
            rotations[i] = current;
            positions[i + 1] = positions[i] + Rotation3D.QuaternionRot(links[i], current);
        }
    }
}