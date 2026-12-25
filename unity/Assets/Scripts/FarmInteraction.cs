using UnityEngine;

public class FarmInteraction : MonoBehaviour
{
    private bool active;
    private Renderer targetRenderer;
    private Color originalColor;
    private Quaternion originalRotation;
    private bool isDoor;\n    private bool isGate;

    private void Awake()
    {
        targetRenderer = GetComponent<Renderer>();
        if (targetRenderer) originalColor = targetRenderer.material.color;
        originalRotation = transform.localRotation;
        var objectName = gameObject.name.ToLowerInvariant();\n        isDoor = objectName.Contains("door");\n        isGate = objectName.Contains("gate");
    }

    public void Toggle()
    {
        active = !active;
        if (isDoor) transform.localRotation = originalRotation * Quaternion.Euler(0f, active ? 90f : 0f, 0f);\n        if (isGate) transform.localRotation = originalRotation * Quaternion.Euler(active ? 90f : 0f, 0f, 0f);
        if (targetRenderer) targetRenderer.material.color = active ? new Color(0.25f, 0.65f, 0.75f) : originalColor;
    }

    private void OnGUI()
    {
        var cam = Camera.main;
        if (!cam) return;
        var ray = new Ray(cam.transform.position, cam.transform.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, 3.5f) || hit.transform != transform) return;
        if (GUI.Button(new Rect(Screen.width * 0.72f, Screen.height * 0.70f, Screen.width * 0.22f, 64), "تعامل"))
            Toggle();
    }
}
