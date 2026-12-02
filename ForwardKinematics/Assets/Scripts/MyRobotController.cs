using System.Collections.Generic;
using UnityEngine;
public class MyRobotController : MonoBehaviour
{
    [Header("Brazo")]
    [Tooltip("Si es null se usa el Transform de este objeto como base.")]
    public Transform baseTransform;
    public List<RobotJoint> joints = new List<RobotJoint>();
    public bool showLinks = true;

    [Header("Movimiento suave (muelle amortiguado critico)")]
    public float stiffness = 25f;

    [Header("Colisiones")]
    public List<Transform> obstacles = new List<Transform>();
    public float floorY = 0f;
    public float linkRadius = 0.1f;
    public int samplesPerLink = 6;
    [Tooltip("Eslabones iniciales que no se comprueban (columna de la base).")]
    public int skipLinks = 1;

    [Header("Objetos")]
    [Tooltip("Objetos que se pueden agarrar. NO los anadas tambien a Obstacles.")]
    public List<Transform> grabbables = new List<Transform>();
    public float grabDistance = 0.8f;
    public float releaseSpeed = 1.0f;
    public float rotateDuration = 0.8f;

    [Header("Cuerpo")]
    public float moveSpeed = 2f;
    public float turnSpeed = 90f;
    [Tooltip("Mitad del tamano del cubo de la base (en metros). El pivote de la base se asume en el CENTRO del cubo.")]
    public Vector3 baseHalfExtents = new Vector3(0.5f, 0.4f, 0.5f);
    [Tooltip("Radio de los puntos usados para comprobar la caja de la base.")]
    public float basePointRadius = 0.05f;
    [Tooltip("Puntos por eje para muestrear la caja de la base (minimo 2).")]
    public int baseSamplesPerAxis = 3;

    private Vector3 basePos;
    private float baseYaw;
    private MyQuaternion baseRot0;
    private float moveInput, turnInput;

    public bool IsBlocked { get; private set; }
    public bool IsHolding { get { return held != null; } }
    public Vector3 TipPosition { get { return pos[n]; } }

    // FK 
    private int n;
    private Vector3[] axes, links;
    private float[] angles, newVel;
    private Vector3[] pos, posTrial;
    private MyQuaternion[] rot, rotTrial;
    private List<LineRenderer> lines = new List<LineRenderer>();

    // Objeto agarrado 
    private Transform held;
    private float heldRadius;
    private Vector3 heldLocalPos;          // posicion respecto a la pinza (marco de la pinza)
    private MyQuaternion heldLocalRot;     // orientacion respecto a la pinza
    private MyQuaternion heldFrom, heldTo; // para animar el cambio de orientacion con SLERP
    private float heldT = 1f;

    private List<Transform> falling = new List<Transform>();

    void Awake()
    {
        if (baseTransform == null) baseTransform = transform;

        basePos = baseTransform.position;
        baseYaw = 0f;
        baseRot0 = MyQuaternion.FromUnity(baseTransform.rotation);

        n = joints.Count;
        axes = new Vector3[n];
        links = new Vector3[n];
        angles = new float[n];
        newVel = new float[n];
        pos = new Vector3[n + 1];
        posTrial = new Vector3[n + 1];
        rot = new MyQuaternion[n];
        rotTrial = new MyQuaternion[n];

        for (int i = 0; i < n; i++)
        {
            RobotJoint j = joints[i];
            j.angle = j.Clamp(j.startAngle * Mathf.Deg2Rad);
            j.target = j.angle;
            j.velocity = 0f;
            angles[i] = j.angle;
        }

        ComputeFK(angles, pos, rot, basePos, baseYaw);
    }
    void Start()
    {
        if (!showLinks) return;

        for (int i = 0; i < n; i++)
        {
            GameObject obj = new GameObject("Link_" + i);
            obj.transform.SetParent(transform);
            LineRenderer line = obj.AddComponent<LineRenderer>();
            line.positionCount = 2;
            line.startWidth = 0.12f;
            line.endWidth = 0.12f;
            line.material = new Material(Shader.Find("Sprites/Default"));
            line.startColor = Color.white;
            line.endColor = Color.white;
            lines.Add(line);
        }
        UpdateVisuals();
    }
    void Update()
    {
        float dt = Mathf.Min(Time.deltaTime, 0.05f); // evita saltos si hay un frame lento

        StepJoints(dt);
        UpdateHeldRotation(dt);
        UpdateHeldTransform();
        UpdateFalling(dt);
        UpdateVisuals();
    }
    public void SetJointTarget(int index, float angleRad)
    {
        if (index < 0 || index >= n) return;
        joints[index].target = joints[index].Clamp(angleRad);
    }

    public void SetJointTargetDegrees(int index, float angleDeg)
    {
        SetJointTarget(index, angleDeg * Mathf.Deg2Rad);
    }

    public void AddToJointTarget(int index, float deltaRad)
    {
        if (index < 0 || index >= n) return;
        joints[index].target = joints[index].Clamp(joints[index].target + deltaRad);
    }

