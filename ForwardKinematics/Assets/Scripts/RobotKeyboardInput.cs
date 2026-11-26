using UnityEngine;

public class RobotKeyboardInput : MonoBehaviour
{
    public MyRobotController robot;
    public float jointSpeed = 1.2f;                 // rad/s mientras se mantiene la tecla
    public float objectRotationStep = Mathf.PI / 4; // 45 grados
    public Transform debugBox;
    private static readonly KeyCode[] plus = { KeyCode.Q, KeyCode.W, KeyCode.E, KeyCode.R };
    private static readonly KeyCode[] minus = { KeyCode.A, KeyCode.S, KeyCode.D, KeyCode.F };

    void Update()
    {
        if (robot == null) return;

        for (int i = 0; i < plus.Length; i++)
        {
            if (Input.GetKey(plus[i])) robot.AddToJointTarget(i, jointSpeed * Time.deltaTime);
            if (Input.GetKey(minus[i])) robot.AddToJointTarget(i, -jointSpeed * Time.deltaTime);
        }

        if (Input.GetKeyDown(KeyCode.G))
        {
            if (robot.IsHolding) robot.Release();
            else robot.Grab();
        }

        Vector3 yAxis = new Vector3(0f, 1f, 0f);
        Vector3 zAxis = new Vector3(0f, 0f, 1f);
        Vector3 xAxis = new Vector3(1f, 0f, 0f);

        if (Input.GetKeyDown(KeyCode.Z))
        {
            robot.RotateHeldObject(yAxis, objectRotationStep);
            Debug.Log("Rotando");
        }

        if (Input.GetKeyDown(KeyCode.X)) robot.RotateHeldObject(yAxis, -objectRotationStep);
        if (Input.GetKeyDown(KeyCode.C)) robot.RotateHeldObject(zAxis, objectRotationStep);
        if (Input.GetKeyDown(KeyCode.V)) robot.RotateHeldObject(zAxis, -objectRotationStep);
        if (Input.GetKeyDown(KeyCode.B)) robot.RotateHeldObject(xAxis, objectRotationStep);
        if (Input.GetKeyDown(KeyCode.N)) robot.RotateHeldObject(xAxis, -objectRotationStep);

        float fwd = 0f, turn = 0f;
        if (Input.GetKey(KeyCode.UpArrow)) fwd += 1f;
        if (Input.GetKey(KeyCode.DownArrow)) fwd -= 1f;
        if (Input.GetKey(KeyCode.RightArrow)) turn += 1f;
        if (Input.GetKey(KeyCode.LeftArrow)) turn -= 1f;
        robot.SetBaseInput(fwd, turn);
    }

    void OnGUI()
    {
        if (robot == null) return;

        string text =
            "Q/A W/S E/D R/F: articulaciones 0-3\n" +
            "G: agarrar / soltar\n" +
            "Z/X C/V B/N: girar objeto\n" +
            "Flechas: mover / girar base\n" +
            (robot.IsHolding ? "[Sosteniendo objeto]\n" : "") +
            (robot.IsBlocked ? "[COLISION: movimiento bloqueado]" : "");

        GUI.Label(new Rect(10, 10, 420, 120), text);
        //string dbg = "joints: " + robot.joints.Count + "\n";
        //for (int i = 0; i < robot.joints.Count; i++)
        //{
        //    RobotJoint j = robot.joints[i];
        //    dbg += i + "  ang=" + j.angle.ToString("F2") + "  tgt=" + j.target.ToString("F2")
        //         + "  min=" + j.minAngle + "  max=" + j.maxAngle + "  vmax=" + j.maxSpeed + "\n";
        //}
        //GUI.Label(new Rect(10, 130, 500, 200), dbg);
        //if (debugBox != null)
        //{
        //    float d = (debugBox.position - robot.TipPosition).magnitude;
        //    GUI.Label(new Rect(10, 340, 500, 40),
        //        "Distancia pinza-caja: " + d.ToString("F2") + "  (agarra si < " + robot.grabDistance + ")");
        //}
    }

}
