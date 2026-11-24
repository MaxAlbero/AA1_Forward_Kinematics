using UnityEngine;

// Una articulacion con 1 grado de libertad (DOF).
// Un hombro de 2 DOF se modela como 2 RobotJoint seguidos con link = (0,0,0) en el primero.
[System.Serializable]
public class RobotJoint
{
    public string name;
    public Transform transform;                 // objeto visual (opcional)

    public Vector3 mount = Vector3.zero;        // desplazamiento local desde el final del eslabon anterior
    public Vector3 axis = Vector3.forward;      // eje de giro LOCAL
    public Vector3 link = Vector3.zero;         // vector local hasta el final de este eslabon

    public float minAngle = -90f;               // limites en grados
    public float maxAngle = 90f;

    [HideInInspector] public float angle;       // grados, valor actual
    [HideInInspector] public float target;      // grados, valor deseado

    public void SetTarget(float value)
    {
        target = System.Math.Max(minAngle, System.Math.Min(maxAngle, value));
    }

    public float ClampAngle(float value)
    {
        return System.Math.Max(minAngle, System.Math.Min(maxAngle, value));
    }
}
