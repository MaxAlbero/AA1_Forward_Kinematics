using UnityEngine;

public class Simulation : MonoBehaviour
{

    public Transform ObjectA;
    public Transform ObjectB;
    public Transform ObjectC;
    public Transform ObjectD;

    public float time = 0.0f;
    public float dt = 0.1f;

    private Vector2 initialPositionA;
    private Vector2 initialPositionB;
    private Vector3 initialPositionC;
    private Vector3 initialPositionD;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initialPositionA = ObjectA.position;
        initialPositionB = ObjectB.position;
        initialPositionC = ObjectC.position;
        initialPositionD = ObjectD.position;
    }

    // Update is called once per frame
    void Update()
    {
        float angle = time;

        Vector2 pA = Rotation2D.MatrixRot(initialPositionA, angle);
        Vector2 pB = Rotation2D.ComplexRot(initialPositionB, angle);
        Vector3 pC = Rotation3D.MatrixRot(initialPositionC,"z" ,angle);

        Vector3 axis = new Vector3(0, 0, 1);
        Vector3 pD = Rotation3D.QuaternionRot(initialPositionD,angle ,axis);
        ObjectA.position = new Vector3(pA.x, pA.y, 0);
        ObjectB.position = new Vector3(pB.x, pB.y, 0);
        ObjectC.position = pC;
        ObjectD.position = pD;
        time += dt;
    }
}