    public bool Grab()
    {
        if (held != null) return false;

        Vector3 tip = pos[n];
        MyQuaternion R = rot[n - 1];

        Transform best = null;
        float bestDist = grabDistance;
        for (int i = 0; i < grabbables.Count; i++)
        {
            if (grabbables[i] == null) continue;
            float d = (grabbables[i].position - tip).magnitude;
            if (d < bestDist) { bestDist = d; best = grabbables[i]; }
        }
        if (best == null) return false;

        held = best;
        falling.Remove(held);

        Rigidbody rb = held.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        // Offset del objeto expresado en el marco de la pinza: R^-1 * (p - tip)
        MyQuaternion Rinv = R.Conjugate();
        heldLocalPos = Rotation3D.QuaternionRot(held.position - tip, Rinv);
        heldLocalRot = MyQuaternion.Multiply(Rinv, MyQuaternion.FromUnity(held.rotation)).Normalize();
        heldFrom = heldLocalRot;
        heldTo = heldLocalRot;
        heldT = 1f;

        Vector3 s = held.lossyScale;
        heldRadius = 0.5f * Mathf.Min(s.x, Mathf.Min(s.y, s.z)); // esfera inscrita
        return true;
    }

    public bool Release()
    {
        if (held == null) return false;
        falling.Add(held);
        held = null;
        return true;
    }
    public bool RotateHeldObject(Vector3 axisInGripperFrame, float angleRad)
    {
        if (held == null) return false;

        MyQuaternion dq = new MyQuaternion(axisInGripperFrame, angleRad);
        heldFrom = heldLocalRot;
        heldTo = MyQuaternion.Multiply(dq, heldTo).Normalize();
        heldT = 0f;
        return true;
    }
    public void SetBaseInput(float forward, float turn)
    {
        moveInput = Mathf.Clamp(forward, -1f, 1f);
        turnInput = Mathf.Clamp(turn, -1f, 1f);
    }

    private void ComputeFK(float[] a, Vector3[] p, MyQuaternion[] r, Vector3 bPos, float bYaw)
    {
        for (int i = 0; i < n; i++)
        {
            axes[i] = joints[i].axis;
            links[i] = joints[i].link;
        }

        MyQuaternion yawQ = new MyQuaternion(new Vector3(0f, 1f, 0f), bYaw);
        MyQuaternion bRot = MyQuaternion.Multiply(yawQ, baseRot0).Normalize();

        FK.Chain(bPos, bRot, axes, links, a, p, r);
    }

    // La base es un cubo cuyo pivote (bPos) esta en su centro.
    // Se muestrea su volumen con puntos (esquinas, aristas, caras e interior) girados con el yaw.
    private bool BaseCollides(Vector3 bPos, float yaw)
    {
        MyQuaternion yawQ = new MyQuaternion(new Vector3(0f, 1f, 0f), yaw);
        int k = Mathf.Max(2, baseSamplesPerAxis);

        for (int ix = 0; ix < k; ix++)
            for (int iy = 0; iy < k; iy++)
                for (int iz = 0; iz < k; iz++)
                {
                    // t en [-1, 1]
                    float tx = 2f * ix / (k - 1) - 1f;
                    float ty = 2f * iy / (k - 1) - 1f;
                    float tz = 2f * iz / (k - 1) - 1f;

                    Vector3 local = new Vector3(
                        tx * baseHalfExtents.x,
                        ty * baseHalfExtents.y,
                        tz * baseHalfExtents.z);

                    Vector3 p = bPos + Rotation3D.QuaternionRot(local, yawQ);
                    if (CollisionChecker.SphereHits(p, basePointRadius, obstacles, floorY))
                        return true;
                }
        return false;
    }

    private bool RobotCollides(Vector3[] p, MyQuaternion[] r, Vector3 bPos, float yaw)
    {
        if (BaseCollides(bPos, yaw))
        {
            Debug.Log("Base collides");
            return true;
        }

        if (CollisionChecker.ChainCollides(p, linkRadius, samplesPerLink, skipLinks, obstacles, floorY))
        {
            Debug.Log("Brazos collides");
            return true;
        }

        if (held != null)
        {
            Vector3 hp = HeldWorldPos(p[n], r[n - 1]);
            if (CollisionChecker.SphereHits(hp, heldRadius - 0.02f, obstacles, floorY - 0.01f))
                return true;
        }
        return false;
    }


