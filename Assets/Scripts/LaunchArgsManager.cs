using System;
using UnityEngine;

public class LaunchArgsManager : MonoBehaviour
{
    public static string JwtToken;
    public static string SessionToken;
    public static string ModuleId;

    [Header("Editor Test Values")]
    public bool useEditorTestValues = true;
    public string editorJwtToken = "";
    public string editorSessionToken = "";
    public string editorModuleId = "";

    void Awake()
    {
#if UNITY_EDITOR
        if (useEditorTestValues)
        {
            JwtToken = editorJwtToken;
            SessionToken = editorSessionToken;
            ModuleId = editorModuleId;

            Debug.Log("Using editor test values");
            Debug.Log("JWT: " + JwtToken);
            Debug.Log("Session Token: " + SessionToken);
            Debug.Log("Module: " + ModuleId);
            return;
        }
#endif

        string[] args = Environment.GetCommandLineArgs();

        foreach (string arg in args)
        {
            if (arg.StartsWith("--token="))
                JwtToken = arg.Substring("--token=".Length);

            else if (arg.StartsWith("--session="))
                SessionToken = arg.Substring("--session=".Length);

            else if (arg.StartsWith("--module_id="))
                ModuleId = arg.Substring("--module_id=".Length);
        }

        Debug.Log("JWT: " + JwtToken);
        Debug.Log("Session Token: " + SessionToken);
        Debug.Log("Module: " + ModuleId);
    }
}