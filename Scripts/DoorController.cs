using UnityEngine;

public class DoorController : MonoBehaviour, IInteractable
{
    public float openAngle = 90f;
    public float smoothSpeed = 2f;

    private bool isOpen = false;
    private Quaternion closedRot;
    private Quaternion openRot;

    void Start()
    {
        closedRot = transform.localRotation;
        openRot   = Quaternion.Euler(0, openAngle, 0) * closedRot;
    }

    void Update()
    {
        // 持续平滑过渡到目标角度
        Quaternion target = isOpen ? openRot : closedRot;
        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            target,
            Time.deltaTime * smoothSpeed
        );
    }

    // IInteractable 接口方法
    public void Interact()
    {
        isOpen = !isOpen;
    }
}
