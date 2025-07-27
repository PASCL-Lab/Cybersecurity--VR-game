using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class PhoneInteractable : UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable
{
    // public void Interact()
    // {
    //     FindObjectOfType<ChatUIManager>().ShowCourse();
    // }

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);
        // 手柄自带射线点中了，打开聊天 UI
        ChatUIManager.Instance.ShowCourse();
    }
    
}
