using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spider.Controller.Weapon
{
    /// <summary>
    /// 可伤害接口
    /// 所有可被武器伤害的物体都应实现此接口
    /// </summary>
    public interface IDamageable
    {
        /// <summary>
        /// 收到伤害
        /// </summary>
        /// <param name="damage"></param>
        /// <param name="hitPoint">命中点</param>
        /// <param name="hitDirection">命中方向</param>
        void TakeDamage(int damage,Vector3 hitPoint, Vector3 hitDirection);

    }
}