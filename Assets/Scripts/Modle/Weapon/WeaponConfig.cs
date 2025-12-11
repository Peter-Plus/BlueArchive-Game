using UnityEngine;

namespace Spider.Model
{
    /// <summary>
    /// 武器类型枚举
    /// </summary>
    public enum WeaponType
    {
        // 主武器 - 常规
        AssaultRifle,       // 突击步枪
        SMG,                // 冲锋枪
        MiniGun,            // 迷你机枪
        HMG,                // 重机枪
        Shotgun,            // 霰弹枪
        HuntingRifle,       // 猎枪
        
        // 主武器 - 进阶（v1.0不实现）
        SniperRifle,        // 狙击步枪
        CrossBow,           // 十字弓
        SawGun,             // 锯刃枪
        Bazooka,            // 火箭筒
        GravityGun,         // 重力枪
        ChemicalGun,        // 化学喷射枪
        FlameThrower,       // 火焰喷射器
        RailGun,            // 轨道炮
        
        // 副武器 - 常规
        Pistol,             // 手枪
        
        // 副武器 - 进阶（v1.0不实现）
        ElectricGun,        // 电击枪
        
        // 近战
        Knife,              // 匕首
        None,               // 空手
        
        // 投掷物
        Grenade,            // 手榴弹
        SmokeGrenade,       // 烟雾弹
    }

    /// <summary>
    /// 武器类别
    /// </summary>
    public enum WeaponCategory
    {
        MainWeapon,         // 主武器
        SecondaryWeapon,    // 副武器
        Melee,              // 近战
        Throwable,          // 投掷物
    }

    /// <summary>
    /// 弹药类型
    /// </summary>
    public enum AmmoType
    {
        None,               // 无弹药（近战武器）
        Ammo9mm,            // 9mm → Pistol / SMG
        Ammo556,            // 5.56mm → Assault Rifle / MiniGun
        Ammo762,            // 7.62mm → HMG / Hunting Rifle
        Ammo12Gauge,        // 12 Gauge → Shotgun
        Arrow,              // 箭矢 → CrossBow
        Rocket,             // 火箭 → Bazooka
        Energy,             // 能源 → 特殊武器
    }

    /// <summary>
    /// 射击模式
    /// </summary>
    public enum FireMode
    {
        Single,             // 单发
        Auto,               // 全自动
        Burst,              // 点射
        Charge,             // 蓄力
        Projectile,         // 实体弹药
        Melee,              // 近战
    }

    /// <summary>
    /// 武器配置 ScriptableObject
    /// 存储武器的基础属性和配置
    /// </summary>
    [CreateAssetMenu(fileName = "WeaponConfig_", menuName = "Spider/Configs/WeaponConfig", order = 1)]
    public class WeaponConfig : ScriptableObject
    {
        [Header("基础信息")]
        public string weaponID;                     // 武器唯一ID
        public string weaponName;                   // 武器名称
        public WeaponType weaponType;               // 武器类型
        public WeaponCategory weaponCategory;       // 武器类别
        public Sprite weaponIcon;                   // 武器图标

        [Header("武器属性")]
        [Range(1, 100)]
        public int damage = 10;                     // 伤害
        [Range(0.1f, 20f)]
        public float fireRate = 1f;                 // 射速（每秒发射次数）
        [Range(1, 20)]
        public int portable = 10;                   // 便携度（影响背包占用和移速削减）
        [Range(1, 100)]
        public int stability = 50;                  // 稳定性（影响后坐力）

        [Header("弹药配置")]
        public AmmoType ammoType;                   // 弹药类型
        public int magazineSize = 30;               // 弹匣容量
        public int reserveAmmo = 120;               // 备用弹药
        public float reloadTime = 2f;               // 换弹时间

        [Header("射击配置")]
        public FireMode fireMode;                   // 射击模式
        public float range = 100f;                  // 射程
        public float spread = 1f;                   // 散布（精度）
        public int bulletsPerShot = 1;              // 每次射击子弹数（霰弹枪用）
        
