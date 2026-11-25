using UnityEngine;

public class Testing_Slerp : MonoBehaviour
{
    public Transform objectA;
    public float dt = 0.02f;
    public float time = 0.0f;

    public float angleRotation = Mathf.PI / 2;
    public Vector3 rotationAxis = new Vector3(0.0f, 0.0f, 1.0f);

    MyQuaternion initialQuaternion;

    Vector3 initialPosition;


    void Start()
    {
        initialQuaternion = MyQuaternion.IdentityQuaternion();
        initialPosition = objectA.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (time < 1.0f)
        {
            //MyQuaternion currentQuaternion = Interpolation.SLERP(initialQuaternion, finalQuaternion, time);

            MyQuaternion currentQuaternion = Interpolation.SLERP(initialQuaternion, angleRotation,rotationAxis, time);
            Vector3 pA = Rotation3D.QuaternionRot(initialPosition, currentQuaternion);

            objectA.position = pA;

            time = Mathf.Min(time + dt, 1.0f);
        }

        //Vector3 pA = Rotation3D.QuaternionRot(initialPosition, finalQuaternion);
        //objectA.position = pA;
    }
}
