using UnityEngine;

namespace Spider.Model
{
    /// <summary>
    /// 武器属性计算器
    /// 处理武器基础属性和英雄加成的计算
    /// </summary>
    public static class WeaponStatsCalculator
    {
        /// <summary>
        /// 计算应用英雄加成后的武器属性
        /// </summary>
        /// <param name="weaponConfig">武器配置</param>
        /// <param name="heroBonus">英雄武器加成配置（可为null）</param>
        /// <returns>最终武器属性</returns>
        public static WeaponStats CalculateStats(WeaponConfig weaponConfig, HeroWeaponBonus heroBonus = null)
        {
            if (weaponConfig == null)
            {
                Debug.LogError("[WeaponStatsCalculator] WeaponConfig is null");
                return default;
            }

            // 创建基础属性
            WeaponStats stats = WeaponStats.FromConfig(weaponConfig);

            // 如果有英雄加成，应用加成
            if (heroBonus != null)
            {
                var modifier = heroBonus.GetModifier(weaponConfig.weaponType);
                if (modifier != null)
                {
                    stats.ApplyHeroBonus(modifier);
                }
            }

            return stats;
        }

        /// <summary>
        /// 计算武器对玩家移速的实际影响
        /// </summary>
        /// <param name="baseSpeed">玩家基础移速</param>
        /// <param name="weaponStats">武器属性</param>
        /// <returns>实际移速</returns>
        public static float CalculateActualMoveSpeed(float baseSpeed, WeaponStats weaponStats)
        {
            // 移速削减是百分比
            float speedMultiplier = 1f - (weaponStats.moveSpeedPenalty / 100f);
            return baseSpeed * speedMultiplier;
        }

        /// <summary>
        /// 获取武器属性的详细描述（用于UI显示）
        /// </summary>
        public static string GetStatsDescription(WeaponStats stats, WeaponStats baseStats)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            
            sb.AppendLine($"伤害: {stats.damage}{GetDiffText(stats.damage, baseStats.damage)}");
            sb.AppendLine($"射速: {stats.fireRate:F1}{GetDiffText(stats.fireRate, baseStats.fireRate)}");
            sb.AppendLine($"便携度: {stats.portable}{GetDiffText(stats.portable, baseStats.portable)}");
            sb.AppendLine($"稳定性: {stats.stability}{GetDiffText(stats.stability, baseStats.stability)}");
            sb.AppendLine($"换弹时间: {stats.reloadTime:F1}s{GetDiffText(stats.reloadTime, baseStats.reloadTime, true)}");
            sb.AppendLine($"移速削减: {stats.moveSpeedPenalty:F0}%{GetDiffText(stats.moveSpeedPenalty, baseStats.moveSpeedPenalty, true)}");
            
            return sb.ToString();
        }

        private static string GetDiffText(float current, float original, bool inverse = false)
        {
            if (Mathf.Approximately(current, original))
                return "";

            float diff = current - original;
            string sign = diff > 0 ? "+" : "";
            string color = inverse ? (diff > 0 ? "red" : "green") : (diff > 0 ? "green" : "red");
            
            return $" <color={color}>({sign}{diff:F0})</color>";
        }

        private static string GetDiffText(int current, int original, bool inverse = false)
        {
            if (current == original)
                return "";

            int diff = current - original;
            string sign = diff > 0 ? "+" : "";
            string color = inverse ? (diff > 0 ? "red" : "green") : (diff > 0 ? "green" : "red");
            
            return $" <color={color}>({sign}{diff})</color>";
        }
    }
}