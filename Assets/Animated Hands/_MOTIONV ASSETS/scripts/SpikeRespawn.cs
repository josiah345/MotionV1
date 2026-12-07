using UnityEngine;
using Unity.XR.CoreUtils;

[RequireComponent(typeof(Collider))]
public class SpikeRespawn : MonoBehaviour
{
    public string activatorTag = "Open", respawnPointName = "Room4_Respawn";
    public bool matchRotation = true;
    public float cooldown = 1f;
    public AudioClip hurtSound;

    private static float lastRespawnTime = -999f;
    private Transform rig, head, respawnPoint;
    private Room4_Manager roomManager;

    private void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
        var rb = GetComponent<Rigidbody>();
        if (!rb) rb = gameObject.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    private void Start()
    {
        var origin = FindFirstObjectByType<XROrigin>();
        if (origin)
        {
            rig = origin.transform;
            head = origin.Camera ? origin.Camera.transform : Camera.main.transform;
        }
        var point = GameObject.Find(respawnPointName);
        if (point) respawnPoint = point.transform;
        roomManager = FindFirstObjectByType<Room4_Manager>();
        if (!rig || !respawnPoint) Debug.LogWarning($"SpikeRespawn on {name}: player or respawn point not found.", this);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!rig || !respawnPoint || !other.CompareTag(activatorTag) || Time.time - lastRespawnTime < cooldown) return;
        lastRespawnTime = Time.time;

        if (hurtSound) AudioSource.PlayClipAtPoint(hurtSound, head.position);

        var cc = rig.GetComponentInChildren<CharacterController>();
        if (cc) cc.enabled = false;

        if (matchRotation)
        {
            float angle = Vector3.SignedAngle(Vector3.ProjectOnPlane(head.forward, Vector3.up),
                                              Vector3.ProjectOnPlane(respawnPoint.forward, Vector3.up), Vector3.up);
            rig.RotateAround(head.position, Vector3.up, angle);
        }

        Vector3 offset = head.position - rig.position;
        rig.position = new Vector3(respawnPoint.position.x - offset.x, rig.position.y, respawnPoint.position.z - offset.z);

        if (cc) cc.enabled = true;
        if (roomManager) roomManager.ResetRoom();
    }
}