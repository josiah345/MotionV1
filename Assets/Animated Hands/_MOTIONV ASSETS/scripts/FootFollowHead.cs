using UnityEngine;

public class FootFollowHead : MonoBehaviour
{
    public Transform head;
    public Transform origin;
    public Vector3 offset;
    public MotionVSerialReceiver receiver;
    public float moveSpeed = 1.5f;
    public float stopDistance = 0.3f;
    public float maxRayDistance = 20f;
    public LayerMask walkableMask = ~0;
    public float moveHoldTime = 0.4f;

    [Header("Turn lock")]
    public float turnSpeedThreshold = 40f;   // deg/sec: above this = "turning"
    public float steadyTime = 0.25f;         // head must be calm this long before moving
    public float turnSmoothing = 10f;        // higher = reacts faster, lower = smoother

    CharacterController controller;
    float moveUntil = 0f;

    Quaternion lastHeadRot;
    float smoothedTurnSpeed = 0f;
    float steadyTimer = 0f;

    void Awake()
    {
        controller = origin.GetComponent<CharacterController>();
        lastHeadRot = head.rotation;
    }

    void OnEnable()  { if (receiver) receiver.OnFootState += HandleFoot; }
    void OnDisable() { if (receiver) receiver.OnFootState -= HandleFoot; }

    void HandleFoot(int state)
    {
        if (state == 1)
            moveUntil = Time.time + moveHoldTime;
    }

    void Update()
    {
        UpdateTurnState();

        if (Time.time > moveUntil) return;
        if (steadyTimer < steadyTime) return; // still turning / just stopped turning

        Vector3 target;
        if (Physics.Raycast(head.position, head.forward, out RaycastHit hit, maxRayDistance, walkableMask))
            target = hit.point;
        else
            target = head.position + head.forward * maxRayDistance;

        Vector3 toTarget = target - origin.position;
        toTarget.y = 0f;

        if (toTarget.magnitude <= stopDistance) return;

        Vector3 move = toTarget.normalized * moveSpeed * Time.deltaTime;
        move.y = -0.5f * Time.deltaTime;
        controller.Move(move);
    }

    void UpdateTurnState()
    {
        float dt = Mathf.Max(Time.deltaTime, 0.0001f);

        // angle between last frame's rotation and this frame's
        float angle = Quaternion.Angle(lastHeadRot, head.rotation);
        float rawTurnSpeed = angle / dt;
        lastHeadRot = head.rotation;

        // smooth out sensor jitter
        smoothedTurnSpeed = Mathf.Lerp(smoothedTurnSpeed, rawTurnSpeed, 1f - Mathf.Exp(-turnSmoothing * dt));

        if (smoothedTurnSpeed > turnSpeedThreshold)
            steadyTimer = 0f;
        else
            steadyTimer += dt;
    }

    void LateUpdate()
    {
        Vector3 pos = head.position + offset;
        pos.y = origin.position.y;
        transform.position = pos;
    }
}