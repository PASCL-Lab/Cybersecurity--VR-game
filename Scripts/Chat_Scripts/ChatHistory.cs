using UnityEngine;
using System.Collections.Generic;

public class ChatHistory
{
    private readonly List<ChatMessage> _messages = new List<ChatMessage>();

    public void AddSystem(string prompt)
    {
        _messages.Add(new ChatMessage("system", prompt));
    }

    public void AddUser(string text)
    {
        _messages.Add(new ChatMessage("user", text));
    }

    public void AddAssistant(string text)
    {
        _messages.Add(new ChatMessage("assistant", text));
    }

    public ChatMessage[] GetHistory()
    {
        return _messages.ToArray();
    }

    public void PrintHistory()
    {
        ChatMessage[] history = GetHistory();
        Debug.Log($"History has {history.Length} messages:");

        foreach (var msg in history)
        {
            Debug.Log($"Role: {msg.role}, Content: {msg.content}");
        }
    }
}
