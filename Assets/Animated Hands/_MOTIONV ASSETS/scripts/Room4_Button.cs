using UnityEngine;

public class Room4_Button : MonoBehaviour
{
    public Room4_Manager roomManager;
    public Transform buttonTop;
    public float pressDepth = 0.15f, moveSpeed = 15f;
    public AudioClip clickSound;
    public Material defaultMaterial, pressedMaterial;
    public string activatorTag = "Open";

    private Vector3 restPos;
    private Renderer topRenderer;
    private bool locked;

    public bool isLockedDown
    {
        get => locked;
        set { locked = value; topRenderer.sharedMaterial = locked ? pressedMaterial : defaultMaterial; }
    }

    private void Awake()
    {
        restPos = buttonTop.localPosition;
        topRenderer = buttonTop.GetComponent<Renderer>();
        isLockedDown = false;
    }

    private void Update()
    {
        Vector3 target = locked ? restPos + Vector3.down * pressDepth : restPos;
        buttonTop.localPosition = Vector3.Lerp(buttonTop.localPosition, target, Time.deltaTime * moveSpeed);
    }

    private void OnTriggerEnter(Collider other) => TryPress(other);
    private void OnTriggerStay(Collider other) => TryPress(other);

    private void TryPress(Collider other)
    {
        if (locked || !other.CompareTag(activatorTag)) return;
        if (clickSound) AudioSource.PlayClipAtPoint(clickSound, transform.position);
        isLockedDown = true;
        roomManager.ButtonPressed();
    }

    public void ResetButton() => isLockedDown = false;
}