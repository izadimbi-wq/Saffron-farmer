using UnityEngine;

public class FarmInteraction : MonoBehaviour
{
    private bool active;
    private Renderer targetRenderer;
    private Color originalColor;
    private Transform hingeRoot;
    private Quaternion closedRotation;
    private bool isDoor;
    private bool isGate;

    private void Awake()
    {
        targetRenderer = GetComponent<Renderer>();
        if (targetRenderer) originalColor = targetRenderer.material.color;

        var objectName = gameObject.name.ToLowerInvariant();
        isDoor = objectName.Contains("door");
        isGate = objectName.Contains("gate");

        if (isDoor || isGate)
        {
            // Create a real edge hinge instead of spinning the panel around its centre.
            Vector3 localHinge = isDoor
                ? new Vector3(0f, 0f, -transform.localScale.z * 0.5f)
                : new Vector3(-transform.localScale.x * 0.5f, 0f, 0f);
            Vector3 hingeWorldPosition = transform.TransformPoint(localHinge);
            Quaternion panelRotation = transform.rotation;

            var hinge = new GameObject(gameObject.name + " • hinge");
            hinge.transform.SetPositionAndRotation(hingeWorldPosition, panelRotation);
            transform.SetParent(hinge.transform, true);

            hingeRoot = hinge.transform;
            closedRotation = hingeRoot.rotation;
        }
    }

    public void Toggle()
    {
        active = !active;
        if (hingeRoot)
            hingeRoot.rotation = closedRotation * Quaternion.Euler(0f, active ? 90f : 0f, 0f);
        if (targetRenderer)
            targetRenderer.material.color = active ? new Color(0.25f, 0.65f, 0.75f) : originalColor;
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
