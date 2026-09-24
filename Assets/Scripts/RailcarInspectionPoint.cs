using UnityEngine;

public class RailcarInspectionPoint : MonoBehaviour
{
    public RailcarScenarioManager scenarioManager;
    public int stepIndex;

    private bool hasBeenInspected = false;

    public void OnInspect()
    {
        if (hasBeenInspected)
        {
            Debug.Log("Inspection point already completed: " + stepIndex);
            return;
        }

        hasBeenInspected = true;

        Debug.Log("Inspected railcar point: " + stepIndex);

        if (scenarioManager != null)
        {
            scenarioManager.CompleteStep(stepIndex);
        }
        else
        {
            Debug.LogWarning("RailcarScenarioManager not assigned on " + gameObject.name);
        }
    }

    public void SetInspected(bool inspected)
    {
        hasBeenInspected = inspected;
    }
}