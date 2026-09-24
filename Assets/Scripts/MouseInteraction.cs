using UnityEngine;
using UnityEngine.InputSystem;

public class RailcarMouseInteraction : MonoBehaviour
{
    public Camera playerCamera;
    public float interactDistance = 20f;

    void Update()
    {
        if (Mouse.current == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = playerCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

            if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
            {
                RailcarInspectionPoint inspection =
                    hit.collider.GetComponentInParent<RailcarInspectionPoint>();

                if (inspection != null)
                {
                    inspection.OnInspect();
                }
            }
        }
    }
}