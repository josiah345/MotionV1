using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Room4_Manager : MonoBehaviour
{
    public List<Room4_Button> allButtons;
    public Transform bridgeLeft, bridgeRight;
    public float leftMergedZ, rightMergedZ, bridgeSpeed = 1.5f;
    public Room4_PressurePlate pressurePlate;
    public Rigidbody pushBlock;
    public SlidingDoor exitDoor;

    private float leftStartZ, rightStartZ;
    private Vector3 blockStartPos;
    private Quaternion blockStartRot;
    private bool bridgeFormed;
    private Coroutine bridgeRoutine;

    private void Awake()
    {
        leftStartZ = bridgeLeft.localPosition.z;
        rightStartZ = bridgeRight.localPosition.z;
        if (pushBlock) { blockStartPos = pushBlock.position; blockStartRot = pushBlock.rotation; }
    }

    private void Update()
    {
        if (pressurePlate && pressurePlate.IsPressed && exitDoor) exitDoor.OpenDoor();
    }

    public void ButtonPressed()
    {
        if (bridgeFormed || !allButtons.TrueForAll(b => b.isLockedDown)) return;
        bridgeFormed = true;
        MoveBridge(leftMergedZ, rightMergedZ);
    }

    public void ResetRoom()
    {
        bridgeFormed = false;
        allButtons.ForEach(b => b.ResetButton());
        MoveBridge(leftStartZ, rightStartZ);
        if (!pushBlock) return;
        pushBlock.linearVelocity = Vector3.zero;
        pushBlock.angularVelocity = Vector3.zero;
        pushBlock.position = blockStartPos;
        pushBlock.rotation = blockStartRot;
    }

    private void MoveBridge(float lz, float rz)
    {
        if (bridgeRoutine != null) StopCoroutine(bridgeRoutine);
        bridgeRoutine = StartCoroutine(SlideBridge(lz, rz));
    }

    private IEnumerator SlideBridge(float lz, float rz)
    {
        while (!Mathf.Approximately(bridgeLeft.localPosition.z, lz) || !Mathf.Approximately(bridgeRight.localPosition.z, rz))
        {
            float s = bridgeSpeed * Time.deltaTime;
            SetZ(bridgeLeft, lz, s);
            SetZ(bridgeRight, rz, s);
            yield return null;
        }
    }

    private static void SetZ(Transform t, float z, float s)
    {
        var p = t.localPosition; p.z = Mathf.MoveTowards(p.z, z, s); t.localPosition = p;
    }

    [ContextMenu("Save current bridge positions as MERGED")]
    private void SaveMerged()
    {
#if UNITY_EDITOR
        UnityEditor.Undo.RecordObject(this, "Save merged bridge positions");
#endif
        leftMergedZ = bridgeLeft.localPosition.z;
        rightMergedZ = bridgeRight.localPosition.z;
    }
}