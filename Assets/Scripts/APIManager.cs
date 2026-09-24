using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

[System.Serializable]
public class ProgressPayload
{
    public int scenario_index;
    public string status;
    public int score_delta;
}

public class APIManager : MonoBehaviour
{
    [Header("Backend")]
    public string baseUrl = "http://127.0.0.1:8000";

    public void SendStepCompleted(int scenarioIndex, int scoreDelta = 0)
    {
        StartCoroutine(PostProgress(scenarioIndex, "completed", scoreDelta));
    }

    public void SendStepFailed(int scenarioIndex, int scoreDelta = 0)
    {
        StartCoroutine(PostProgress(scenarioIndex, "failed", scoreDelta));
    }

    private IEnumerator PostProgress(int scenarioIndex, string status, int scoreDelta)
    {
        if (string.IsNullOrEmpty(LaunchArgsManager.SessionToken))
        {
            Debug.LogError("SessionToken is missing. Cannot send progress.");
            yield break;
        }

        if (string.IsNullOrEmpty(LaunchArgsManager.JwtToken))
        {
            Debug.LogError("JwtToken is missing. Cannot send progress.");
            yield break;
        }

        string progressUrl = $"{baseUrl}/api/sessions/{LaunchArgsManager.SessionToken}/progress";

        ProgressPayload payload = new ProgressPayload
        {
            scenario_index = scenarioIndex,
            status = status,
            score_delta = scoreDelta
        };

        string json = JsonUtility.ToJson(payload);

        UnityWebRequest request = new UnityWebRequest(progressUrl, "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();

        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("Authorization", "Bearer " + LaunchArgsManager.JwtToken);

        Debug.Log("Sending progress to backend...");
        Debug.Log("POST URL: " + progressUrl);
        Debug.Log("POST Body: " + json);

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("Progress sent successfully.");
            Debug.Log("Response: " + request.downloadHandler.text);
        }
        else
        {
            Debug.LogError("Progress send failed.");
            Debug.LogError("Error: " + request.error);
            Debug.LogError("Response Code: " + request.responseCode);
            Debug.LogError("Response Body: " + request.downloadHandler.text);
        }
    }
}