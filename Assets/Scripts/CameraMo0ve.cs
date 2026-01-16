using UnityEngine;

public class CameraMo0ve : MonoBehaviour
{
    [Header("Follow Player")]
    [SerializeField] private Transform playerTransform;   // сам объект (например, шарик)
    [SerializeField] private float camSens = 0.25f;
    [SerializeField] private float minVerticalAngle = -45f;
    [SerializeField] private float maxVerticalAngle = 75f;
    [SerializeField] private Vector3 cameraOffset = new Vector3(0, 2f, -5f);
    // смещение камеры относительно игрока (сзади и чуть выше)

    private float rotationX = 0f;
    private float rotationY = 0f;
    private Vector3 lastMouse;

    private void Start()
    {
        Vector3 angles = transform.eulerAngles;
        rotationX = angles.x;
        rotationY = angles.y;

        lastMouse = Input.mousePosition;
    }

    private void LateUpdate()
    {
        if (playerTransform == null) return;

        if (Input.GetMouseButton(1))
        {
            HandleMouseRotation();
        }
        else
        {
            lastMouse = Input.mousePosition;
        }

        // Поворот камеры
        Quaternion rotation = Quaternion.Euler(rotationX, rotationY, 0);

        // Позиция камеры вокруг игрока
        transform.position = playerTransform.position + rotation * cameraOffset;

        // Камера всегда смотрит на игрока
        transform.LookAt(playerTransform);
    }

    private void HandleMouseRotation()
    {
        Vector3 mouseDelta = Input.mousePosition - lastMouse;
        rotationY += mouseDelta.x * camSens;
        rotationX -= mouseDelta.y * camSens;
        rotationX = Mathf.Clamp(rotationX, minVerticalAngle, maxVerticalAngle);

        lastMouse = Input.mousePosition;
    }
}

