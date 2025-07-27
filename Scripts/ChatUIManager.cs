// ChatUIManager.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.IO;
using System;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine.XR.Interaction.Toolkit.Samples.SpatialKeyboard;

[DefaultExecutionOrder(-100)]
public class ChatUIManager : MonoBehaviour
{
    public static ChatUIManager Instance;

    [Header("Start UI")]
    public GameObject startPanel;
    public Button startButton;

    [Header("Chat UI References")]
    public GameObject courseCanvas;        // 整体课程 Canvas
    public GameObject introductionPanel;   // CoursePanel/ introduction
    public GameObject chatScreen;          // CoursePanel/ ChatScreen
    public Text bankText;
    public Transform messageContent;
    public GameObject chatMessagePrefab;
    public TMP_InputField inputField;
    public ScrollRect chatScrollRect;
    public Button sendButton;
    public Button exitButton;

    [Header("Summary UI")]
    public GameObject summaryPanel;        // SummaryPanel
    public TMP_Text summaryText;           // SummaryPanel/Summary

    [Header("Chat Service & History")]
    public ChatService chatService;
    private ChatHistory chatHistory;

    [Header("Spatial Keyboard (XR)")]
    public XRKeyboard spatialKeyboard;

    private int balance = 3;
    private bool gameStarted = false;
    private string gameID;
    private string csvFilePath;

    void Awake()
    {
        Instance = this;

        // 初始状态
        startPanel?.SetActive(true);
        courseCanvas?.SetActive(false);
        introductionPanel?.SetActive(false);
        chatScreen?.SetActive(false);
        summaryPanel?.SetActive(false);

        startButton?.onClick.AddListener(OnStartGameClicked);

        if (chatService == null)
            chatService = FindObjectOfType<ChatService>();
        if (spatialKeyboard == null)
            spatialKeyboard = FindObjectOfType<XRKeyboard>();

        csvFilePath = Path.Combine(Application.dataPath, "ChatLog.csv");
    }

    private void OnStartGameClicked()
    {
        gameID = Guid.NewGuid().ToString();
        gameStarted = true;
        startPanel?.SetActive(false);

        ShowCourse();
        InitializeCsv();
        InitializeChat();

        inputField.onSubmit.AddListener(OnSendClicked);
        sendButton.onClick.AddListener(() => OnSendClicked(inputField.text));
        exitButton.onClick.AddListener(HideCourse);
    }

    /// <summary>
    /// 打开课程主界面：显示 introduction + chatScreen，隐藏 summary
    /// </summary>
    public void ShowCourse()
    {
        summaryPanel?.SetActive(false);
        introductionPanel?.SetActive(true);
        chatScreen?.SetActive(true);
        courseCanvas?.SetActive(true);

        ClearMessages();
        UpdateBalance();
        spatialKeyboard?.Open(inputField, observeCharacterLimit: true);
    }

    private void InitializeChat()
    {
        chatHistory = new ChatHistory();
        chatHistory.AddSystem(PromptConfig.SystemPrompt);
        LogMessageToCsv("System", PromptConfig.SystemPrompt.Replace("\n", " "), 0);
        StartCoroutine(HandleReply(""));
    }

    public void HideCourse()
    {
        spatialKeyboard?.Close();
        courseCanvas?.SetActive(false);
        introductionPanel?.SetActive(false);
        chatScreen?.SetActive(false);
        summaryPanel?.SetActive(false);

        startPanel?.SetActive(true);
        gameStarted = false;

        inputField.onSubmit.RemoveAllListeners();
        sendButton.onClick.RemoveAllListeners();
        exitButton.onClick.RemoveAllListeners();
    }

    public void OnSendClicked(string userText)
    {
        if (!gameStarted || string.IsNullOrWhiteSpace(userText)) return;

        AddLocalMessage("You: " + userText);
        LogMessageToCsv("User", userText, 0);

        inputField.text = string.Empty;
        chatHistory.AddUser(userText);
        StartCoroutine(HandleReply(userText));
    }

    private IEnumerator HandleReply(string userText)
    {
        yield return StartCoroutine(chatService.SendChat(
            chatHistory,
            reply =>
            {
                chatHistory.AddAssistant(reply);

                const string marker = "Final Summary";
                int idx = reply.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
                if (idx >= 0)
                {
                    // 提取并显示 Summary
                    string summaryContent = reply.Substring(idx + marker.Length).Trim();
                    LogMessageToCsv("Stranger", summaryContent, 0);
                    ShowSummary(summaryContent);
                }
                else
                {
                    // 普通聊天展示
                    string displayReply = ExtractChatText(reply);
                    AddLocalMessage("Stranger: " + displayReply);

                    // 扣款逻辑
                    int deduction = 0;
                    var m = Regex.Match(reply, @"Deduction:\s*\$(\d+)");
                    if (m.Success && int.TryParse(m.Groups[1].Value, out var d))
                    {
                        deduction = d;
                        balance = Mathf.Max(0, balance - d);
                        UpdateBalance();
                    }
                    LogMessageToCsv("Stranger", displayReply, deduction);
                }

                chatHistory.PrintHistory();
            },
            error => AddLocalMessage("Error: " + error)
        ));
    }

    private string ExtractChatText(string reply)
    {
        int delim = reply.IndexOf("\n---");
        return delim >= 0
            ? reply.Substring(0, delim).TrimEnd()
            : reply.Trim();
    }

    private void ShowSummary(string content)
    {
        introductionPanel.SetActive(false);
        chatScreen.SetActive(false);
        spatialKeyboard.Close();

        summaryText.text = content;

        RectTransform rt = summaryPanel.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0, 0);
        rt.anchorMax = new Vector2(1, 1);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        summaryPanel.SetActive(true);
    }

    private void AddLocalMessage(string msg)
    {
        var go = Instantiate(chatMessagePrefab, messageContent, false);
        if (go.GetComponentInChildren<TMP_Text>() is TMP_Text tmp)
            tmp.text = msg;
        else if (go.GetComponentInChildren<Text>() is Text ugt)
            ugt.text = msg;
        else
            Debug.LogWarning("ChatMessage Prefab missing TMP_Text and Text");

        LayoutRebuilder.ForceRebuildLayoutImmediate(messageContent as RectTransform);
        chatScrollRect.verticalNormalizedPosition = 0f;
    }

    private void UpdateBalance()
    {
        bankText.text = $"Balance: ${balance}";
    }

    private void ClearMessages()
    {
        foreach (Transform t in messageContent)
            Destroy(t.gameObject);
    }

    private void InitializeCsv()
    {
        try
        {
            if (!File.Exists(csvFilePath))
                File.WriteAllText(csvFilePath, "Timestamp,GameID,Role,Message,Deduction\n", new UTF8Encoding(true));
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to initialize CSV: {e.Message}");
        }
    }

    private void LogMessageToCsv(string role, string message, int deduction)
    {
        try
        {
            string timestamp = DateTime.UtcNow.ToString("o");
            string escaped = message.Replace("\"", "\"\"");
            string line = $"{timestamp},{gameID},{role},\"{escaped}\",{deduction}\n";
            File.AppendAllText(csvFilePath, line, new UTF8Encoding(false));
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to write CSV: {e.Message}");
        }
    }
}
