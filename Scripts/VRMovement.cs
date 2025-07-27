using UnityEngine;
using UnityEngine.XR;

[RequireComponent(typeof(CharacterController))]
public class VRMovement : MonoBehaviour
{
    [Header("摇杆来源")]
    public XRNode moveSource     = XRNode.RightHand;
    public XRNode turnSource     = XRNode.LeftHand;

    [Header("参数")]
    public float moveSpeed       = 4f;   // 行走速度 (m/s)
    public float turnSpeed       = 45f;  // 转身速度 (°/秒)
    public float gravity         = -9.81f;

    private CharacterController _controller;
    private Transform           _headTransform;

    private InputDevice         _moveDevice;
    private InputDevice         _turnDevice;
    private Vector2             _moveAxis;
    private Vector2             _turnAxis;
    private float               _verticalVel = 0f;

    void Start()
    {
        _controller    = GetComponent<CharacterController>();
        _headTransform = Camera.main.transform;
    }

    void Update()
    {
        // ——1. 保证设备有效
        if (!_moveDevice.isValid)
            _moveDevice = InputDevices.GetDeviceAtXRNode(moveSource);
        if (!_turnDevice.isValid)
            _turnDevice = InputDevices.GetDeviceAtXRNode(turnSource);

        // ——2. 读取摇杆
        _moveDevice.TryGetFeatureValue(CommonUsages.primary2DAxis, out _moveAxis);
        _turnDevice.TryGetFeatureValue(CommonUsages.primary2DAxis, out _turnAxis);

        // ——3. 转身（绕 Y 轴）
        float turnAmount = _turnAxis.x * turnSpeed * Time.deltaTime;
        transform.Rotate(0f, turnAmount, 0f);

        // ——4. 计算平面移动方向
        Vector3 forward = _headTransform.forward;
        Vector3 right   = _headTransform.right;
        forward.y = 0; right.y = 0;
        forward.Normalize(); right.Normalize();

        Vector3 moveDir = forward * _moveAxis.y + right * _moveAxis.x;
        Vector3 horizontalMove = moveDir * moveSpeed;

        // ——5. 简单重力处理
        if (_controller.isGrounded && _verticalVel < 0)
            _verticalVel = -2f;  // 小负值让角色贴地
        _verticalVel += gravity * Time.deltaTime;
        Vector3 gravityMove = Vector3.up * _verticalVel;

        // ——6. 最终移动
        _controller.Move((horizontalMove + gravityMove) * Time.deltaTime);
    }
}
