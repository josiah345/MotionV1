using UnityEngine;
using Unity.XR.CoreUtils;

public class PlayerGroundFollow : MonoBehaviour
{
    public float climbSpeed = 2f, fallSpeed = 4f, maxRayDistance = 5f;
    public LayerMask groundLayers = ~0;

    private Transform head;
    private CharacterController cc;
    private float heightAboveGround;
    private bool ready;

    private void Start()
    {
        var origin = GetComponent<XROrigin>();
        head = origin && origin.Camera ? origin.Camera.transform : Camera.main.transform;
        cc = GetComponentInChildren<CharacterController>();
        ready = FindGround(out float groundY);
        if (ready) heightAboveGround = transform.position.y - groundY;
        else Debug.LogWarning("PlayerGroundFollow: no ground below the player at start.", this);
    }

    private void LateUpdate()
    {
        if (!ready || !FindGround(out float groundY)) return;
        float y = transform.position.y, target = groundY + heightAboveGround;
        float dy = Mathf.MoveTowards(y, target, (target > y ? climbSpeed : fallSpeed) * Time.deltaTime) - y;
        if (dy == 0f) return;
        if (cc && cc.enabled) cc.Move(Vector3.up * dy);
        else transform.position += Vector3.up * dy;
    }

    private bool FindGround(out float groundY)
    {
        groundY = float.NegativeInfinity;
        foreach (var hit in Physics.RaycastAll(head.position, Vector3.down, maxRayDistance, groundLayers, QueryTriggerInteraction.Ignore))
            if (!hit.collider.transform.IsChildOf(transform) && hit.point.y > groundY) groundY = hit.point.y;
        return !float.IsNegativeInfinity(groundY);
    }
}