using UnityEngine;
using UnityEngine.InputSystem;
 
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 3.5f;
    public float sprintSpeed = 6.5f;
    public float crouchSpeed = 1.8f;
    public float gravity = -18f;
 
    [Header("Mouse Look")]
    public float mouseSensitivity = 2.0f;
    public float verticalLookClamp = 80f;
 
    [Header("Crouch Settings")]
    public float crouchHeight = 1.0f;
    public float standHeight = 1.8f;
    public float crouchTransitionSpeed = 8f;
 
    [Header("References")]
    public Transform cameraHolder;
 
    private CharacterController _controller;
    private PlayerInputActions _input;
    private Vector2 _moveInput;
    private Vector2 _lookInput;
    private bool _isSprinting;
    private bool _isCrouching;
    private float _verticalVelocity;
    private float _verticalRotation;
    private float _targetHeight;
 
    public bool IsSprinting => _isSprinting;
    public bool IsCrouching => _isCrouching;
    public float CurrentSpeed { get; private set; }
 
    void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _input = new PlayerInputActions();
        _input.Player.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        _targetHeight = standHeight;
    }
 
    void Update()
    {
        _moveInput   = _input.Player.Move.ReadValue<Vector2>();
        _lookInput   = _input.Player.Look.ReadValue<Vector2>();
        _isSprinting = _input.Player.Sprint.IsPressed();
        _isCrouching = _input.Player.Crouch.IsPressed();
        HandleMouseLook();
        HandleMovement();
        HandleCrouch();
    }
 
    void HandleMouseLook()
    {
        float yaw = _lookInput.x * mouseSensitivity;
        transform.Rotate(Vector3.up, yaw);
        _verticalRotation -= _lookInput.y * mouseSensitivity;
        _verticalRotation = Mathf.Clamp(_verticalRotation,
            -verticalLookClamp, verticalLookClamp);
        cameraHolder.localRotation = Quaternion.Euler(_verticalRotation, 0f, 0f);
    }
 
    void HandleMovement()
    {
        float speed = _isCrouching ? crouchSpeed :
                      _isSprinting ? sprintSpeed :
                      walkSpeed;
        CurrentSpeed = speed;
        Vector3 move = transform.right   * _moveInput.x
                     + transform.forward * _moveInput.y;
        if (_controller.isGrounded && _verticalVelocity < 0f)
            _verticalVelocity = -2f;
        _verticalVelocity += gravity * Time.deltaTime;
        move.y = _verticalVelocity;
        _controller.Move(move * speed * Time.deltaTime);
    }
 
    void HandleCrouch()
    {
        _targetHeight = _isCrouching ? crouchHeight : standHeight;
        float newHeight = Mathf.Lerp(
            _controller.height, _targetHeight,
            Time.deltaTime * crouchTransitionSpeed);
        _controller.height = newHeight;
        _controller.center = new Vector3(0f, newHeight / 2f, 0f);
    }
 
    void OnDestroy() => _input.Player.Disable();
}
