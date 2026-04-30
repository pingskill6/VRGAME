using UnityEngine;

public class RailcarTeleportManager : MonoBehaviour
{
    public Transform xrOrigin;
    public Transform frontPoint;
    public Transform sidePoint;
    public Transform topPoint;

    public void MoveToFront()
    {
        MovePlayer(frontPoint);
    }

    public void MoveToSide()
    {
        MovePlayer(sidePoint);
    }

    public void MoveToTop()
    {
        MovePlayer(topPoint);
    }

    private void MovePlayer(Transform target)
    {
        if (xrOrigin == null || target == null)
        {
            Debug.LogWarning("Teleport references missing!");
            return;
        }

        xrOrigin.position = target.position;
        xrOrigin.rotation = target.rotation;

        Debug.Log("Teleported to: " + target.name);
    }
}