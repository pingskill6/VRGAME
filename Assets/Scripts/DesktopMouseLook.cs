using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

public class DesktopMouseLook : MonoBehaviour
{
    public float sensitivity = 0.15f;

    private float pitch = 0f;

    void Start()
    {
        if (!IsHeadsetActive())
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void Update()
    {
        // If VR headset is active, do not use mouse look
        if (IsHeadsetActive())
            return;

        if (Mouse.current == null)
            return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        float mouseX = mouseDelta.x * sensitivity;
        float mouseY = mouseDelta.y * sensitivity;

        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -80f, 80f);

        // Look up/down
        transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        // Turn left/right
        if (transform.parent != null)
        {
            transform.parent.Rotate(Vector3.up * mouseX);
        }
    }

    private bool IsHeadsetActive()
    {
        UnityEngine.XR.InputDevice headset =
            UnityEngine.XR.InputDevices.GetDeviceAtXRNode(
                UnityEngine.XR.XRNode.Head
            );

        return headset.isValid;
    }
}