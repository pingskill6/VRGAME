using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class RailcarScenarioManager : MonoBehaviour
{
    [Header("Managers")]
    public APIManager apiManager;
    public RailcarTeleportManager teleportManager;
    public BubbleFollowAnchor bubbleMover;

    [Header("Bubble UI")]
    public TextMeshProUGUI bubbleText;

    [TextArea(3, 8)]
    public string[] stepMessages;

    [Header("Bubble Anchor Points")]
    public Transform frontBubbleAnchor;
    public Transform sideBubbleAnchor;
    public Transform topBubbleAnchor;

    [Header("Clickable / Glow Objects")]
    public GlowableItem[] stepItems;

    [Header("Input")]
    public InputActionReference confirmAction;

    [Header("Progress")]
    public int currentScenarioIndex = 0;

    private bool moduleCompleted = false;

    void OnEnable()
    {
        if (confirmAction != null)
        {
            confirmAction.action.Enable();
            confirmAction.action.performed += OnConfirmPressed;
        }
    }

    void OnDisable()
    {
        if (confirmAction != null)
        {
            confirmAction.action.performed -= OnConfirmPressed;
            confirmAction.action.Disable();
        }
    }

    void Start()
    {
        // Start at the front of the railcar for blue flag/derail + hand brake.
        if (teleportManager != null)
        {
            teleportManager.MoveToFront();
        }

        // Put bubble near front inspection area.
        if (bubbleMover != null && frontBubbleAnchor != null)
        {
            bubbleMover.MoveBubbleTo(frontBubbleAnchor);
        }

        ShowCurrentStep();
    }

    private void OnConfirmPressed(InputAction.CallbackContext context)
    {
        if (moduleCompleted) return;

        // Steps 0 and 2 require object interaction.
        if (CurrentStepRequiresObjectClick())
        {
            Debug.Log("This step requires clicking or grabbing the highlighted inspection object.");

            if (bubbleText != null && currentScenarioIndex < stepMessages.Length)
            {
                bubbleText.text = stepMessages[currentScenarioIndex] +
                                  "\n\nInteract with the highlighted object to continue.";
            }

            return;
        }

        CompleteStep(currentScenarioIndex);
    }

    public void CompleteStep(int stepIndex)
    {
        if (moduleCompleted)
        {
            Debug.Log("Railcar module already completed.");
            return;
        }

        if (stepIndex != currentScenarioIndex)
        {
            Debug.LogWarning(
                "Wrong inspection point selected. Expected step " +
                currentScenarioIndex + " but got step " + stepIndex
            );

            if (bubbleText != null && currentScenarioIndex < stepMessages.Length)
            {
                bubbleText.text = stepMessages[currentScenarioIndex] +
                                  "\n\nComplete the current highlighted step first.";
            }

            return;
        }

        Debug.Log("Railcar inspection step completed: " + currentScenarioIndex);

        // Send progress to backend.
        if (apiManager != null)
        {
            apiManager.SendStepCompleted(currentScenarioIndex, 0);
        }
        else
        {
            Debug.LogWarning("APIManager not assigned on RailcarScenarioManager.");
        }

        TurnOffCurrentGlow();

        // After step 1, teleport from front to side.
        // Step 0 = blue flag/derail
        // Step 1 = hand brake
        if (currentScenarioIndex == 1)
        {
            if (teleportManager != null)
            {
                teleportManager.MoveToSide();
            }

            if (bubbleMover != null && sideBubbleAnchor != null)
            {
                bubbleMover.MoveBubbleTo(sideBubbleAnchor);
            }
        }

        currentScenarioIndex++;

        if (currentScenarioIndex < stepMessages.Length)
        {
            ShowCurrentStep();
        }
        else
        {
            ShowCompletion();
        }
    }

    private bool CurrentStepRequiresObjectClick()
    {
        // Only blue flag/derail and defect card are object-interaction steps.
        return currentScenarioIndex == 0 || currentScenarioIndex == 2;
    }

    private void ShowCurrentStep()
    {
        if (stepMessages == null || stepMessages.Length == 0)
        {
            Debug.LogWarning("No railcar step messages assigned.");
            return;
        }

        if (currentScenarioIndex < 0 || currentScenarioIndex >= stepMessages.Length)
        {
            Debug.LogWarning("Current scenario index out of range: " + currentScenarioIndex);
            return;
        }

        TurnOffAllGlows();

        if (bubbleText != null)
        {
            bubbleText.text = stepMessages[currentScenarioIndex];

            if (CurrentStepRequiresObjectClick())
            {
                bubbleText.text += "\n\nInteract with the highlighted object to continue.";
            }
            else
            {
                bubbleText.text += "\n\nPress A to confirm and continue.";
            }
        }
        else
        {
            Debug.LogWarning("Bubble Text is not assigned.");
        }

        // Glow only object-interaction steps.
        if (CurrentStepRequiresObjectClick() &&
            stepItems != null &&
            currentScenarioIndex < stepItems.Length &&
            stepItems[currentScenarioIndex] != null)
        {
            stepItems[currentScenarioIndex].SetGlow(true);
        }
    }

    private void ShowCompletion()
    {
        moduleCompleted = true;
        TurnOffAllGlows();

        // Move player to top of railcar.
        if (teleportManager != null)
        {
            teleportManager.MoveToTop();
        }

        // Move bubble to top railcar area.
        if (bubbleMover != null && topBubbleAnchor != null)
        {
            bubbleMover.MoveBubbleTo(topBubbleAnchor);
        }

        if (bubbleText != null)
        {
            bubbleText.text =
                "Railcar Pre-Inspection Complete.\n\n" +
                "The next module will cover Pre-Shipment Inspection and Loading.";
        }

        Debug.Log("Railcar pre-inspection complete. Moved to top for next module preview.");
    }

    private void TurnOffCurrentGlow()
    {
        if (stepItems != null &&
            currentScenarioIndex < stepItems.Length &&
            stepItems[currentScenarioIndex] != null)
        {
            stepItems[currentScenarioIndex].SetGlow(false);
        }
    }

    private void TurnOffAllGlows()
    {
        if (stepItems == null) return;

        foreach (GlowableItem item in stepItems)
        {
            if (item != null)
            {
                item.SetGlow(false);
            }
        }
    }
}