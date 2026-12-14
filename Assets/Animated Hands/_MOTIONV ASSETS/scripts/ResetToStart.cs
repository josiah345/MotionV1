using System.Collections.Generic;
using UnityEngine;

public class ResetToStart : MonoBehaviour
{
    public string group = "Room5";

    private static readonly List<ResetToStart> all = new List<ResetToStart>();
    private Vector3 startPos;
    private Quaternion startRot;
    private Rigidbody rb;

    private void Awake()
    {
        startPos = transform.position;
        startRot = transform.rotation;
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable() => all.Add(this);
    private void OnDisable() => all.Remove(this);

    public void ResetNow()
    {
        if (rb)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = startPos;
            rb.rotation = startRot;
        }
        transform.SetPositionAndRotation(startPos, startRot);
    }

    public static void ResetGroup(string group)
    {
        foreach (var r in all) if (r.group == group) r.ResetNow();
    }
}