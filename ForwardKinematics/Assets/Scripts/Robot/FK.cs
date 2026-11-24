using System;
using System.Collections.Generic;
using UnityEngine;

// Cinematica directa con angulos ABSOLUTOS por articulacion.
// Recalcula toda la cadena desde la base: los ejes locales se arrastran solos
// y los limites son triviales.
public static class FK
{
    const float DEG2RAD = (float)(Math.PI / 180.0);

    public static void Compute(
        IList<RobotJoint> chain,
        Vector3 startPos, MyQuaternion startRot,
        List<Vector3> jointPos, List<Vector3> endPos, List<MyQuaternion> jointRot,
        out Vector3 tipPos, out MyQuaternion tipRot)
    {
        jointPos.Clear(); endPos.Clear(); jointRot.Clear();

        Vector3 pos = startPos;
        MyQuaternion rot = startRot;

        for (int i = 0; i < chain.Count; i++)
        {
            RobotJoint j = chain[i];

            pos += Rotation3D.QuaternionRot(j.mount, rot);

            MyQuaternion local = new MyQuaternion(j.axis.normalized, j.angle * DEG2RAD);
            rot = MyQuaternion.Multiply(rot, local).Normalize();

            jointPos.Add(pos);
            jointRot.Add(rot);

            pos += Rotation3D.QuaternionRot(j.link, rot);
            endPos.Add(pos);
        }

        tipPos = pos;
        tipRot = rot;
    }

    public static void Apply(IList<RobotJoint> chain, List<Vector3> jointPos, List<MyQuaternion> jointRot)
    {
        for (int i = 0; i < chain.Count; i++)
        {
            if (chain[i].transform == null) continue;
            chain[i].transform.position = jointPos[i];
            MyQuaternion r = jointRot[i];
            chain[i].transform.rotation = new Quaternion(r.x, r.y, r.z, r.w);
        }
    }
}