    private void StepJoints(float dt)
    {
        float damping = 2f * Mathf.Sqrt(stiffness); // amortiguamiento critico

        for (int i = 0; i < n; i++)
        {
            RobotJoint j = joints[i];
            float tgt = j.Clamp(j.target);

            float accel = stiffness * (tgt - j.angle) - damping * j.velocity;
            float v = j.velocity + accel * dt;
            float vmax = j.maxSpeed * Mathf.Deg2Rad;
            v = Mathf.Clamp(v, -vmax, vmax);

            float a = j.Clamp(j.angle + v * dt);

            if (Mathf.Abs(tgt - a) < 0.0005f && Mathf.Abs(v) < 0.01f)
            {
                a = tgt;
                v = 0f;
            }

            angles[i] = a;
            newVel[i] = v;
        }

        // Base
        float newYaw = baseYaw + turnInput * turnSpeed * Mathf.Deg2Rad * dt;
        MyQuaternion yawQ = new MyQuaternion(new Vector3(0f, 1f, 0f), newYaw);
        Vector3 forward = Rotation3D.QuaternionRot(new Vector3(0f, 0f, 1f), yawQ);
        Vector3 newBasePos = basePos + forward * (moveInput * moveSpeed * dt);

        bool baseMoving = Mathf.Abs(moveInput) > 0f || Mathf.Abs(turnInput) > 0f;

        // Intento 1: brazo + base
        Vector3 tryPos = newBasePos;
        float tryYaw = newYaw;
        ComputeFK(angles, posTrial, rotTrial, tryPos, tryYaw);
        bool hit = RobotCollides(posTrial, rotTrial, tryPos, tryYaw);
        bool baseBlocked = false;

        // Intento 2: si choca, probar solo el brazo con la base quieta
        if (hit && baseMoving)
        {
            baseBlocked = true;
            tryPos = basePos;
            tryYaw = baseYaw;
            ComputeFK(angles, posTrial, rotTrial, tryPos, tryYaw);
            hit = RobotCollides(posTrial, rotTrial, tryPos, tryYaw);
        }

        if (hit)
        {
            IsBlocked = true;
            for (int i = 0; i < n; i++)
            {
                joints[i].velocity = 0f;
                joints[i].target = joints[i].angle;
            }
            return;
        }

        IsBlocked = baseBlocked;
        basePos = tryPos;
        baseYaw = tryYaw;

        for (int i = 0; i < n; i++)
        {
            joints[i].angle = angles[i];
            joints[i].velocity = newVel[i];
        }

        Vector3[] tp = pos; pos = posTrial; posTrial = tp;
        MyQuaternion[] tr = rot; rot = rotTrial; rotTrial = tr;
    }

    private Vector3 HeldWorldPos(Vector3 tip, MyQuaternion R)
    {
        return tip + Rotation3D.QuaternionRot(heldLocalPos, R);
    }

    private void UpdateHeldRotation(float dt)
    {
        if (held == null || heldT >= 1f) return;

        heldT = Mathf.Min(1f, heldT + dt / Mathf.Max(rotateDuration, 0.01f));
        heldLocalRot = Interpolation.SLERP(heldFrom, heldTo, Interpolation.SmoothStep(heldT));
    }

    private void UpdateHeldTransform()
    {
        if (held == null) return;

        MyQuaternion R = rot[n - 1];
        held.position = HeldWorldPos(pos[n], R);
        held.rotation = MyQuaternion.Multiply(R, heldLocalRot).Normalize().ToUnity();
    }

    private void UpdateFalling(float dt)
    {
        for (int i = falling.Count - 1; i >= 0; i--)
        {
            Transform o = falling[i];
            if (o == null) { falling.RemoveAt(i); continue; }

            float half = o.lossyScale.y * 0.5f;
            Vector3 p = o.position;
            float bottom = p.y - half;

            float support = CollisionChecker.SupportHeight(p, obstacles, floorY, bottom + 0.05f);
            float targetY = support + half;
            float dist = p.y - targetY;

            if (dist <= 0.001f)
            {
                p.y = targetY;
                o.position = p;
                falling.RemoveAt(i);
                continue;
            }

            // Frena al acercarse al apoyo para que la entrega sea suave.
            float speed = Mathf.Clamp(dist * 3f, 0.2f, releaseSpeed);
            p.y = p.y - Mathf.Min(speed * dt, dist);
            o.position = p;
        }
    }

    private void UpdateVisuals()
    {
        baseTransform.position = basePos;
        baseTransform.rotation = MyQuaternion.Multiply(
        new MyQuaternion(new Vector3(0f, 1f, 0f), baseYaw), baseRot0).ToUnity();

        for (int i = 0; i < n; i++)
        {
            if (joints[i].visual != null)
            {
                joints[i].visual.position = pos[i];
                joints[i].visual.rotation = rot[i].ToUnity();
            }

            if (i < lines.Count)
            {
                lines[i].SetPosition(0, pos[i]);
                lines[i].SetPosition(1, pos[i + 1]);
            }
        }
    }

    // Dibuja la caja de colision de la base en la vista Scene para ajustarla a ojo.
    void OnDrawGizmosSelected()
    {
        Vector3 c = Application.isPlaying ? basePos : (baseTransform != null ? baseTransform.position : transform.position);
        Quaternion q = Application.isPlaying ? Quaternion.Euler(0f, baseYaw * Mathf.Rad2Deg, 0f) : Quaternion.identity;

        Gizmos.color = Color.green;
        Gizmos.matrix = Matrix4x4.TRS(c, q, Vector3.one);
        Gizmos.DrawWireCube(Vector3.zero, baseHalfExtents * 2f);
        Gizmos.matrix = Matrix4x4.identity;
    }
}
