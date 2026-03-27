using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float sprintMultiplier = 1.5f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float airControlMultiplier = 0.85f;

    [Header("State")]
    [SerializeField] private bool allowCrouch = true;

    [Header("Combat")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRadius = 0.9f;
    [SerializeField] private int attackDamage = 1;
    [SerializeField] private float attackCooldown = 0.35f;
    [SerializeField] private float comboResetDelay = 0.75f;
    [SerializeField] private float comboSecondRadius = 1f;
    [SerializeField] private float comboThirdRadius = 1.15f;
    [SerializeField] private int comboThirdDamage = 2;
    [SerializeField] private float comboSecondCooldown = 0.28f;
    [SerializeField] private float comboThirdCooldown = 0.42f;
    [SerializeField] private float airAttackRadiusBonus = 0.2f;
    [SerializeField] private int airAttackDamageBonus = 1;

    [Header("Skill")]
    [SerializeField] private float dashSpeed = 14f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 2.5f;
    [SerializeField] private float dashAttackRadius = 1.1f;
    [SerializeField] private int dashDamage = 2;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference sprintAction;
    [SerializeField] private InputActionReference attackAction;
    [SerializeField] private InputActionReference crouchAction;
    [SerializeField] private InputActionReference skillAction;

    private readonly HashSet<Health> attackHits = new HashSet<Health>();

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Health health;

    private InputActionMap runtimeActionMap;
    private InputAction runtimeMoveAction;
    private InputAction runtimeJumpAction;
    private InputAction runtimeSprintAction;
    private InputAction runtimeAttackAction;
    private InputAction runtimeCrouchAction;
    private InputAction runtimeSkillAction;

    private float moveInput;
    private Vector2 pendingKnockback;
    private bool jumpQueued;
    private bool isGrounded;
    private bool isDead;
    private bool isCrouching;
    private bool isDashing;
    private float attackCooldownTimer;
    private float dashCooldownTimer;
    private float dashTimer;
    private float comboTimer;
    private float facingDirection = 1f;
    private int comboStep;

    public float MoveInput => moveInput;
    public bool IsGrounded => isGrounded;
    public bool IsDead => isDead;
    public bool IsCrouching => isCrouching;
    public float FacingDirection => facingDirection;
    public bool IsDashing => isDashing;
    public bool IsInvulnerable => isDashing;
    public float SkillCooldownRemaining => dashCooldownTimer;
    public float SkillCooldownRatio => dashCooldown <= 0f ? 0f : Mathf.Clamp01(dashCooldownTimer / dashCooldown);
    public bool CanUseSkill => !isDead && !isDashing && dashCooldownTimer <= 0f;
    public int ComboStep => comboStep;

    public event System.Action Attacked;
    public event System.Action Skilled;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        CreateFallbackActionsIfNeeded();
        EnsureHelperPoints();
    }

    private void Start()
    {
        KnightAdventureBootstrapper.EnsureScene(this);

        health = GetComponent<Health>();
        if (health != null)
        {
            health.Died -= OnDied;
            health.Died += OnDied;
        }

        EnsureHelperPoints();
    }

    private void OnEnable()
    {
        EnableAction(MoveInputAction);
        EnableAction(JumpInputAction);
        EnableAction(SprintInputAction);
        EnableAction(AttackInputAction);
        EnableAction(CrouchInputAction);
        EnableAction(SkillInputAction);

        if (health != null)
        {
            health.Died -= OnDied;
            health.Died += OnDied;
        }

        if (JumpInputAction != null)
        {
            JumpInputAction.performed += OnJumpPerformed;
        }

        if (AttackInputAction != null)
        {
            AttackInputAction.performed += OnAttackPerformed;
        }

        if (SkillInputAction != null)
        {
            SkillInputAction.performed += OnSkillPerformed;
        }
    }

    private void OnDisable()
    {
        if (JumpInputAction != null)
        {
            JumpInputAction.performed -= OnJumpPerformed;
        }

        if (AttackInputAction != null)
        {
            AttackInputAction.performed -= OnAttackPerformed;
        }

        if (SkillInputAction != null)
        {
            SkillInputAction.performed -= OnSkillPerformed;
        }

        DisableAction(MoveInputAction);
        DisableAction(JumpInputAction);
        DisableAction(SprintInputAction);
        DisableAction(AttackInputAction);
        DisableAction(CrouchInputAction);
        DisableAction(SkillInputAction);

        if (health != null)
        {
            health.Died -= OnDied;
        }
    }

    private void Update()
    {
        EnsureHelperPoints();

        if (KnightGameManager.Instance != null && KnightGameManager.Instance.AreGameplayInputsLocked())
        {
            moveInput = 0f;
            isCrouching = false;
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (attackCooldownTimer > 0f)
        {
            attackCooldownTimer -= Time.deltaTime;
        }

        if (dashCooldownTimer > 0f)
        {
            dashCooldownTimer -= Time.deltaTime;
        }

        if (comboTimer > 0f)
        {
            comboTimer -= Time.deltaTime;
            if (comboTimer <= 0f)
            {
                ResetCombo();
            }
        }

        if (isDashing)
        {
            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0f)
            {
                isDashing = false;
            }
        }

        if (isDead)
        {
            moveInput = 0f;
            return;
        }

        moveInput = ReadMoveInput();
        isGrounded = CheckGrounded();
        isCrouching = allowCrouch && isGrounded && CrouchInputAction != null && CrouchInputAction.IsPressed();

        UpdateFacingDirection();
    }

    private void FixedUpdate()
    {
        if (isDead)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        if (isDashing)
        {
            rb.linearVelocity = new Vector2(facingDirection * dashSpeed, 0f);
            pendingKnockback = Vector2.zero;
            jumpQueued = false;
            return;
        }

        float currentSpeed = moveSpeed;
        if (SprintInputAction != null && SprintInputAction.IsPressed())
        {
            currentSpeed *= sprintMultiplier;
        }

        if (!isGrounded)
        {
            currentSpeed *= airControlMultiplier;
        }

        if (isCrouching)
        {
            currentSpeed = 0f;
        }

        float horizontalVelocity = moveInput * currentSpeed + pendingKnockback.x;
        float verticalVelocity = rb.linearVelocity.y + pendingKnockback.y;
        rb.linearVelocity = new Vector2(horizontalVelocity, verticalVelocity);
        pendingKnockback = Vector2.zero;

        if (jumpQueued && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        jumpQueued = false;
    }

    public void ApplyKnockback(Vector2 force)
    {
        if (IsInvulnerable)
        {
            return;
        }

        pendingKnockback += force;
    }

    public void RespawnAt(Vector3 spawnPosition)
    {
        transform.SetParent(null);
        transform.position = spawnPosition;
        rb.linearVelocity = Vector2.zero;
        pendingKnockback = Vector2.zero;
        moveInput = 0f;
        jumpQueued = false;
        attackCooldownTimer = 0f;
        dashCooldownTimer = 0f;
        dashTimer = 0f;
        comboTimer = 0f;
        comboStep = 0;
        isDead = false;
        isCrouching = false;
        isDashing = false;
    }

    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        if (KnightGameManager.Instance != null && KnightGameManager.Instance.AreGameplayInputsLocked())
        {
            return;
        }

        if (!isDead && !isCrouching)
        {
            jumpQueued = true;
            ProceduralAudioManager.Instance?.PlayJump();
        }
    }

    private void OnAttackPerformed(InputAction.CallbackContext context)
    {
        if (KnightGameManager.Instance != null && KnightGameManager.Instance.AreGameplayInputsLocked())
        {
            return;
        }

        if (isDead || isDashing || attackCooldownTimer > 0f || isCrouching)
        {
            return;
        }

        PerformAttack();
    }

    private void OnSkillPerformed(InputAction.CallbackContext context)
    {
        if (KnightGameManager.Instance != null && KnightGameManager.Instance.AreGameplayInputsLocked())
        {
            return;
        }

        if (!CanUseSkill || isCrouching)
        {
            return;
        }

        PerformDashSkill();
    }

    private void PerformAttack()
    {
        comboStep = comboTimer > 0f ? Mathf.Clamp(comboStep + 1, 1, 3) : 1;
        comboTimer = comboResetDelay;
        attackCooldownTimer = GetAttackCooldownForCombo(comboStep);
        attackHits.Clear();
        Attacked?.Invoke();
        ProceduralAudioManager.Instance?.PlaySlash(comboStep);

        if (attackPoint == null)
        {
            return;
        }

        int damage = GetAttackDamageForCombo(comboStep);
        float radius = GetAttackRadiusForCombo(comboStep);
        if (!isGrounded)
        {
            damage += airAttackDamageBonus;
            radius += airAttackRadiusBonus;
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, radius);
        foreach (Collider2D hit in hits)
        {
            if (hit.attachedRigidbody == rb)
            {
                continue;
            }

            EnemyPatrol enemy = hit.GetComponentInParent<EnemyPatrol>();
            if (enemy == null)
            {
                continue;
            }

            Health enemyHealth = enemy.GetComponent<Health>();
            if (enemyHealth == null || attackHits.Contains(enemyHealth))
            {
                continue;
            }

            attackHits.Add(enemyHealth);
            enemyHealth.TakeDamage(damage);
        }
    }

    private void PerformDashSkill()
    {
        dashCooldownTimer = dashCooldown;
        dashTimer = dashDuration;
        isDashing = true;
        pendingKnockback = Vector2.zero;
        attackCooldownTimer = Mathf.Max(attackCooldownTimer, 0.15f);
        ResetCombo();
        attackHits.Clear();
        Attacked?.Invoke();
        Skilled?.Invoke();
        ProceduralAudioManager.Instance?.PlayDash();

        Vector3 dashCenter = transform.position + Vector3.right * facingDirection * 1.05f;
        Collider2D[] hits = Physics2D.OverlapCircleAll(dashCenter, dashAttackRadius);
        foreach (Collider2D hit in hits)
        {
            if (hit.attachedRigidbody == rb)
            {
                continue;
            }

            EnemyPatrol enemy = hit.GetComponentInParent<EnemyPatrol>();
            if (enemy == null)
            {
                continue;
            }

            Health enemyHealth = enemy.GetComponent<Health>();
            if (enemyHealth == null || attackHits.Contains(enemyHealth))
            {
                continue;
            }

            attackHits.Add(enemyHealth);
            enemyHealth.TakeDamage(dashDamage);
        }
    }

    private int GetAttackDamageForCombo(int step)
    {
        if (step >= 3)
        {
            return comboThirdDamage;
        }

        return attackDamage;
    }

    private float GetAttackRadiusForCombo(int step)
    {
        if (step == 2)
        {
            return comboSecondRadius;
        }

        if (step >= 3)
        {
            return comboThirdRadius;
        }

        return attackRadius;
    }

    private float GetAttackCooldownForCombo(int step)
    {
        if (step == 2)
        {
            return comboSecondCooldown;
        }

        if (step >= 3)
        {
            return comboThirdCooldown;
        }

        return attackCooldown;
    }

    private void ResetCombo()
    {
        comboTimer = 0f;
        comboStep = 0;
    }

    private void UpdateFacingDirection()
    {
        if (Mathf.Abs(moveInput) > 0.01f)
        {
            facingDirection = Mathf.Sign(moveInput);
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = facingDirection < 0f;
        }

        if (attackPoint != null)
        {
            Vector3 localPosition = attackPoint.localPosition;
            localPosition.x = Mathf.Abs(localPosition.x) * facingDirection;
            attackPoint.localPosition = localPosition;
        }
    }

    private bool CheckGrounded()
    {
        if (groundCheck == null)
        {
            return false;
        }

        Collider2D[] hits = groundLayer.value == 0
            ? Physics2D.OverlapCircleAll(groundCheck.position, groundCheckRadius)
            : Physics2D.OverlapCircleAll(groundCheck.position, groundCheckRadius, groundLayer);

        foreach (Collider2D hit in hits)
        {
            if (hit == null || hit.attachedRigidbody == rb)
            {
                continue;
            }

            return true;
        }

        return false;
    }

    private void OnDied(Health deadHealth)
    {
        isDead = true;
    }

    private void CreateFallbackActionsIfNeeded()
    {
        bool hasPrimaryActions = moveAction != null && jumpAction != null && sprintAction != null && attackAction != null && crouchAction != null;
        if (hasPrimaryActions && skillAction != null)
        {
            return;
        }

        runtimeActionMap ??= new InputActionMap("RuntimePlayer");

        if (!hasPrimaryActions)
        {
            runtimeMoveAction = runtimeActionMap.AddAction("Move", InputActionType.Value);
            runtimeMoveAction.AddCompositeBinding("1DAxis")
                .With("Negative", "<Keyboard>/a")
                .With("Negative", "<Keyboard>/leftArrow")
                .With("Positive", "<Keyboard>/d")
                .With("Positive", "<Keyboard>/rightArrow");
            runtimeMoveAction.AddCompositeBinding("1DAxis")
                .With("Negative", "<Gamepad>/leftStick/left")
                .With("Positive", "<Gamepad>/leftStick/right");

            runtimeJumpAction = runtimeActionMap.AddAction("Jump", InputActionType.Button);
            runtimeJumpAction.AddBinding("<Keyboard>/space");
            runtimeJumpAction.AddBinding("<Keyboard>/w");
            runtimeJumpAction.AddBinding("<Keyboard>/upArrow");
            runtimeJumpAction.AddBinding("<Gamepad>/buttonSouth");

            runtimeSprintAction = runtimeActionMap.AddAction("Sprint", InputActionType.Button);
            runtimeSprintAction.AddBinding("<Keyboard>/leftShift");
            runtimeSprintAction.AddBinding("<Gamepad>/leftStickPress");

            runtimeAttackAction = runtimeActionMap.AddAction("Attack", InputActionType.Button);
            runtimeAttackAction.AddBinding("<Mouse>/leftButton");
            runtimeAttackAction.AddBinding("<Keyboard>/j");
            runtimeAttackAction.AddBinding("<Keyboard>/enter");
            runtimeAttackAction.AddBinding("<Gamepad>/buttonWest");

            runtimeCrouchAction = runtimeActionMap.AddAction("Crouch", InputActionType.Button);
            runtimeCrouchAction.AddBinding("<Keyboard>/s");
            runtimeCrouchAction.AddBinding("<Keyboard>/downArrow");
            runtimeCrouchAction.AddBinding("<Gamepad>/dpad/down");
            runtimeCrouchAction.AddBinding("<Gamepad>/leftStick/down");
        }

        if (skillAction == null)
        {
            runtimeSkillAction = runtimeActionMap.AddAction("Skill", InputActionType.Button);
            runtimeSkillAction.AddBinding("<Keyboard>/k");
            runtimeSkillAction.AddBinding("<Mouse>/rightButton");
            runtimeSkillAction.AddBinding("<Gamepad>/buttonEast");
            runtimeSkillAction.AddBinding("<Gamepad>/rightShoulder");
        }
    }

    private float ReadMoveInput()
    {
        InputAction action = MoveInputAction;
        if (action == null)
        {
            return 0f;
        }

        System.Type valueType = action.activeControl != null
            ? action.activeControl.valueType
            : null;

        if (valueType == typeof(Vector2) || action.expectedControlType == "Vector2")
        {
            return action.ReadValue<Vector2>().x;
        }

        return action.ReadValue<float>();
    }

    private void EnsureHelperPoints()
    {
        if (groundCheck == null)
        {
            groundCheck = EnsureChildPoint("GroundCheck", new Vector3(0f, -0.6f, 0f));
        }

        if (attackPoint == null)
        {
            attackPoint = EnsureChildPoint("AttackPoint", new Vector3(0.8f, 0f, 0f));
        }
    }

    private Transform EnsureChildPoint(string childName, Vector3 localPosition)
    {
        Transform child = transform.Find(childName);
        if (child == null)
        {
            GameObject childObject = new GameObject(childName);
            child = childObject.transform;
            child.SetParent(transform);
        }

        child.localPosition = localPosition;
        child.localRotation = Quaternion.identity;
        child.localScale = Vector3.one;
        return child;
    }

    private void EnableAction(InputAction action)
    {
        if (action != null && !action.enabled)
        {
            action.Enable();
        }
    }

    private void DisableAction(InputAction action)
    {
        if (action != null && action.enabled)
        {
            action.Disable();
        }
    }

    private InputAction MoveInputAction => moveAction != null ? moveAction.action : runtimeMoveAction;
    private InputAction JumpInputAction => jumpAction != null ? jumpAction.action : runtimeJumpAction;
    private InputAction SprintInputAction => sprintAction != null ? sprintAction.action : runtimeSprintAction;
    private InputAction AttackInputAction => attackAction != null ? attackAction.action : runtimeAttackAction;
    private InputAction CrouchInputAction => crouchAction != null ? crouchAction.action : runtimeCrouchAction;
    private InputAction SkillInputAction => skillAction != null ? skillAction.action : runtimeSkillAction;

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }

        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
        }
    }
}
