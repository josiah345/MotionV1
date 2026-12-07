using UnityEngine;

public class Room4_PressurePlate : MonoBehaviour
{
    public Transform plateTop;
    public float pressDepth = 0.05f, moveSpeed = 15f;
    public AudioClip clickSound;
    public Material defaultMaterial, pressedMaterial;
    public string blockTag = "PushBlock";

    public bool IsPressed => count > 0;

    private Vector3 restPos;
    private Renderer topRenderer;
    private int count;

    private void Awake()
    {
        restPos = plateTop.localPosition;
        topRenderer = plateTop.GetComponent<Renderer>();
        SetMaterial(false);
    }

    private void Update()
    {
        Vector3 target = IsPressed ? restPos + Vector3.down * pressDepth : restPos;
        plateTop.localPosition = Vector3.Lerp(plateTop.localPosition, target, Time.deltaTime * moveSpeed);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(blockTag) || ++count > 1) return;
        SetMaterial(true);
        if (clickSound) AudioSource.PlayClipAtPoint(clickSound, transform.position);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(blockTag)) return;
        count = Mathf.Max(0, count - 1);
        if (count == 0) SetMaterial(false);
    }

    private void SetMaterial(bool pressed)
    {
        var m = pressed ? pressedMaterial : defaultMaterial;
        if (topRenderer && m) topRenderer.sharedMaterial = m;
    }
}