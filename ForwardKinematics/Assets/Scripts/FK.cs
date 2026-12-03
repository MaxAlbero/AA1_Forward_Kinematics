using System.Collections.Generic;
using UnityEngine;

public static class FK
{
    public static void ApplyFK(
        List<Transform> joints,
        Vector3 axis,
        float angle,
        int joint = 0 // index del pivote
        )
    {
        Vector3 pivot = joints[joint].position;

        for (int index = joint + 1; index < joints.Count; index++)
        {
            Vector3 pseudoLink = joints[index].position - pivot;
            Vector3 newPseudoLink = Rotation3D.QuaternionRot(pseudoLink, angle, axis);

            joints[index].position = pivot + newPseudoLink;
        }
    }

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