        [Header("实体子弹配置（如果适用）")]
        public GameObject projectilePrefab;         // 实体子弹预制体（弩箭、火箭等）
        public float projectileSpeed = 50f;         // 子弹速度

        [Header("模型配置")]
        public GameObject weaponPrefab;             // 武器模型预制体
        public RuntimeAnimatorController animatorController; // 动画控制器
        
        [Header("音效配置")]
        public AudioClip fireSound;                 // 开火音效
        public AudioClip reloadSound;               // 换弹音效
        public AudioClip emptySound;                // 空弹音效

        [Header("特效配置")]
        public GameObject muzzleFlashPrefab;        // 枪口火光
        public GameObject impactEffectPrefab;       // 命中特效
        public GameObject shellEjectionPrefab;      // 弹壳

        [Header("移速影响")]
        [Tooltip("武器对移速的削减百分比，0表示根据便携度自动计算")]
        public float moveSpeedPenalty = 0f;
        
        /// <summary>
        /// 计算实际移速削减
        /// 所有武器都会削减移速，便携度越低削减越多
        /// </summary>
        public float GetMoveSpeedPenalty()
        {
            // 如果配置了具体数值，直接使用
            if (moveSpeedPenalty > 0)
                return moveSpeedPenalty;
                
            // 否则基于便携度计算
            // portable范围1-20，转换为移速削减5-40%
            // 便携度20（最高）→ 削减5%
            // 便携度1（最低）→ 削减40%
            return Mathf.Lerp(40f, 5f, portable / 20f);
        }

        /// <summary>
        /// 获取弹药包对应的弹药数量
        /// </summary>
        public int GetAmmoPerPack()
        {
            switch (ammoType)
            {
                case AmmoType.Ammo9mm:
                    return 40;
                case AmmoType.Ammo556:
                    return 30;
                case AmmoType.Ammo762:
                    return 24;
                case AmmoType.Ammo12Gauge:
                    return 10;
                default:
                    return 0;
            }
        }

        /// <summary>
        /// 计算每发子弹的间隔时间
        /// </summary>
        public float GetFireInterval()
        {
            return 1f / fireRate;
        }

        /// <summary>
        /// 是否使用实体子弹
        /// </summary>
        public bool UsesProjectile()
        {
            return fireMode == FireMode.Projectile && projectilePrefab != null;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            // 自动设置 weaponID
            if (string.IsNullOrEmpty(weaponID))
            {
                weaponID = weaponType.ToString();
            }

            // 自动设置 weaponName
            if (string.IsNullOrEmpty(weaponName))
            {
                weaponName = weaponType.ToString();
            }

            // 根据武器类型设置默认值
            switch (weaponType)
            {
                case WeaponType.AssaultRifle:
                    ammoType = AmmoType.Ammo556;
                    magazineSize = 30;
                    reserveAmmo = 120;
                    portable = 10;
                    break;
                case WeaponType.SMG:
                    ammoType = AmmoType.Ammo9mm;
                    magazineSize = 30;
                    reserveAmmo = 150;
                    portable = 14;
                    break;
                case WeaponType.Pistol:
                    ammoType = AmmoType.Ammo9mm;
                    magazineSize = 15;
                    reserveAmmo = 60;
                    portable = 18;
                    break;
                case WeaponType.Shotgun:
                    ammoType = AmmoType.Ammo12Gauge;
                    magazineSize = 8;
                    reserveAmmo = 24;
                    bulletsPerShot = 8; // 霰弹枪每次发射8颗弹丸
                    portable = 8;
                    break;
                case WeaponType.HuntingRifle:
                    ammoType = AmmoType.Ammo762;
                    magazineSize = 5;
                    reserveAmmo = 80;
                    portable = 7;
                    break;
                case WeaponType.HMG:
                    ammoType = AmmoType.Ammo762;
                    magazineSize = 60;
                    reserveAmmo = 60;
                    portable = 3;
                    break;
                case WeaponType.MiniGun:
                    ammoType = AmmoType.Ammo556;
                    magazineSize = 80;
                    reserveAmmo = 80;
                    portable = 5;
                    break;
            }
        }
#endif
    }
}