using UnityEngine;
using System.Collections.Generic;

namespace Spider.Model
{
    /// <summary>
    /// 英雄武器加成配置 ScriptableObject
    /// 用于定义每个英雄对不同武器的加成/减成效果
    /// </summary>
    [CreateAssetMenu(fileName = "HeroWeaponBonus_", menuName = "Spider/Configs/HeroWeaponBonus", order = 3)]
    public class HeroWeaponBonus : ScriptableObject
    {
        /// <summary>
        /// 武器修改器
        /// 定义对特定武器的属性修改
        /// </summary>
        [System.Serializable]
        public class WeaponModifier
        {
            public WeaponType weaponType;               // 武器类型
            
            [Header("是否擅长")]
            public bool isProficient = true;            // true=擅长，false=不擅长
            
            [Header("属性倍率修改器")]
            [Tooltip("伤害倍率，如1.2表示+20%，0.8表示-20%")]
            public float damageMultiplier = 1.0f;
            
            [Tooltip("便携度修正值，如-9表示便携度-9，+5表示便携度+5")]
            public float portableModifier = 0f;
            
            [Tooltip("稳定性倍率")]
            public float stabilityMultiplier = 1.0f;
            
            [Tooltip("射速倍率")]
            public float fireRateMultiplier = 1.0f;
            
            [Tooltip("换弹速度倍率，>1表示更快")]
            public float reloadSpeedMultiplier = 1.0f;
            
            [Tooltip("移速削减修正，如-5表示削减少5%，+10表示削减多10%")]
            public float moveSpeedPenaltyModifier = 0f;
            
            [Header("特殊效果")]
            public bool hasSpecialEffect = false;       // 是否有特殊效果
            
            [TextArea(2, 4)]
            public string specialEffectDescription;     // 特殊效果描述
            
            // 预留：可以添加委托或策略模式来实现复杂的特殊效果
            // public System.Action<PlayerController> onEquip;
            // public System.Action<PlayerController> onUnequip;
            // public System.Action<PlayerController, EnemyController> onHit;
        }

        [Header("英雄信息")]
        public string heroID;                           // 英雄ID
        public string heroName;                         // 英雄名称
        
        [Header("武器加成列表")]
        [Tooltip("定义该英雄对各种武器的加成/减成")]
        public List<WeaponModifier> weaponModifiers = new List<WeaponModifier>();

        /// <summary>
        /// 获取指定武器的修改器
        /// </summary>
        public WeaponModifier GetModifier(WeaponType weaponType)
        {
            return weaponModifiers.Find(m => m.weaponType == weaponType);
        }

        /// <summary>
        /// 检查是否擅长某武器
        /// </summary>
        public bool IsProficient(WeaponType weaponType)
        {
            WeaponModifier modifier = GetModifier(weaponType);
            return modifier != null && modifier.isProficient;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            // 自动设置heroID
            if (string.IsNullOrEmpty(heroID))
            {
                heroID = name.Replace("HeroWeaponBonus_", "");
            }
        }

        /// <summary>
        /// 编辑器辅助：添加所有武器类型
        /// </summary>
        [ContextMenu("Add All Weapon Types")]
        private void AddAllWeaponTypes()
        {
            weaponModifiers.Clear();
            
            // 添加所有武器类型
            System.Array weaponTypes = System.Enum.GetValues(typeof(WeaponType));
            foreach (WeaponType type in weaponTypes)
            {
                if (type == WeaponType.None) continue;
                
                weaponModifiers.Add(new WeaponModifier
                {
                    weaponType = type,
                    isProficient = false,
                    damageMultiplier = 1.0f,
                    portableModifier = 0f,
                    stabilityMultiplier = 1.0f,
                    fireRateMultiplier = 1.0f,
                    reloadSpeedMultiplier = 1.0f,
                    moveSpeedPenaltyModifier = 0f
                });
            }
            
            UnityEditor.EditorUtility.SetDirty(this);
            Debug.Log($"已为 {heroName} 添加所有武器类型配置");
        }
#endif
    }

    /// <summary>
    /// 武器属性结构（应用加成后）
    /// </summary>
    [System.Serializable]
    public struct WeaponStats
    {
        public int damage;                  // 伤害
        public float fireRate;              // 射速
        public int portable;                // 便携度
        public int stability;               // 稳定性
        public float reloadTime;            // 换弹时间
        public float moveSpeedPenalty;      // 移速削减百分比
        
        /// <summary>
        /// 从WeaponConfig创建基础属性
        /// </summary>
        public static WeaponStats FromConfig(WeaponConfig config)
        {
            return new WeaponStats
            {
                damage = config.damage,
                fireRate = config.fireRate,
                portable = config.portable,
                stability = config.stability,
                reloadTime = config.reloadTime,
                moveSpeedPenalty = config.GetMoveSpeedPenalty()
            };
        }
        
        /// <summary>
        /// 应用英雄加成
        /// </summary>
        public void ApplyHeroBonus(HeroWeaponBonus.WeaponModifier modifier)
        {
            if (modifier == null) return;
            
            // 应用各种倍率和修正
            damage = Mathf.RoundToInt(damage * modifier.damageMultiplier);
            fireRate = fireRate * modifier.fireRateMultiplier;
            portable = portable + Mathf.RoundToInt(modifier.portableModifier);
            stability = Mathf.RoundToInt(stability * modifier.stabilityMultiplier);
            reloadTime = reloadTime / modifier.reloadSpeedMultiplier;
            moveSpeedPenalty = moveSpeedPenalty + modifier.moveSpeedPenaltyModifier;
            
            // 确保数值在合理范围内
            portable = Mathf.Clamp(portable, 1, 20);
            stability = Mathf.Clamp(stability, 1, 100);
            moveSpeedPenalty = Mathf.Clamp(moveSpeedPenalty, 0f, 50f);
        }
    }
}