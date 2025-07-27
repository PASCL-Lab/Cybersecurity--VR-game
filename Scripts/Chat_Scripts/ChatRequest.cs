using UnityEngine;
using System;

[Serializable]
public class ChatRequest
{
    public string model = "gpt-4.1";
    public ChatMessage[] messages;

    public ChatRequest(ChatMessage[] messages)
    {
        this.messages = messages;
    }
}
