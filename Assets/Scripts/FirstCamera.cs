using UnityEngine;
using UnityEngine.InputSystem;

public class FirstCamera : MonoBehaviour
{
    [Header("References")]
    public Transform cameraTransform;

    [Header("Settings")]
    public float sensitivity = 0.15f;

    private Vector2 lookInput;
    private float xRotation;

    public void OnLook(InputValue value)
    {
        lookInput = value.Get<Vector2>();
        Debug.Log("LOOK CALLED : " + lookInput);
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Mouse Input
        float mouseX = lookInput.x * sensitivity * Time.deltaTime;
        float mouseY = lookInput.y * sensitivity * Time.deltaTime;

        // Vertical Rotation (Camera)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -85f, 85f);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Horizontal Rotation (Player)
        transform.Rotate(Vector3.up * mouseX);
    }
}