using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.SceneManagement;

public class MovementController : MonoBehaviour
{
    #region Public Variables
    [Header("Movement")]
    public float speed;
    [Tooltip("How quickly the player reaches full speed / stops (units per second^2).")]
    public float acceleration = 60f;

    [Header("Jumping")]
    public float jumpVelocity;
    [Tooltip("Fraction of upward velocity kept when the jump key is released early.")]
    [Range(0f, 1f)] public float jumpCutMultiplier = 0.5f;
    [Tooltip("Extra jumps allowed while airborne (1 = double jump).")]
    public int airJumpsMax = 1;
    [Tooltip("Grace period after walking off a ledge during which a jump still counts as grounded.")]
    public float coyoteTime = 0.12f;
    [Tooltip("How early a jump press is remembered before landing.")]
    public float jumpBufferTime = 0.1f;

    [Header("Dashing")]
    public float dashDistance;
    public float dashDuration = 0.15f;
    public float dashCooldown = 0.6f;

    [Header("Wall Interaction")]
    public Transform frontCheck;
    public float wallSlidingSpeed;
    public Vector2 frontCheckSize;
    [Tooltip("Horizontal velocity applied away from the wall when wall jumping.")]
    public float wallJumpPushVelocity = 8f;

    [Header("Lives")]
    public int lives = 3;

    #endregion

    #region Private Variables
    private float m_MoveX;
    private int m_FacingDirection = 1;
    private int m_AirJumpCount;
    private bool m_WallSliding;
    private float m_CoyoteTimer;
    private float m_JumpBufferTimer;
    private bool m_IsDashing;
    private float m_DashTimer;
    private float m_DashCooldownTimer;
    private float m_DefaultGravityScale;
    private Vector3 m_RespawnPosition;
    private SpriteRenderer mySpriteRenderer;
    [FormerlySerializedAs("boxCollider2D")]
    [Header("Private Fields")]
    [SerializeField] private BoxCollider2D playerBoxCollider2D;
    [SerializeField] private Rigidbody2D playerRigidbody;
    [SerializeField] private LayerMask platformsLayerMask;

    #endregion

    #region Unity Event Functions

    private void Awake()
    {
        mySpriteRenderer = GetComponent<SpriteRenderer>();
        m_DefaultGravityScale = playerRigidbody.gravityScale;
        m_RespawnPosition = transform.position;
    }

    private void Update()
    {
        ReadInput();
    }

