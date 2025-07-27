using UnityEngine;
using System;

[Serializable]
public class ChatResponse
{
    public Choice[] choices;

    [Serializable]
    public class Choice { public Message message; }
    [Serializable]
    public class Message { public string content; }
}
