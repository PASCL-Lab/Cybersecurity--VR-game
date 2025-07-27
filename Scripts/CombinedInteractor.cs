using UnityEngine;
using UnityEngine.XR;

public class CombinedInteractor : MonoBehaviour
{
    [Header("VR Interactor")]
    [Tooltip("XR Rig 里右手 Controller 的 Transform")]
    public Transform rightControllerTransform;
    [Tooltip("用于射线检测的 XRNode（默认为右手）")]
    public XRNode controllerNode = XRNode.RightHand;
    [Tooltip("VR 射线交互最大距离")]
    public float vrInteractRange = 5f;

    private InputDevice _controllerDevice;
    private bool _triggerPressedLastFrame = false;

    void Start()
    {
        _controllerDevice = InputDevices.GetDeviceAtXRNode(controllerNode);
        Debug.Log("[CombinedInteractor] Start(): controllerDevice valid? " + _controllerDevice.isValid);
    }

    void Update()
    {
        // 保证拿到有效设备
        if (!_controllerDevice.isValid)
        {
            _controllerDevice = InputDevices.GetDeviceAtXRNode(controllerNode);
        }

        Vector3 origin    = rightControllerTransform.position;
        Vector3 direction = rightControllerTransform.forward;
        Debug.DrawRay(origin, direction * vrInteractRange, Color.white);

        if (Physics.Raycast(origin, direction, out RaycastHit hitInfo, vrInteractRange))
        {
            // Debug.Log($"[CombinedInteractor] Ray hit: {hitInfo.collider.gameObject.name}");
            var interactable = hitInfo.collider.GetComponentInParent<IInteractable>();
            if (interactable != null)
            {
                // Debug.Log($"[CombinedInteractor] Found IInteractable on '{interactable}'");
                if (_controllerDevice.TryGetFeatureValue(CommonUsages.triggerButton, out bool pressed))
                {
                    // 一次性触发
                    if (pressed && !_triggerPressedLastFrame)
                    {
                        Debug.Log($"[CombinedInteractor] Trigger pressed → calling Interact() on {interactable}");
                        interactable.Interact();
                    }
                    _triggerPressedLastFrame = pressed;
                }
            }
        }
    }
}
