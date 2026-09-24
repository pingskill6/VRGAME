using System;
using UnityEngine;

public class LaunchArgsManager : MonoBehaviour
{
    public static string JwtToken;
    public static string SessionToken;
    public static string ModuleId;
    public static int ScenarioIndex = 0;

    [Header("Editor Test Values")]
    public bool useEditorTestValues = true;
    public string editorJwtToken = "";
    public string editorSessionToken = "";
    public string editorModuleId = "";
    public int editorScenarioIndex = 0;

    void Awake()
    {
#if UNITY_EDITOR
        if (useEditorTestValues)
        {
            JwtToken = editorJwtToken;
            SessionToken = editorSessionToken;
            ModuleId = editorModuleId;
            ScenarioIndex = editorScenarioIndex;

            Debug.Log("Using editor test values.");
            Debug.Log("JWT: " + JwtToken);
            Debug.Log("Session Token: " + SessionToken);
            Debug.Log("Module ID: " + ModuleId);
            Debug.Log("Scenario Index: " + ScenarioIndex);
            return;
        }
#endif

        string[] args = Environment.GetCommandLineArgs();

        foreach (string arg in args)
        {
            if (arg.StartsWith("--token="))
            {
                JwtToken = arg.Substring("--token=".Length);
            }
            else if (arg.StartsWith("--session="))
            {
                SessionToken = arg.Substring("--session=".Length);
            }
            else if (arg.StartsWith("--module_id="))
            {
                ModuleId = arg.Substring("--module_id=".Length);
            }
            else if (arg.StartsWith("--scenario_index="))
            {
                string value = arg.Substring("--scenario_index=".Length);

                if (int.TryParse(value, out int parsed))
                {
                    ScenarioIndex = parsed;
                }
                else
                {
                    Debug.LogWarning("Could not parse scenario_index: " + value);
                    ScenarioIndex = 0;
                }
            }
        }

        Debug.Log("JWT: " + JwtToken);
        Debug.Log("Session Token: " + SessionToken);
        Debug.Log("Module ID: " + ModuleId);
        Debug.Log("Scenario Index: " + ScenarioIndex);
    }
}