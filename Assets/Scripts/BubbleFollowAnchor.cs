using UnityEngine;

public class BubbleFollowAnchor : MonoBehaviour
{
    public Transform bubblePanel;
    public Transform playerCamera;

    public float facePlayerSpeed = 10f;

    private Transform currentAnchor;

    public void MoveBubbleTo(Transform anchor)
    {
        if (bubblePanel == null || anchor == null)
        {
            Debug.LogWarning("Bubble panel or anchor missing.");
            return;
        }

        currentAnchor = anchor;

        bubblePanel.position = anchor.position;
        bubblePanel.rotation = anchor.rotation;
    }

    void LateUpdate()
    {
        if (bubblePanel == null || playerCamera == null) return;

        // Keep bubble locked to the selected anchor position.
        if (currentAnchor != null)
        {
            bubblePanel.position = currentAnchor.position;
        }

        // Rotate bubble to face the player.
        Vector3 direction = bubblePanel.position - playerCamera.position;
        direction.y = 0;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);

            bubblePanel.rotation = Quaternion.Slerp(
                bubblePanel.rotation,
                lookRotation,
                Time.deltaTime * facePlayerSpeed
            );
        }
    }
}