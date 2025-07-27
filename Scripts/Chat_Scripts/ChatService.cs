using UnityEngine;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class ChatService : MonoBehaviour
{
    public string openAiEndpoint = "https://api.openai.com/v1/chat/completions";
    public string apiKey;

    public IEnumerator SendChat(ChatHistory history, Action<string> onReply, Action<string> onError)
    {
        var req = new ChatRequest(history.GetHistory());
        string json = JsonUtility.ToJson(req);

        using var uwr = new UnityWebRequest(openAiEndpoint, "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);
        uwr.uploadHandler = new UploadHandlerRaw(bodyRaw);
        uwr.downloadHandler = new DownloadHandlerBuffer();
        uwr.SetRequestHeader("Content-Type", "application/json");
        uwr.SetRequestHeader("Authorization", $"Bearer {apiKey}");

        yield return uwr.SendWebRequest();

        if (uwr.result != UnityWebRequest.Result.Success)
        {
            onError?.Invoke(uwr.error);
        }
        else
        {
            var resp = JsonUtility.FromJson<ChatResponse>(uwr.downloadHandler.text);
            var reply = resp.choices[0].message.content.Trim();
            onReply?.Invoke(reply);
        }
    }
}