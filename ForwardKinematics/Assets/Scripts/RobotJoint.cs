using UnityEngine;

[System.Serializable]
public class RobotJoint
{
    [Tooltip("Opcional: Transform que se coloca/orienta en esta articulacion (por ejemplo un modelo).")]
    public Transform visual;

    [Tooltip("Eje de giro en el marco local de la articulacion.")]
    public Vector3 axis = new Vector3(0f, 0f, 1f);

    [Tooltip("Vector desde esta articulacion hasta la siguiente (marco local, antes de girar).")]
    public Vector3 link = new Vector3(0f, 1f, 0f);

    [Header("Restricciones (grados)")]
    public float minAngle = -90f;
    public float maxAngle = 90f;
    public float startAngle = 0f;
    public float maxSpeed = 90f; // grados por segundo

     public float angle;
     public float target;
     public float velocity;

    public float Clamp(float a)
    {
        return Mathf.Clamp(a, minAngle * Mathf.Deg2Rad, maxAngle * Mathf.Deg2Rad);
    }
}
