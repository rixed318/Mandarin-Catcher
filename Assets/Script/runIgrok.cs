using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public class runIgrok : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float fallbackMoveSpeed = 5f;
    [SerializeField] private float jumpForce = 7f;

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 15.5f;
    [SerializeField] private float dashDuration = 0.16f;
    [SerializeField] private float dashCooldown = 1.3f;

    [Header("Jump Settings")]
    [SerializeField] private int extraAirJumps = 1;
    [SerializeField] private float coyoteTime = 0.16f;
    [SerializeField] private float jumpBufferTime = 0.12f;

    [Header("Ground Check")]
    [SerializeField] private float groundCheckDistance = 0.16f;

    [Header("Stone Stun")]
    [SerializeField] private float stoneStunDuration = 0.65f;

    private Rigidbody2D _rb;
    private SpriteRenderer _sr;
    private Animator _animator;
    private BoxCollider2D _collider;
    private LevelIntroUI _introUI;

    private Vector3 baseScale;
    private float horizontalInput;
    private float coyoteCounter;
    private float jumpBufferCounter;

    private int airJumpsLeft;
    private bool isGrounded;
    private bool wasGrounded;

    private bool isDashing;
    private float dashTimer;
    private float dashCooldownTimer;
    private float dashDirection = 1f;
    private float facingDirection = 1f;

    private float stunTimer;

    public bool IsDashReady => dashCooldownTimer <= 0f && !isDashing;
    public float DashCooldownProgress => dashCooldown <= 0.01f ? 1f : 1f - Mathf.Clamp01(dashCooldownTimer / dashCooldown);

    private float CurrentMoveSpeed
    {
        get
        {
            if (GameManager2D.Instance != null)
                return GameManager2D.Instance.PlayerSpeed;

            return fallbackMoveSpeed;
        }
    }

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _sr = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _collider = GetComponent<BoxCollider2D>();
        baseScale = transform.localScale;
    }

    private void Start()
    {
        _introUI = FindAnyObjectByType<LevelIntroUI>();
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (_introUI != null && _introUI.IsIntroOpen)
            return;

        if (GameManager2D.Instance != null && GameManager2D.Instance.IsPaused)
            return;

        if (GameManager2D.Instance != null && GameManager2D.Instance.IsGameOver)
        {
            horizontalInput = 0f;
            return;
        }

        if (dashCooldownTimer > 0f)
            dashCooldownTimer -= Time.deltaTime;

        if (stunTimer > 0f)
        {
            stunTimer -= Time.deltaTime;
            float blink = Mathf.PingPong(Time.time * 18f, 1f) > 0.5f ? 0.45f : 1f;
            SetSpriteAlpha(blink);

            if (stunTimer <= 0f)
                SetSpriteAlpha(1f);

            horizontalInput = 0f;
            return;
        }

        if (isDashing)
        {
            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0f)
                isDashing = false;
        }

        UpdateGroundState();
        ReadMovementInput();
        ReadJumpInput();
        ReadDashInput();
        TryUseJumpBuffer();

        // Плавное возвращение масштаба после squash & stretch
        transform.localScale = Vector3.Lerp(transform.localScale, baseScale, Time.deltaTime * 14f);
    }

    private void FixedUpdate()
    {
        if (_introUI != null && _introUI.IsIntroOpen)
            return;

        if (GameManager2D.Instance != null && (GameManager2D.Instance.IsGameOver || GameManager2D.Instance.IsPaused))
        {
            _rb.linearVelocity = new Vector2(0f, _rb.linearVelocity.y);
            SetAnimation(false);
            return;
        }

        if (stunTimer > 0f)
        {
            _rb.linearVelocity = new Vector2(Mathf.Lerp(_rb.linearVelocity.x, 0f, Time.fixedDeltaTime * 8f), _rb.linearVelocity.y);
            SetAnimation(false);
            return;
        }

        if (isDashing)
        {
            _rb.linearVelocity = new Vector2(dashDirection * dashSpeed, 0f);
            SetAnimation(true);
            return;
        }

        _rb.linearVelocity = new Vector2(horizontalInput * CurrentMoveSpeed, _rb.linearVelocity.y);

        if (horizontalInput < 0f)
        {
            _sr.flipX = true;
            facingDirection = -1f;
        }
        else if (horizontalInput > 0f)
        {
            _sr.flipX = false;
            facingDirection = 1f;
        }

        SetAnimation(Mathf.Abs(horizontalInput) > 0.01f);
    }

    private void UpdateGroundState()
    {
        wasGrounded = isGrounded;
        isGrounded = CheckGrounded();

        if (!wasGrounded && isGrounded)
        {
            // Лёгкий squash при приземлении
            transform.localScale = new Vector3(baseScale.x * 1.14f, baseScale.y * 0.86f, baseScale.z);
        }

        if (isGrounded)
        {
            coyoteCounter = coyoteTime;
            airJumpsLeft = extraAirJumps;
        }
        else
        {
            coyoteCounter -= Time.deltaTime;
        }

        if (jumpBufferCounter > 0f)
            jumpBufferCounter -= Time.deltaTime;
    }

    private void ReadMovementInput()
    {
        horizontalInput = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            horizontalInput = -1f;

        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            horizontalInput = 1f;
    }

    private void ReadJumpInput()
    {
        bool jumpPressed =
            Keyboard.current.spaceKey.wasPressedThisFrame ||
            Keyboard.current.wKey.wasPressedThisFrame ||
            Keyboard.current.upArrowKey.wasPressedThisFrame;

        if (jumpPressed)
            jumpBufferCounter = jumpBufferTime;
    }

    private void ReadDashInput()
    {
        if (isDashing || dashCooldownTimer > 0f)
            return;

        bool dashPressed =
            Keyboard.current.leftShiftKey.wasPressedThisFrame ||
            Keyboard.current.rightShiftKey.wasPressedThisFrame ||
            Keyboard.current.kKey.wasPressedThisFrame;

        if (!dashPressed)
            return;

        dashDirection = Mathf.Abs(horizontalInput) > 0.01f ? Mathf.Sign(horizontalInput) : facingDirection;
        isDashing = true;
        dashTimer = dashDuration;
        dashCooldownTimer = dashCooldown;

        transform.localScale = new Vector3(baseScale.x * 1.22f, baseScale.y * 0.82f, baseScale.z);

        if (GameManager2D.Instance != null)
        {
            GameManager2D.Instance.PlayDashSound();
            GameManager2D.Instance.SpawnParticles(transform.position, new Color(1f, 0.85f, 0.45f, 0.9f), 8);
        }
    }

    private void TryUseJumpBuffer()
    {
        if (jumpBufferCounter <= 0f)
            return;

        if (coyoteCounter > 0f)
        {
            Jump();
            coyoteCounter = 0f;
            jumpBufferCounter = 0f;
            return;
        }

        if (airJumpsLeft > 0)
        {
            airJumpsLeft--;
            Jump();
            jumpBufferCounter = 0f;
        }
    }

    private void Jump()
    {
        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpForce);
        transform.localScale = new Vector3(baseScale.x * 0.86f, baseScale.y * 1.16f, baseScale.z);

        if (GameManager2D.Instance != null)
        {
            GameManager2D.Instance.PlayJumpSound();
            GameManager2D.Instance.SpawnParticles(transform.position + Vector3.down * 0.35f, new Color(0.95f, 0.92f, 0.85f, 0.7f), 5);
        }
    }

    private bool CheckGrounded()
    {
        Bounds bounds = _collider.bounds;

        Vector2 checkCenter = new Vector2(
            bounds.center.x,
            bounds.min.y - groundCheckDistance * 0.5f
        );

        Vector2 checkSize = new Vector2(
            bounds.size.x * 0.75f,
            groundCheckDistance
        );

        Collider2D[] hits = Physics2D.OverlapBoxAll(checkCenter, checkSize, 0f);

        foreach (Collider2D hit in hits)
        {
            if (hit == _collider)
                continue;

            if (hit.CompareTag("Finish"))
                return true;
        }

        return false;
    }

    private void SetAnimation(bool isMoving)
    {
        if (_animator == null)
            return;

        _animator.speed = isMoving ? 1f : 0f;
    }

    private void SetSpriteAlpha(float alpha)
    {
        if (_sr == null)
            return;

        Color c = _sr.color;
        c.a = alpha;
        _sr.color = c;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Stone") && stunTimer <= 0f)
        {
            stunTimer = stoneStunDuration;
            isDashing = false;

            float pushDir = transform.position.x >= collision.transform.position.x ? 1f : -1f;
            _rb.linearVelocity = new Vector2(pushDir * 4.5f, 3.5f);

            if (GameManager2D.Instance != null)
            {
                GameManager2D.Instance.PlayStoneHitSound();
                GameManager2D.Instance.TriggerCameraShake(0.18f, 0.12f);
            }
        }
    }

    public void ResumeAfterStone()
    {
        stunTimer = 0f;
        SetSpriteAlpha(1f);
    }
}
