using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonTouchController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4.2f;
    [SerializeField] private float lookSensitivity = 0.12f;
    private CharacterController controller;
    private Transform cameraPivot;
    private float pitch;
    private Vector2 moveStick;
    private int moveFinger = -1;
    private int lookFinger = -1;
    private Vector2 previousLook;

    public void SetCamera(Transform pivot) => cameraPivot = pivot;

    private void Awake() => controller = GetComponent<CharacterController>();

    private void Update()
    {
        Vector2 move = Vector2.zero;
#if UNITY_EDITOR || UNITY_STANDALONE
        move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#endif
        move += moveStick;
        move = Vector2.ClampMagnitude(move, 1f);
        Vector3 direction = transform.right * move.x + transform.forward * move.y;
        controller.SimpleMove(direction * moveSpeed);
        ReadTouch();
    }

    private void ReadTouch()
    {
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch t = Input.GetTouch(i);
            if (t.phase == TouchPhase.Began)
            {
                if (t.position.x < Screen.width * 0.48f && moveFinger == -1) moveFinger = t.fingerId;
                else if (t.position.x >= Screen.width * 0.48f && lookFinger == -1)
                {
                    lookFinger = t.fingerId;
                    previousLook = t.position;
                }
            }

            if (t.fingerId == moveFinger)
            {
                Vector2 center = new Vector2(Screen.width * 0.22f, Screen.height * 0.22f);
                moveStick = Vector2.ClampMagnitude((t.position - center) / (Screen.height * 0.13f), 1f);
                if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                {
                    moveFinger = -1;
                    moveStick = Vector2.zero;
                }
            }
            else if (t.fingerId == lookFinger)
            {
                if (t.phase == TouchPhase.Moved)
                {
                    Vector2 delta = t.position - previousLook;
                    transform.Rotate(0, delta.x * lookSensitivity, 0);
                    pitch = Mathf.Clamp(pitch - delta.y * lookSensitivity, -75f, 75f);
                    if (cameraPivot) cameraPivot.localRotation = Quaternion.Euler(pitch, 0, 0);
                }
                previousLook = t.position;
                if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) lookFinger = -1;
            }
        }
    }

    private void OnGUI()
    {
        if (Application.isMobilePlatform)
        {
            GUI.color = new Color(1, 1, 1, 0.45f);
            GUI.Box(new Rect(Screen.width * 0.06f, Screen.height * 0.78f, Screen.width * 0.32f, Screen.height * 0.17f), "حرکت");
            GUI.color = Color.white;
            GUI.Box(new Rect(Screen.width * 0.70f, Screen.height * 0.84f, Screen.width * 0.23f, Screen.height * 0.10f), "برای حرکت، چپ را بکشید");
            GUI.Label(new Rect(20, 20, Screen.width - 40, 45), "کشاورز زعفران‌کار | لمس سمت راست: نگاه، لمس سمت چپ: حرکت");
        }
    }
}
