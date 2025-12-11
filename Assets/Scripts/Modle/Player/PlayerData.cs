using UnityEngine;

namespace Spider.Model
{
    /// <summary>
    /// 玩家数据模型
    /// 存储玩家的运行时数据
    /// </summary>
    [System.Serializable]
    public class PlayerData
    {
        // ===== 基础信息 =====
        public string playerID;
        public string playerName;
        public int level;
        public int currentExp;
        public int maxExp;

        // ===== 属性 =====
        public int maxHealth = 100;
        public int currentHealth = 100;
        public float maxStamina = 100f;
        public float currentStamina = 100f;
        public int defense = 0;
        public float moveSpeed = 5f;
        public int attackPower = 10;

        // ===== 货币 =====
        public int gold = 0;
        public int diamond = 0;

        // ===== 属性访问器（兼容性） =====
        public int CurrentHealth
        {
            get => currentHealth;
            set => currentHealth = Mathf.Clamp(value, 0, maxHealth);
        }

        public int MaxHealth
        {
            get => maxHealth;
            set => maxHealth = value;
        }

        public float CurrentStamina
        {
            get => currentStamina;
            set => currentStamina = Mathf.Clamp(value, 0, maxStamina);
        }

        public float MaxStamina
        {
            get => maxStamina;
            set => maxStamina = value;
        }

        // ===== 构造函数 =====
        public PlayerData()
        {
            playerID = System.Guid.NewGuid().ToString();
            playerName = "Player";
            level = 1;
            currentExp = 0;
            maxExp = 800;
            currentHealth = maxHealth;
            currentStamina = maxStamina;
        }

        /// <summary>
        /// 获取下一级所需经验
        /// </summary>
        public int GetRequiredExpForNextLevel()
        {
            return 800 + (level - 1) * 200;
        }

        /// <summary>
        /// 添加经验
        /// </summary>
        public bool AddExp(int exp)
        {
            currentExp += exp;
            bool leveledUp = false;

            while (currentExp >= maxExp)
            {
                currentExp -= maxExp;
                level++;
                maxExp = GetRequiredExpForNextLevel();
                leveledUp = true;
            }

            return leveledUp;
        }

        /// <summary>
        /// 受到伤害
        /// </summary>
        public int TakeDamage(int damage)
        {
            // 计算实际伤害（考虑防御）
            int actualDamage = Mathf.Max(1, damage - defense);
            currentHealth = Mathf.Max(0, currentHealth - actualDamage);
            return actualDamage;
        }

        /// <summary>
        /// 治疗
        /// </summary>
        public int Heal(int amount)
        {
            int oldHealth = currentHealth;
            currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
            return currentHealth - oldHealth;
        }

        /// <summary>
        /// 消耗体力
        /// </summary>
        public bool ConsumeStamina(float amount)
        {
            if (currentStamina >= amount)
            {
                currentStamina -= amount;
                return true;
            }
            return false;
        }

        /// <summary>
        /// 恢复体力
        /// </summary>
        public void RestoreStamina(float amount)
        {
            currentStamina = Mathf.Min(maxStamina, currentStamina + amount);
        }

        /// <summary>
        /// 是否存活
        /// </summary>
        public bool IsAlive()
        {
            return currentHealth > 0;
        }

        /// <summary>
        /// 添加金币
        /// </summary>
        public void AddGold(int amount)
        {
            gold += amount;
        }

        /// <summary>
        /// 消耗金币
        /// </summary>
        public bool SpendGold(int amount)
        {
            if (gold >= amount)
            {
                gold -= amount;
                return true;
            }
            return false;
        }

        /// <summary>
        /// 添加钻石
        /// </summary>
        public void AddDiamond(int amount)
        {
            diamond += amount;
        }

        /// <summary>
        /// 消耗钻石
        /// </summary>
        public bool SpendDiamond(int amount)
        {
            if (diamond >= amount)
            {
                diamond -= amount;
                return true;
            }
            return false;
        }
    }

    /// <summary>
    /// 玩家状态枚举
    /// </summary>
    public enum PlayerState
    {
        Idle,           // 待机
        Moving,         // 移动
        Jumping,        // 跳跃
        Shooting,       // 射击
        Reloading,      // 换弹
        UsingItem,      // 使用物品
        Hurt,           // 受伤
        Dead,           // 死亡
        Reviving,       // 复活中
    }
}