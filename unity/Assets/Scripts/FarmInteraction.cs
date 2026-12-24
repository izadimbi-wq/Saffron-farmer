using UnityEngine;

public class FarmInteraction : MonoBehaviour
{
    private bool active;
    private Renderer targetRenderer;
    private Color originalColor;

    private void Awake()
    {
        targetRenderer = GetComponent<Renderer>();
        if (targetRenderer) originalColor = targetRenderer.material.color;
    }

    public void Toggle()
    {
        active = !active;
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
