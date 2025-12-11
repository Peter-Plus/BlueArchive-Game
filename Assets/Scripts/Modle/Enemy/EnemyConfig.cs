using UnityEngine;
using System.Collections.Generic;

namespace Spider.Model
{
    /// <summary>
    /// 敌人类型枚举
    /// </summary>
    public enum EnemyType
    {
        // 无武器僵尸（使用 NoWeaponAnimator）
        Zombie_Bellboy,
        Zombie_Biker,
        Zombie_BioHazardSuit,
        Zombie_Bride,
        Zombie_Businessman,
        Zombie_Cheerleader,
        Zombie_Clown,
        Zombie_Coat,
        Zombie_Daughter,
        Zombie_Diver,
        Zombie_FastfoodWorker,
        Zombie_Father,
        Zombie_Firefighter,
        Zombie_Footballer,
        Zombie_GamerGirl,
        Zombie_Gangster,
        Zombie_Grandma,
        Zombie_Grandpa,
        Zombie_Hipster,
        Zombie_Hobo,
        Zombie_Hoodie,
        Zombie_HotDogSuit,
        Zombie_Jacket,
        Zombie_Jock,
        
        // 有武器僵尸（使用 KnifeAnimator）
        Zombie_Military,        // 军人（斧头）
        Zombie_Police,          // 警察（警棍）
        Zombie_RiotCop,         // 防暴警察（警棍）
        Zombie_Roadworker,      // 路政工人（铁棍）
        Zombie_Prisoner,        // 囚犯（匕首）
        Zombie_Punk,            // 朋克（刀）
        
        // 其他
        Zombie_Mother,
        Zombie_Paramedic,
        Zombie_Patient,
        Zombie_SchoolBoy,
        Zombie_ShopKeeper_Female,
        Zombie_ShopKeeper_Male,
        Zombie_Son,
        Zombie_SummerGirl,
        Zombie_Tourist,
        Zombie_Underwear,
    }

    /// <summary>
    /// 敌人武器类型
    /// </summary>
    public enum EnemyWeaponType
    {
        None,           // 无武器
        Axe,            // 斧头
        Bar,            // 铁棍
        Knife,          // 匕首
        Cleaver,        // 菜刀
        Scissors,       // 剪刀
    }

    /// <summary>
    /// 掉落物品配置
    /// </summary>
    [System.Serializable]
    public class DropItem
    {
        public string itemID;               // 物品ID
        [Range(0f, 1f)]
        public float dropChance = 0.1f;     // 掉落概率
        public int minCount = 1;            // 最小数量
        public int maxCount = 1;            // 最大数量
        public bool isGuaranteed = false;   // 是否保证掉落
    }

    /// <summary>
    /// 敌人配置 ScriptableObject
    /// </summary>
    [CreateAssetMenu(fileName = "EnemyConfig_", menuName = "Spider/Configs/EnemyConfig", order = 2)]
    public class EnemyConfig : ScriptableObject
    {
        [Header("基础信息")]
        public string enemyID;                      // 敌人唯一ID
        public string enemyName;                    // 敌人名称
        public EnemyType enemyType;                 // 敌人类型
        public Sprite enemyIcon;                    // 敌人图标
        
        [Header("模型配置")]
        public GameObject prefab;                   // 敌人预制体
        public bool hasWeapon = false;              // 是否有武器
        public EnemyWeaponType weaponType;          // 武器类型
        public GameObject weaponModel;              // 武器模型（需要绑定到 Hand_R）

        [Header("动画配置")]
        [Tooltip("有武器使用 KnifeAnimator，无武器使用 NoWeaponAnimator")]
        public RuntimeAnimatorController animatorController;

        [Header("基础属性")]
        [Range(10, 500)]
        public int maxHealth = 100;                 // 最大生命值
        [Range(5, 100)]
        public int damage = 10;                     // 攻击伤害
        [Range(1f, 10f)]
        public float moveSpeed = 3f;                // 移动速度
        [Range(1f, 10f)]
        public float attackSpeed = 1f;              // 攻击速度（每秒攻击次数）

        [Header("AI配置")]
        [Range(1f, 30f)]
        public float detectionRange = 15f;          // 检测范围
        [Range(0.5f, 5f)]
        public float attackRange = 2f;              // 攻击范围
        [Range(0.1f, 2f)]
        public float aiUpdateInterval = 0.5f;       // AI更新间隔（优化性能）
        public bool canRunToPlayer = true;          // 是否会跑向玩家

        [Header("掉落配置")]
        public List<DropItem> dropTable = new List<DropItem>();
        [Range(0, 100)]
        public int expReward = 10;                  // 击杀经验奖励
        [Range(0, 100)]
        public int goldReward = 5;                  // 击杀金币奖励

        [Header("特殊配置")]
        public bool isBoss = false;                 // 是否为Boss
        public float bossHealthMultiplier = 5f;     // Boss生命倍率
        public float bossDamageMultiplier = 2f;     // Boss伤害倍率

        /// <summary>
        /// 获取实际生命值（考虑Boss倍率）
        /// </summary>
        public int GetActualHealth()
        {
            if (isBoss)
            {
                return Mathf.RoundToInt(maxHealth * bossHealthMultiplier);
            }
            return maxHealth;
        }

        /// <summary>
        /// 获取实际伤害（考虑Boss倍率）
        /// </summary>
        public int GetActualDamage()
        {
            if (isBoss)
            {
                return Mathf.RoundToInt(damage * bossDamageMultiplier);
            }
            return damage;
        }

        /// <summary>
        /// 计算攻击间隔
        /// </summary>
        public float GetAttackInterval()
        {
            return 1f / attackSpeed;
        }

        /// <summary>
        /// 生成掉落物品
        /// </summary>
        public List<(string itemID, int count)> GenerateDrops()
        {
            List<(string, int)> drops = new List<(string, int)>();

            foreach (var dropItem in dropTable)
            {
                // 检查是否掉落
                if (dropItem.isGuaranteed || Random.value <= dropItem.dropChance)
                {
                    int count = Random.Range(dropItem.minCount, dropItem.maxCount + 1);
                    drops.Add((dropItem.itemID, count));
                }
            }

            return drops;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            // 自动设置 enemyID
            if (string.IsNullOrEmpty(enemyID))
            {
                enemyID = enemyType.ToString();
            }

            // 自动设置 enemyName
            if (string.IsNullOrEmpty(enemyName))
            {
                enemyName = enemyType.ToString().Replace("_", " ");
            }

            // 根据是否有武器设置攻击范围
            if (hasWeapon)
            {
                if (attackRange < 1.5f) attackRange = 2f;
            }
            else
            {
                if (attackRange > 1.5f) attackRange = 1f;
            }
        }
#endif
    }
}