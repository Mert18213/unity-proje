using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CubeSmartMovement : MonoBehaviour
{
    public float speed = 5f;
    public float mouseSensitivity = 200f;
    public Transform playerCamera; // Kamerayı buraya atayacağız (Inspector'dan)

    private Rigidbody rb;
    private Vector3 moveInput;
    private Vector3 surfaceNormal = Vector3.up;

    private float rotationY = 0f; // Sağ-sol dönüş
    private float rotationX = 0f; // Yukarı-aşağı bakış

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // 🔒 Oyun durakladıysa hiçbir şey yapma
        if (Time.timeScale == 0f)
            return;

        // --- Mevcut kodların burada devam edecek ---
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        rotationY += mouseX;
        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -90f, 90f);
        transform.rotation = Quaternion.Euler(0f, rotationY, 0f);

        if (playerCamera != null)
            playerCamera.localRotation = Quaternion.Euler(rotationX, 0f, 0f);

        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");
        moveInput = (transform.right * moveX + transform.forward * moveZ).normalized;
    }


    void FixedUpdate()
    {
        Vector3 moveDir = Vector3.ProjectOnPlane(moveInput, surfaceNormal).normalized;
        rb.velocity = moveDir * speed;
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.contacts.Length > 0)
        {
            Vector3 normal = collision.contacts[0].normal;

            // sadece zemine yakın açıdaysa surfaceNormal'ı güncelle
            if (Vector3.Angle(normal, Vector3.up) < 45f)
                surfaceNormal = normal;
        }
    }


    private void OnCollisionExit(Collision collision)
    {
        surfaceNormal = Vector3.up;
    }
}
