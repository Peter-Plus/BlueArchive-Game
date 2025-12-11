using UnityEngine;

public class CameraFreeLook : MonoBehaviour
{
    public float moveSpeed = 5f;        // 移动速度
    public float mouseSensitivity = 2f; // 鼠标灵敏度

    private float rotationX = 0f;
    private float rotationY = 0f;

    void Start()
    {
        // 隐藏光标并锁定在屏幕中心
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // ===== 鼠标旋转 =====
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        rotationY += mouseX;
        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -80f, 80f); // 限制上下视角

        transform.rotation = Quaternion.Euler(rotationX, rotationY, 0f);

        // ===== WASD 移动 =====
        float h = Input.GetAxis("Horizontal"); // A D
        float v = Input.GetAxis("Vertical");   // W S

        Vector3 moveDir = (transform.forward * v + transform.right * h).normalized;
        transform.position += moveDir * moveSpeed * Time.deltaTime;

        // 按 ESC 解锁鼠标
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
