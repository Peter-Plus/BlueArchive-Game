using UnityEngine;
using Spider.Core;
using Spider.Model;

namespace Spider.Controller.Weapon
{
    /// <summary>
    /// 武器控制器基类
    /// 负责武器的射击、换弹、状态管理
    /// </summary>
    public abstract class WeaponController : MonoBehaviour
    {
        [Header("武器配置")]
        [SerializeField] protected WeaponConfig weaponConfig;

        [Header("武器挂点")]
        [SerializeField] protected Transform muzzlePoint;      // 枪口位置
        [SerializeField] protected Transform shellEjectPoint;  // 弹壳抛出点

        [Header("音效")]
        [SerializeField] protected AudioClip fireSound;
        [SerializeField] protected AudioClip reloadSound;
        [SerializeField] protected AudioClip emptySound;

        // 当前弹药状态
        protected int currentAmmoInMag;      // 弹匣内弹药
        protected int currentReserveAmmo;    // 备用弹药

        // 射击状态
        protected bool isReloading;
        protected bool canFire = true;
        protected float lastFireTime;
        protected float nextFireTime;

        // 组件引用
        protected AudioSource audioSource;
        protected Animator weaponAnimator;

        // 武器属性（经过英雄加成计算后）
        protected WeaponStats finalWeaponStats;

        protected virtual void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();

            weaponAnimator = GetComponent<Animator>();

            InitializeWeapon();
        }

        /// <summary>
        /// 初始化武器
        /// </summary>
        protected virtual void InitializeWeapon()
        {
            if (weaponConfig == null)
            {
                Debug.LogError($"[WeaponController] WeaponConfig is null on {gameObject.name}");
                return;
            }

            // 初始化弹药
            currentAmmoInMag = weaponConfig.magazineSize;
            currentReserveAmmo = weaponConfig.reserveAmmo;

            // 计算最终属性（暂不考虑英雄加成）
            finalWeaponStats = WeaponStats.FromConfig(weaponConfig);

            Debug.Log($"[WeaponController] Initialized {weaponConfig.weaponName}: {currentAmmoInMag}/{currentReserveAmmo}");
        }

        /// <summary>
        /// 应用英雄加成
        /// </summary>
        public virtual void ApplyHeroBonus(HeroWeaponBonus heroBonus)
        {
            if (heroBonus == null || weaponConfig == null) return;

            finalWeaponStats = WeaponStatsCalculator.CalculateStats(weaponConfig, heroBonus);
            Debug.Log($"[WeaponController] Applied hero bonus to {weaponConfig.weaponName}");
        }

        /// <summary>
        /// 尝试开火
        /// </summary>
        public virtual bool TryFire()
        {
            // 检查是否可以射击
            if (!CanFire())
                return false;

            // 消耗弹药
            currentAmmoInMag--;

            // 执行射击
            Fire();

            // 更新射击时间
            lastFireTime = Time.time;
            nextFireTime = Time.time + (1f / finalWeaponStats.fireRate);

            // 发布事件
            EventBus.Instance?.Publish(GameEventType.WeaponFired, weaponConfig);
            EventBus.Instance?.Publish(GameEventType.AmmoChanged, new
            {
                currentAmmo = currentAmmoInMag,
                reserveAmmo = currentReserveAmmo
            });

            return true;
        }

        /// <summary>
        /// 检查是否可以射击
        /// </summary>
        protected virtual bool CanFire()
        {
            if (isReloading)
            {
                Debug.Log("[WeaponController] Cannot fire: Reloading");
                return false;
            }

            if (currentAmmoInMag <= 0)
            {
                PlayEmptySound();
                Debug.Log("[WeaponController] Cannot fire: Empty magazine");
                return false;
            }

            if (Time.time < nextFireTime)
            {
                return false;
            }

            return canFire;
        }

        /// <summary>
        /// 射击（由子类实现具体逻辑）
        /// </summary>
        protected abstract void Fire();

        /// <summary>
        /// 换弹
        /// </summary>
        public virtual void Reload()
        {
            if (isReloading)
            {
                Debug.Log("[WeaponController] Already reloading");
                return;
            }

            if (currentAmmoInMag >= weaponConfig.magazineSize)
            {
                Debug.Log("[WeaponController] Magazine is full");
                return;
            }

            if (currentReserveAmmo <= 0)
            {
                Debug.Log("[WeaponController] No reserve ammo");
                return;
            }

            StartReload();
        }

        /// <summary>
        /// 开始换弹
        /// </summary>
        protected virtual void StartReload()
        {
            isReloading = true;

            // 播放换弹动画
            weaponAnimator?.SetTrigger("Reload");

            // 播放换弹音效
            PlayReloadSound();

            // 发布事件
            EventBus.Instance?.Publish(GameEventType.WeaponReloading, weaponConfig);

            // 延迟调用完成换弹
            Invoke(nameof(CompleteReload), finalWeaponStats.reloadTime);

            Debug.Log($"[WeaponController] Reloading... ({finalWeaponStats.reloadTime}s)");
        }

        /// <summary>
        /// 完成换弹
        /// </summary>
        protected virtual void CompleteReload()
        {
            // 计算需要装填的弹药数量
            int ammoNeeded = weaponConfig.magazineSize - currentAmmoInMag;
            int ammoToReload = Mathf.Min(ammoNeeded, currentReserveAmmo);

            // 装填弹药
            currentAmmoInMag += ammoToReload;
            currentReserveAmmo -= ammoToReload;

            isReloading = false;

            // 发布事件
            EventBus.Instance?.Publish(GameEventType.WeaponReloaded, weaponConfig);
            EventBus.Instance?.Publish(GameEventType.AmmoChanged, new
            {
                currentAmmo = currentAmmoInMag,
                reserveAmmo = currentReserveAmmo
            });

            Debug.Log($"[WeaponController] Reload complete: {currentAmmoInMag}/{currentReserveAmmo}");
        }

        /// <summary>
        /// 添加备用弹药
        /// </summary>
        public virtual void AddAmmo(int amount)
        {
            currentReserveAmmo += amount;
            EventBus.Instance?.Publish(GameEventType.AmmoChanged, new
            {
                currentAmmo = currentAmmoInMag,
                reserveAmmo = currentReserveAmmo
            });

            Debug.Log($"[WeaponController] Added {amount} ammo. Reserve: {currentReserveAmmo}");
        }

        #region 音效播放

        protected virtual void PlayFireSound()
        {
            if (fireSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(fireSound);
            }
        }

        protected virtual void PlayReloadSound()
        {
            if (reloadSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(reloadSound);
            }
        }

        protected virtual void PlayEmptySound()
        {
            if (emptySound != null && audioSource != null)
            {
                audioSource.PlayOneShot(emptySound);
            }
        }

        #endregion

        #region Getters

        public int CurrentAmmoInMag => currentAmmoInMag;
        public int CurrentReserveAmmo => currentReserveAmmo;
        public bool IsReloading => isReloading;
        public WeaponConfig WeaponConfig => weaponConfig;
        public WeaponStats FinalWeaponStats => finalWeaponStats;

        #endregion

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            // 在Scene视图中绘制枪口位置
            if (muzzlePoint != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(muzzlePoint.position, 0.05f);
                Gizmos.DrawRay(muzzlePoint.position, muzzlePoint.forward * 2f);
            }
        }
#endif
    }
}