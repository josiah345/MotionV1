using System.Collections.Generic;
using UnityEngine;

public class ResetToStart : MonoBehaviour
{
    public string group = "Room5";
    public float holdTime = 2f;

    private static readonly List<ResetToStart> all = new List<ResetToStart>();
    private Vector3 startPos;
    private Quaternion startRot;
    private Rigidbody rb;
    private RigidbodyConstraints startConstraints;
    private float releaseTime = -1f;

    private void Awake()
    {
        startPos = transform.position;
        startRot = transform.rotation;
        rb = GetComponent<Rigidbody>();
        if (rb) startConstraints = rb.constraints;
    }

    private void OnEnable() => all.Add(this);
    private void OnDisable() => all.Remove(this);

    private void Update()
    {
        if (releaseTime < 0f || Time.time < releaseTime) return;
        rb.constraints = startConstraints;
        releaseTime = -1f;
    }

    public void ResetNow()
    {
        if (rb)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = startPos;
            rb.rotation = startRot;
            rb.constraints = RigidbodyConstraints.FreezeAll;
            releaseTime = Time.time + holdTime;
        }
        transform.SetPositionAndRotation(startPos, startRot);
    }

    public static void ResetGroup(string group)
    {
        foreach (var r in all) if (r.group == group) r.ResetNow();
    }
}