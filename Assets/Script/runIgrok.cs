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

    [Header("Jump Settings")]
    [SerializeField] private int extraAirJumps = 1;
    [SerializeField] private float coyoteTime = 0.16f;
    [SerializeField] private float jumpBufferTime = 0.12f;

    [Header("Ground Check")]
    [SerializeField] private float groundCheckDistance = 0.16f;

    private Rigidbody2D _rb;
    private SpriteRenderer _sr;
    private Animator _animator;
    private BoxCollider2D _collider;

    private float horizontalInput;
    private float coyoteCounter;
    private float jumpBufferCounter;

    private int airJumpsLeft;

    private bool isPausedByClick;
    private bool isGrounded;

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
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            if (GameManager2D.Instance != null)
                GameManager2D.Instance.RestartGame();
        }

        if (GameManager2D.Instance != null && GameManager2D.Instance.IsGameOver)
        {
            horizontalInput = 0f;
            return;
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            TryTogglePauseByMouseClick();

        UpdateGroundState();
        ReadMovementInput();
        ReadJumpInput();

        if (!isPausedByClick)
            TryUseJumpBuffer();
    }

    private void FixedUpdate()
    {
        if (GameManager2D.Instance != null && GameManager2D.Instance.IsGameOver)
        {
            _rb.linearVelocity = new Vector2(0f, _rb.linearVelocity.y);
            SetAnimation(false);
            return;
        }

        if (isPausedByClick)
        {
            _rb.linearVelocity = new Vector2(0f, _rb.linearVelocity.y);
            SetAnimation(false);
            return;
        }

        _rb.linearVelocity = new Vector2(horizontalInput * CurrentMoveSpeed, _rb.linearVelocity.y);

        if (horizontalInput < 0f)
            _sr.flipX = true;

        if (horizontalInput > 0f)
            _sr.flipX = false;

        SetAnimation(Mathf.Abs(horizontalInput) > 0.01f);
    }

    private void UpdateGroundState()
    {
        isGrounded = CheckGrounded();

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

        if (isPausedByClick)
            return;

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

        if (GameManager2D.Instance != null)
            GameManager2D.Instance.PlayJumpSound();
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

    private void TryTogglePauseByMouseClick()
    {
        Camera mainCamera = Camera.main;

        if (mainCamera == null)
            return;

        Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();

        Vector3 mouseWorldPosition = mainCamera.ScreenToWorldPoint(
            new Vector3(
                mouseScreenPosition.x,
                mouseScreenPosition.y,
                -mainCamera.transform.position.z
            )
        );

        Collider2D hit = Physics2D.OverlapPoint(mouseWorldPosition);

        if (hit != null && hit.transform == transform)
            isPausedByClick = !isPausedByClick;
    }

    private void SetAnimation(bool isMoving)
    {
        if (_animator == null)
            return;

        _animator.speed = isMoving ? 1f : 0f;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Stone"))
        {
            isPausedByClick = true;

            if (GameManager2D.Instance != null)
                GameManager2D.Instance.PlayStoneHitSound();
        }
    }

    public void ResumeAfterStone()
    {
        isPausedByClick = false;
    }
}