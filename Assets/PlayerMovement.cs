using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Movement8Dir : MonoBehaviour
{
    // this is so we can edit the variables in the inspector
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 20f;
    [SerializeField] private float dashDuration = 1f;
    [SerializeField] private float dashCooldown = 2f;

    private Rigidbody2D _rb;
    private Vector2 _moveInput;

    private bool _isDashing = false;
    private bool _canDash = true;
    private Vector2 _dashDirection;
    private float _dashTimer = 0f;
    private float _cooldownTimer = 0f;

    // Initialize the Rigidbody2D component
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    // this gets called by our input system. It reads the name of the action on the input system. just place On followed by the name of the action
    public void OnMove(InputValue value)
    {
        _moveInput = value.Get<Vector2>();
    }

    public void OnDash(InputValue value)
    {
        if (value.isPressed && _canDash && _moveInput != Vector2.zero)
        {
            _isDashing = true;
            _canDash = false;
            _dashDirection = _moveInput.normalized;
            _dashTimer = dashDuration;
            _cooldownTimer = dashCooldown;
        }
    }

    private void FixedUpdate()
    {
        if (_isDashing)
        {
            _rb.linearVelocity = _dashDirection * dashSpeed;
            _dashTimer -= Time.fixedDeltaTime;

            if (_dashTimer <= 0f)
                _isDashing = false;
        }
        else
        {
            _rb.linearVelocity = _moveInput.normalized * moveSpeed;

            if (!_canDash)
            {
                _cooldownTimer -= Time.fixedDeltaTime;

                if (_cooldownTimer <= 0f)
                    _canDash = true;
            }
        }
    }
}