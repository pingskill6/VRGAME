using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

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

    [Header("Clickable Objects In Scenario Order")]
    public GameObject[] stepObjects;

    [Header("Glow Items In Scenario Order")]
    public GlowableItem[] stepGlowItems;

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
        currentScenarioIndex = LaunchArgsManager.ScenarioIndex;

        Debug.Log("Starting Railcar module at scenario index: " + currentScenarioIndex);

        HideCompletedInspectionObjects();

        if (stepMessages != null && currentScenarioIndex >= stepMessages.Length)
        {
            ShowCompletion();
            return;
        }

        PositionPlayerAndBubbleForCurrentStep();
        ShowCurrentStep();
    }

    private void OnConfirmPressed(InputAction.CallbackContext context)
    {
        if (moduleCompleted) return;

        if (CurrentStepRequiresObjectInteraction())
        {
            Debug.Log("This step requires interacting with the highlighted inspection object.");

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

        int indexToSend = currentScenarioIndex;

        Debug.Log("Railcar inspection step completed: " + indexToSend);

        if (apiManager != null)
        {
            apiManager.SendStepCompleted(indexToSend, 0);
        }
        else
        {
            Debug.LogWarning("APIManager not assigned on RailcarScenarioManager.");
        }

        HideInspectionObjectForStep(indexToSend);

        currentScenarioIndex++;

        if (currentScenarioIndex < stepMessages.Length)
        {
            PositionPlayerAndBubbleForCurrentStep();
            ShowCurrentStep();
        }
        else
        {
            ShowCompletion();
        }
    }

    private void PositionPlayerAndBubbleForCurrentStep()
    {
        if (currentScenarioIndex <= 1)
        {
            MoveToFrontArea();
        }
        else if (currentScenarioIndex < stepMessages.Length)
        {
            MoveToSideArea();
        }
    }
    void Update(){
    if (moduleCompleted)
        return;

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame){
            if (!CurrentStepRequiresObjectInteraction())
            {
            CompleteStep(currentScenarioIndex);
            }
        }
    }
    private void MoveToFrontArea()
    {
        if (teleportManager != null)
        {
            teleportManager.MoveToFront();
        }

        if (bubbleMover != null && frontBubbleAnchor != null)
        {
            bubbleMover.MoveBubbleTo(frontBubbleAnchor);
        }
    }

    private void MoveToSideArea()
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

    private void HideCompletedInspectionObjects()
    {
        for (int i = 0; i < currentScenarioIndex; i++)
        {
            HideInspectionObjectForStep(i);
        }
    }

    private void HideInspectionObjectForStep(int index)
    {
        if (!StepHasPhysicalObject(index)) return;

        if (stepObjects != null &&
            index >= 0 &&
            index < stepObjects.Length &&
            stepObjects[index] != null)
        {
            foreach (Renderer r in stepObjects[index].GetComponentsInChildren<Renderer>(true))
            {
                r.enabled = false;
            }

            foreach (Collider c in stepObjects[index].GetComponentsInChildren<Collider>(true))
            {
                c.enabled = false;
            }

            XRGrabInteractable grab = stepObjects[index].GetComponentInChildren<XRGrabInteractable>(true);
            if (grab != null)
            {
                grab.enabled = false;
            }

            XRSimpleInteractable simple = stepObjects[index].GetComponentInChildren<XRSimpleInteractable>(true);
            if (simple != null)
            {
                simple.enabled = false;
            }

            RailcarInspectionPoint point = stepObjects[index].GetComponentInChildren<RailcarInspectionPoint>(true);
            if (point != null)
            {
                point.SetInspected(true);
            }
        }

        if (stepGlowItems != null &&
            index >= 0 &&
            index < stepGlowItems.Length &&
            stepGlowItems[index] != null)
        {
            stepGlowItems[index].SetGlow(false);
        }
    }

    private void ShowInspectionObjectForStep(int index)
    {
        if (!StepHasPhysicalObject(index)) return;

        if (stepObjects != null &&
            index >= 0 &&
            index < stepObjects.Length &&
            stepObjects[index] != null)
        {
            stepObjects[index].SetActive(true);

            foreach (Renderer r in stepObjects[index].GetComponentsInChildren<Renderer>(true))
            {
                r.enabled = true;
            }

            foreach (Collider c in stepObjects[index].GetComponentsInChildren<Collider>(true))
            {
                c.enabled = true;
            }

            XRGrabInteractable grab = stepObjects[index].GetComponentInChildren<XRGrabInteractable>(true);
            if (grab != null)
            {
                grab.enabled = true;
            }

            XRSimpleInteractable simple = stepObjects[index].GetComponentInChildren<XRSimpleInteractable>(true);
            if (simple != null)
            {
                simple.enabled = true;
            }

            RailcarInspectionPoint point = stepObjects[index].GetComponentInChildren<RailcarInspectionPoint>(true);
            if (point != null)
            {
                point.SetInspected(false);
            }
        }
    }

    private bool StepHasPhysicalObject(int index)
    {
        // Step 0 = blue flag / derailment
        // Step 2 = defect card
        return index == 0 || index == 2;
    }

    private bool CurrentStepRequiresObjectInteraction()
    {
        return StepHasPhysicalObject(currentScenarioIndex);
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

        ShowInspectionObjectForStep(currentScenarioIndex);

        if (bubbleText != null)
        {
            bubbleText.text = stepMessages[currentScenarioIndex];

            if (CurrentStepRequiresObjectInteraction())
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

        if (CurrentStepRequiresObjectInteraction() &&
            stepGlowItems != null &&
            currentScenarioIndex < stepGlowItems.Length &&
            stepGlowItems[currentScenarioIndex] != null)
        {
            stepGlowItems[currentScenarioIndex].SetGlow(true);
        }
    }

    private void ShowCompletion()
    {
        moduleCompleted = true;
        TurnOffAllGlows();

        if (teleportManager != null)
        {
            teleportManager.MoveToTop();
        }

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

    private void TurnOffAllGlows()
    {
        if (stepGlowItems == null) return;

        foreach (GlowableItem item in stepGlowItems)
        {
            if (item != null)
            {
                item.SetGlow(false);
            }
        }
    }
}