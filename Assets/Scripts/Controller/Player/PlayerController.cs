using UnityEngine;
using UnityEngine.InputSystem;
using Spider.Core;
using Spider.Model;
using Spider.Controller.Weapon;

namespace Spider.Controller
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("移动设置")]
        [SerializeField] private float walkSpeed = 5f;
        [SerializeField] private float runSpeed = 8f;
        [SerializeField] private float jumpHeight = 2f;
        [SerializeField] private float gravity = -20f;

        [Header("相机设置")]
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private float rotationSmoothTime = 0.1f;

        [Header("体力设置")]
        [SerializeField] private float jumpStaminaCost = 10f;
        [SerializeField] private float staminaRecoveryRate = 10f;
        [SerializeField] private float staminaRecoveryDelay = 1f;

        [Header("动画设置")]
        [SerializeField] private Animator animator;

        [Header("武器设置")]
        [SerializeField] private WeaponController currentWeapon;    // 当前装备的武器
        [SerializeField] private Transform weaponHolder;             // 武器挂载点（可选）

        // Input System
        private PlayerInputActions inputActions;
        private Vector2 moveInput;
        private bool sprintInput;
        private bool fireInput;

        // 组件
        private CharacterController characterController;
        private PlayerData playerData;

        // 移动
        private Vector3 velocity;
        private float currentRotationVelocity;
        private bool isGrounded;

        // 武器
        private WeaponStats currentWeaponStats;
        private float baseWalkSpeed;
        private float baseRunSpeed;

        // 体力
        private float staminaRecoveryTimer;

        // 动画哈希
        private int hashSpeed;
        private int hashGrounded;
        private int hashJump;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();

            if (animator == null)
                animator = GetComponentInChildren<Animator>();

            if (cameraTransform == null)
                cameraTransform = Camera.main?.transform;

            inputActions = new PlayerInputActions();
            playerData = new PlayerData();
            baseWalkSpeed = walkSpeed;
            baseRunSpeed = runSpeed;

            CacheAnimatorParameters();

            // 锁定鼠标
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            // 初始化武器
            InitializeWeapon();
        }

        private void OnEnable()
        {
            inputActions.Enable();
            inputActions.Player.Movement.performed += OnMove;
            inputActions.Player.Movement.canceled += OnMove;
            inputActions.Player.Jump.performed += OnJump;
            inputActions.Player.Sprint.performed += OnSprint;
            inputActions.Player.Sprint.canceled += OnSprint;
            inputActions.Player.Fire.performed += OnFire;
            inputActions.Player.Fire.canceled += OnFireReleased;
            inputActions.Player.Reload.performed += OnReload;
        }

        private void OnDisable()
        {
            inputActions.Disable();
            inputActions.Player.Movement.performed -= OnMove;
            inputActions.Player.Movement.canceled -= OnMove;
            inputActions.Player.Jump.performed -= OnJump;
            inputActions.Player.Sprint.performed -= OnSprint;
            inputActions.Player.Sprint.canceled -= OnSprint;
            inputActions.Player.Fire.performed -= OnFire;
            inputActions.Player.Fire.canceled -= OnFireReleased;
            inputActions.Player.Reload.performed -= OnReload;
        }

        #region Input Callbacks

        private void OnMove(InputAction.CallbackContext context)
        {
            moveInput = context.ReadValue<Vector2>();
        }

        private void OnJump(InputAction.CallbackContext context)
        {
            if (isGrounded && playerData.ConsumeStamina(jumpStaminaCost))
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                animator?.SetTrigger(hashJump);
            }
        }

        private void OnSprint(InputAction.CallbackContext context)
        {
            sprintInput = context.ReadValueAsButton();
        }

        private void OnFire(InputAction.CallbackContext context)
        {
            fireInput = true;

            // 单发武器立即射击一次
            if (currentWeapon != null && currentWeapon.WeaponConfig.fireMode == FireMode.Single)
            {
                currentWeapon.TryFire();
            }
        }

        private void OnFireReleased(InputAction.CallbackContext context)
        {
            fireInput = false;
        }

        private void OnReload(InputAction.CallbackContext context)
        {
            if (currentWeapon != null)
            {
                currentWeapon.Reload();
            }
        }

        #endregion

        private void Update()
        {
            HandleMovement();
            HandleStaminaRecovery();
            HandleWeaponInput();
            UpdateAnimator();
        }

        #region 移动系统

        private void HandleMovement()
        {
            isGrounded = characterController.isGrounded;
            if (isGrounded && velocity.y < 0)
            {
                velocity.y = -2f;
            }

            Vector3 inputDirection = new Vector3(moveInput.x, 0f, moveInput.y).normalized;

            if (inputDirection.magnitude >= 0.1f)
            {
                float targetAngle = Mathf.Atan2(inputDirection.x, inputDirection.z) * Mathf.Rad2Deg;
                if (cameraTransform != null)
                    targetAngle += cameraTransform.eulerAngles.y;

                float smoothAngle = Mathf.SmoothDampAngle(
                    transform.eulerAngles.y,
                    targetAngle,
                    ref currentRotationVelocity,
                    rotationSmoothTime
                );

                transform.rotation = Quaternion.Euler(0f, smoothAngle, 0f);

                Vector3 moveDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;

                bool isRunning = sprintInput && playerData.CurrentStamina > 0;
                float currentSpeed = isRunning ? runSpeed : walkSpeed;

                if (isRunning)
                {
                    ConsumeStamina(5f * Time.deltaTime);
                }

                characterController.Move(moveDirection * currentSpeed * Time.deltaTime);
            }

            velocity.y += gravity * Time.deltaTime;
            characterController.Move(velocity * Time.deltaTime);
        }

        #endregion

        #region 体力系统

        private void HandleStaminaRecovery()
        {
            staminaRecoveryTimer += Time.deltaTime;
            if (staminaRecoveryTimer >= staminaRecoveryDelay)
            {
                playerData.RestoreStamina(staminaRecoveryRate * Time.deltaTime);
            }
        }

        private void ConsumeStamina(float amount)
        {
            playerData.ConsumeStamina(amount);
            staminaRecoveryTimer = 0f;
        }

        #endregion

        #region 武器系统

        /// <summary>
        /// 初始化武器
        /// </summary>
        private void InitializeWeapon()
        {
            if (currentWeapon == null)
            {
                currentWeapon = GetComponentInChildren<WeaponController>();
            }

            if (currentWeapon != null)
            {
                // 先隐藏所有武器模型
                var animController = GetComponent<PlayerAnimatorController>();
                if (animController != null)
                {
                    animController.HideAllWeapons();

                    // 只显示当前武器对应的模型
                    string weaponModelName = animController.GetWeaponModelName(currentWeapon.WeaponConfig.weaponType);
                    if (!string.IsNullOrEmpty(weaponModelName))
                    {
                        animController.ShowWeapon(weaponModelName);
                        Debug.Log($"[PlayerController] Showing weapon model: {weaponModelName}");
                    }
                }

                Debug.Log($"[PlayerController] Weapon initialized: {currentWeapon.WeaponConfig?.weaponName}");
            }
        }

        /// <summary>
        /// 处理武器输入
        /// </summary>
        private void HandleWeaponInput()
        {
            if (currentWeapon == null) return;

            // 根据武器开火模式处理射击
            if (fireInput)
            {
                if (currentWeapon.WeaponConfig.fireMode == FireMode.Auto)
                {
                    // 全自动：持续按住持续射击
                    currentWeapon.TryFire();
                }
                else if (currentWeapon.WeaponConfig.fireMode == FireMode.Single)
                {
                    // 半自动：需要释放后再按
                    // 这个逻辑可以在OnFire中处理单次射击
                }
            }
        }

        /// <summary>
        /// 装备武器
        /// </summary>
        public void EquipWeaponObject(WeaponController weapon)
        {
            if (weapon == null)
            {
                Debug.LogWarning("[PlayerController] Trying to equip null weapon");
                return;
            }

            // 卸载当前武器
            if (currentWeapon != null)
            {
                currentWeapon.gameObject.SetActive(false);
            }

            // 装备新武器
            currentWeapon = weapon;
            currentWeapon.gameObject.SetActive(true);

            // 应用武器属性影响
            if (currentWeapon.WeaponConfig != null)
            {
                EquipWeapon(currentWeapon.WeaponConfig, null);
            }

            Debug.Log($"[PlayerController] Equipped weapon: {currentWeapon.WeaponConfig?.weaponName}");
        }

        #endregion

        #region 动画系统

        private void UpdateAnimator()
        {
            if (animator == null) return;

            float speed = characterController.velocity.magnitude;
            animator.SetFloat(hashSpeed, speed);
            animator.SetBool(hashGrounded, isGrounded);
        }

        private void CacheAnimatorParameters()
        {
            hashSpeed = Animator.StringToHash("Speed");
            hashGrounded = Animator.StringToHash("Grounded");
            hashJump = Animator.StringToHash("Jump");
        }

        #endregion

        #region 伤害系统

        public void TakeDamage(int damage)
        {
            playerData.TakeDamage(damage);
            EventBus.Instance?.Publish(GameEventType.PlayerDamaged, new PlayerDamageEventData
            {
                damage = damage,
                currentHealth = playerData.CurrentHealth,
                maxHealth = playerData.MaxHealth
            });

            if (playerData.CurrentHealth <= 0)
            {
                Die();
            }
        }

        private void Die()
        {
            Debug.Log("[PlayerController] Player died!");
            EventBus.Instance?.Publish(GameEventType.PlayerDied, null);
        }

        #endregion

        #region 武器影响移速

        public void EquipWeapon(WeaponConfig weaponConfig, HeroWeaponBonus heroBonus = null)
        {
            currentWeaponStats = WeaponStatsCalculator.CalculateStats(weaponConfig, heroBonus);
            ApplyWeaponMoveSpeedEffect();
            EventBus.Instance?.Publish(GameEventType.WeaponChanged, weaponConfig);
        }

        public void UnequipWeapon()
        {
            walkSpeed = baseWalkSpeed;
            runSpeed = baseRunSpeed;
            currentWeaponStats = default;
        }

        private void ApplyWeaponMoveSpeedEffect()
        {
            walkSpeed = WeaponStatsCalculator.CalculateActualMoveSpeed(baseWalkSpeed, currentWeaponStats);
            runSpeed = WeaponStatsCalculator.CalculateActualMoveSpeed(baseRunSpeed, currentWeaponStats);
        }

        #endregion

        #region Getters

        public PlayerData GetPlayerData() => playerData;
        public WeaponStats GetCurrentWeaponStats() => currentWeaponStats;
        public WeaponController GetCurrentWeapon() => currentWeapon;

        #endregion
    }
}