    private void FixedUpdate()
    {
        TickTimers();
        UpdateGroundedState();

        if (m_IsDashing)
        {
            DashMovement();
            return;
        }

        HorizontalMovement();
        WallCheck();
        TryConsumeJump();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("FallDetector"))
        {
            Respawn();
        }
    }

    #endregion

    #region Private Functions

    private void ReadInput()
    {
        m_MoveX = 0;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            m_MoveX = -1;
            FaceDirection(-1);
        }

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            m_MoveX = 1;
            FaceDirection(1);
        }

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            m_JumpBufferTimer = jumpBufferTime;
        }

        // Variable jump height: releasing the key early cuts the jump short.
        if ((Input.GetKeyUp(KeyCode.Space) || Input.GetKeyUp(KeyCode.UpArrow)) &&
            playerRigidbody.linearVelocity.y > 0f && !m_IsDashing)
        {
            var velocity = playerRigidbody.linearVelocity;
            playerRigidbody.linearVelocity = new Vector2(velocity.x, velocity.y * jumpCutMultiplier);
        }

        if (Input.GetKeyDown(KeyCode.LeftShift) && !m_IsDashing && m_DashCooldownTimer <= 0f)
        {
            StartDash();
        }
    }

    private void TickTimers()
    {
        if (m_JumpBufferTimer > 0f) m_JumpBufferTimer -= Time.fixedDeltaTime;
        if (m_DashCooldownTimer > 0f) m_DashCooldownTimer -= Time.fixedDeltaTime;
    }

    private void UpdateGroundedState()
    {
        if (IsGrounded())
        {
            m_CoyoteTimer = coyoteTime;
            m_AirJumpCount = 0;
            m_WallSliding = false;
        }
        else if (m_CoyoteTimer > 0f)
        {
            m_CoyoteTimer -= Time.fixedDeltaTime;
        }
    }

    private void HorizontalMovement()
    {
        var velocity = playerRigidbody.linearVelocity;
        var targetX = m_MoveX * speed;
        velocity.x = Mathf.MoveTowards(velocity.x, targetX, acceleration * Time.fixedDeltaTime);
        playerRigidbody.linearVelocity = velocity;
    }

    private void StartDash()
    {
        m_IsDashing = true;
        m_DashTimer = dashDuration;
        m_DashCooldownTimer = dashCooldown;
        playerRigidbody.gravityScale = 0f;
    }

    private void DashMovement()
    {
        var dashSpeed = dashDuration > 0f ? dashDistance / dashDuration : 0f;
        playerRigidbody.linearVelocity = new Vector2(m_FacingDirection * dashSpeed, 0f);

        m_DashTimer -= Time.fixedDeltaTime;
        if (m_DashTimer <= 0f)
        {
            EndDash();
        }
    }

    private void EndDash()
    {
        if (!m_IsDashing) return;
        m_IsDashing = false;
        playerRigidbody.gravityScale = m_DefaultGravityScale;
        var velocity = playerRigidbody.linearVelocity;
        playerRigidbody.linearVelocity = new Vector2(m_MoveX * speed, velocity.y);
    }

    private void TryConsumeJump()
    {
        if (m_JumpBufferTimer <= 0f) return;

        if (m_WallSliding)
        {
            // Wall jump: kick away from the wall.
            playerRigidbody.linearVelocity = new Vector2(-m_FacingDirection * wallJumpPushVelocity, jumpVelocity);
            m_JumpBufferTimer = 0f;
            m_AirJumpCount = 0;
        }
        else if (m_CoyoteTimer > 0f)
        {
            Jump();
            m_JumpBufferTimer = 0f;
            m_CoyoteTimer = 0f;
        }
        else if (m_AirJumpCount < airJumpsMax)
        {
            Jump();
            m_AirJumpCount++;
            m_JumpBufferTimer = 0f;
        }
    }

    private void Jump()
    {
        var velocity = playerRigidbody.linearVelocity;
        playerRigidbody.linearVelocity = new Vector2(velocity.x, jumpVelocity);
    }

    private bool IsGrounded()
    {
        var bounds = playerBoxCollider2D.bounds;
        var raycastHit2D = Physics2D.BoxCast(bounds.center, bounds.size, 0f, Vector2.down, 0.1f, platformsLayerMask);
        return raycastHit2D.collider != null;
    }

    private void FaceDirection(int direction)
    {
        m_FacingDirection = direction;
        mySpriteRenderer.flipX = direction == -1;
        var position = frontCheck.localPosition;
        position = new Vector2(0.55f * direction, position.y);
        frontCheck.localPosition = position;
    }

    private void WallCheck()
    {
        var isTouchingFront = Physics2D.OverlapBox(frontCheck.position, frontCheckSize, 0f, platformsLayerMask);
        m_WallSliding = !IsGrounded() && isTouchingFront && m_MoveX != 0;

        if (!m_WallSliding) return;
        var velocity = playerRigidbody.linearVelocity;
        playerRigidbody.linearVelocity = new Vector2(velocity.x, Mathf.Clamp(velocity.y, -wallSlidingSpeed, float.MaxValue));
    }

    private void OnDrawGizmosSelected()
    {
        if (frontCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawCube(frontCheck.position, frontCheckSize);
    }

    #endregion

    #region Public Functions

    public void Respawn()
    {
        lives--;
        if (lives <= 0)
        {
            SceneManager.LoadScene("Lost");
            return;
        }

        EndDash();
        playerRigidbody.linearVelocity = Vector2.zero;
        transform.position = m_RespawnPosition;
    }

    public void SetCheckpoint(Vector3 position)
    {
        m_RespawnPosition = position;
    }

    #endregion
}
