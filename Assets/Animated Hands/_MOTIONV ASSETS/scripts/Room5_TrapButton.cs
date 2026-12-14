using UnityEngine;
using UnityEngine.Events;
using Unity.XR.CoreUtils;

public class Room5_TrapButton : MonoBehaviour
{
    public Transform buttonTop;
    public float pressDepth = 0.03f, moveSpeed = 15f, pressedTime = 0.5f;
    public Material defaultMaterial, pressedMaterial;
    public AudioClip trapSound;
    public string activatorTag = "Open", respawnPointName = "Room5_Respawn", resetGroup = "Room5";
    public bool matchRotation = true;
    public float cooldown = 1f;
    public UnityEvent onTriggered;

    private static float lastTriggerTime = -999f;
    private Transform rig, head, respawnPoint;
    private Vector3 restPos;
    private Renderer topRenderer;
    private float pressedTimer;

    private void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
        restPos = buttonTop.localPosition;
        topRenderer = buttonTop.GetComponent<Renderer>();
        SetMaterial(defaultMaterial);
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
        if (!rig || !respawnPoint) Debug.LogWarning($"Room5_TrapButton on {name}: player or respawn point not found.", this);
    }

    private void Update()
    {
        if (pressedTimer > 0f && (pressedTimer -= Time.deltaTime) <= 0f) SetMaterial(defaultMaterial);
        Vector3 target = pressedTimer > 0f ? restPos + Vector3.down * pressDepth : restPos;
        buttonTop.localPosition = Vector3.Lerp(buttonTop.localPosition, target, Time.deltaTime * moveSpeed);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!rig || !respawnPoint || !other.CompareTag(activatorTag) || Time.time - lastTriggerTime < cooldown) return;
        lastTriggerTime = Time.time;

        pressedTimer = pressedTime;
        SetMaterial(pressedMaterial);
        if (trapSound) AudioSource.PlayClipAtPoint(trapSound, transform.position);

        Respawn();
        ResetToStart.ResetGroup(resetGroup);
        onTriggered.Invoke();
    }

    private void Respawn()
    {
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
    }

    private void SetMaterial(Material m)
    {
        if (topRenderer && m) topRenderer.sharedMaterial = m;
    }
}