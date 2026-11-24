using System;
using System.Collections.Generic;
using UnityEngine;

// Interfaz entre el modelo del robot (FK) y Unity.
// Controles: 1..9 selecciona articulacion, A/D (o flechas) la mueve, ESPACIO coge/suelta.
public class MyRobotController : MonoBehaviour
{
    [Header("Cadena (hombro -> codo -> muneca)")]
    public Transform basePoint;
    public List<RobotJoint> arm = new List<RobotJoint>();

    [Header("Dedos (cada uno con su 'mount' respecto a la mano)")]
    public List<RobotJoint> fingers = new List<RobotJoint>();

    [Header("Escena")]
    public List<Collider> obstacles = new List<Collider>();   // paredes, suelo, obstaculos
    public List<Transform> graspables = new List<Transform>();
    public float linkRadius = 0.15f;

    [Header("Movimiento")]
    public float maxAngularSpeed = 60f;   // grados/s
    public float smoothing = 8f;          // mayor = sigue antes al objetivo

    [Header("Agarre")]
    public float grabRadius = 0.6f;
    public float maxReleaseSpeed = 0.3f;  // m/s: solo se suelta si va despacio

    int selected = 0;

    // buffers FK (evitan crear listas cada frame)
    readonly List<Vector3> jPos = new List<Vector3>(), ePos = new List<Vector3>();
    readonly List<MyQuaternion> jRot = new List<MyQuaternion>();
    readonly List<List<RobotJoint>> fingerChains = new List<List<RobotJoint>>();

    Vector3 tipPos, lastTip;
    MyQuaternion tipRot;
    float tipSpeed;

    // objeto agarrado
    Transform held;
    Vector3 relPos;
    MyQuaternion relRot;
    Rigidbody heldRb;

    void Start()
    {
        foreach (RobotJoint f in fingers)
            fingerChains.Add(new List<RobotJoint> { f });

        ComputeArm(out tipPos, out tipRot);
        FK.Apply(arm, jPos, jRot);
        lastTip = tipPos;
    }

    void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;

        HandleInput(dt);
        StepArm(dt);
        StepFingers(dt);
        UpdateHeld();
    }

    // ---------- entrada ----------
    void HandleInput(float dt)
    {
        for (int i = 0; i < arm.Count && i < 9; i++)
            if (Input.GetKeyDown(KeyCode.Alpha1 + i)) selected = i;

        float axis = Input.GetAxisRaw("Horizontal");
        if (axis != 0f && selected < arm.Count)
            arm[selected].SetTarget(arm[selected].target + axis * maxAngularSpeed * dt);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (held == null) TryGrab(); else TryRelease();
        }
    }

    // ---------- brazo ----------
    void ComputeArm(out Vector3 tp, out MyQuaternion tr)
    {
        Quaternion b = basePoint.rotation;
        FK.Compute(arm, basePoint.position, new MyQuaternion(b.w, b.x, b.y, b.z),
                   jPos, ePos, jRot, out tp, out tr);
    }

    void StepArm(float dt)
    {
        float[] old = new float[arm.Count];
        float k = 1f - (float)Math.Exp(-smoothing * dt);
        float maxStep = maxAngularSpeed * dt;

        for (int i = 0; i < arm.Count; i++)
        {
            old[i] = arm[i].angle;
            float step = (arm[i].target - arm[i].angle) * k;
            step = Math.Max(-maxStep, Math.Min(maxStep, step));
            arm[i].angle = arm[i].ClampAngle(arm[i].angle + step);
        }

        ComputeArm(out tipPos, out tipRot);

        if (Collides(jPos, ePos))
        {
            // pose invalida: volvemos atras y cancelamos el objetivo
            for (int i = 0; i < arm.Count; i++) { arm[i].angle = old[i]; arm[i].target = old[i]; }
            ComputeArm(out tipPos, out tipRot);
        }

        FK.Apply(arm, jPos, jRot);

        tipSpeed = (tipPos - lastTip).magnitude / dt;
        lastTip = tipPos;
    }

    bool Collides(List<Vector3> a, List<Vector3> b)
    {
        for (int i = 0; i < a.Count; i++)
        {
            if ((b[i] - a[i]).sqrMagnitude < 1e-6f) continue;
            foreach (Collider col in obstacles)
            {
                if (col == null) continue;
                Bounds bd = col.bounds;
                bd.Expand(linkRadius * 2f);
                if (MyCollision.SegmentAABB(a[i], b[i], bd.min, bd.max)) return true;
            }
        }
        return false;
    }

    // ---------- dedos ----------
    void StepFingers(float dt)
    {
        float k = 1f - (float)Math.Exp(-smoothing * dt);
        List<Vector3> fj = new List<Vector3>(), fe = new List<Vector3>();
        List<MyQuaternion> fr = new List<MyQuaternion>();

        for (int i = 0; i < fingers.Count; i++)
        {
            RobotJoint f = fingers[i];
            f.angle += (f.target - f.angle) * k;

            Vector3 tp; MyQuaternion tr;
            FK.Compute(fingerChains[i], tipPos, tipRot, fj, fe, fr, out tp, out tr);
            FK.Apply(fingerChains[i], fj, fr);
        }
    }

    void SetFingers(bool closed)
    {
        foreach (RobotJoint f in fingers) f.SetTarget(closed ? f.maxAngle : f.minAngle);
    }

    // ---------- agarre ----------
    void TryGrab()
    {
        Transform best = null;
        float bestDist = grabRadius;
        foreach (Transform t in graspables)
        {
            float d = (t.position - tipPos).magnitude;
            if (d < bestDist) { bestDist = d; best = t; }
        }
        if (best == null) { Debug.Log("Ningun objeto al alcance."); return; }

        held = best;
        MyQuaternion inv = tipRot.Conjugate();
        relPos = Rotation3D.QuaternionRot(held.position - tipPos, inv);
        Quaternion q = held.rotation;
        relRot = MyQuaternion.Multiply(inv, new MyQuaternion(q.w, q.x, q.y, q.z));

        heldRb = held.GetComponent<Rigidbody>();
        if (heldRb != null) heldRb.isKinematic = true;
        SetFingers(true);
    }

    void TryRelease()
    {
        if (tipSpeed > maxReleaseSpeed)
        {
            Debug.Log("Frena antes de soltar el objeto.");
            return;
        }
        if (heldRb != null) heldRb.isKinematic = false;
        held = null; heldRb = null;
        SetFingers(false);
    }

    void UpdateHeld()
    {
        if (held == null) return;
        held.position = tipPos + Rotation3D.QuaternionRot(relPos, tipRot);
        MyQuaternion r = MyQuaternion.Multiply(tipRot, relRot).Normalize();
        held.rotation = new Quaternion(r.x, r.y, r.z, r.w);
    }
}
