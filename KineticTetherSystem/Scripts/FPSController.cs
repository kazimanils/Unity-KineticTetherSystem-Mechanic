using UnityEngine;

public class FPSController : MonoBehaviour
{
    [Header("Ayarlar")]
    public float moveSpeed = 6f;
    public float mouseSensitivity = 2f;

    [Header("Referans")]
    public Transform playerCamera;

    private float verticalRotation = 0f;
    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        // Fare imlecini oyun ekranýna kilitle ve gizle (Gerçek FPS hissiyatý)
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // 1. ETRAFA BAKMA (Farenin hareketi)
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Saða Sola Dönüþ (Bütün bedeni döndürür)
        transform.Rotate(0, mouseX, 0);

        // Yukarý Aþaðý Bakýþ (Sadece kamerayý döndürür, kýsýtlamalý)
        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -90f, 90f); // Kafamýzý arkaya kýrmamak için
        playerCamera.localRotation = Quaternion.Euler(verticalRotation, 0, 0);

        // 2. YÜRÜME (WASD Tuþlarý)
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = transform.right * moveX + transform.forward * moveZ;

        // Yerçekimi (Havada kalmamak için)
        move.y -= 9.81f * Time.deltaTime;

        // Karakteri hareket ettir
        controller.Move(move * moveSpeed * Time.deltaTime);

        // ESC'ye basýnca fareyi serbest býrak
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}