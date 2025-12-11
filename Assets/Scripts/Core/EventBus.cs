using Spider.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spider.Core
{
    /// <summary>
    /// 事件总线系统
    /// 用于解耦各模块间的通信，基于发布-订阅模式
    /// </summary>
    public class EventBus : MonoSingleton<EventBus>
    {
        // 事件字典：存储事件类型和对应的回调列表
        private Dictionary<GameEventType, List<Action<object>>> eventDict = new Dictionary<GameEventType, List<Action<object>>>();

        // 用于统计和调试
        private Dictionary<GameEventType, int> eventCallCount = new Dictionary<GameEventType, int>();

        protected override void Awake()
        {
            base.Awake();
            Debug.Log("[EventBus] Initialized");
        }

        /// <summary>
        /// 订阅事件
        /// </summary>
        /// <param name="eventType">事件类型</param>
        /// <param name="callback">回调函数</param>
        public void Subscribe(GameEventType eventType, Action<object> callback)
        {
            if (callback == null)
            {
                Debug.LogWarning($"[EventBus] Trying to subscribe with null callback for {eventType}");
                return;
            }

            if (!eventDict.ContainsKey(eventType))
            {
                eventDict[eventType] = new List<Action<object>>();
            }

            if (!eventDict[eventType].Contains(callback))
            {
                eventDict[eventType].Add(callback);
                Debug.Log($"[EventBus] Subscribed to {eventType}. Total subscribers: {eventDict[eventType].Count}");
            }
        }

        /// <summary>
        /// 取消订阅事件
        /// </summary>
        /// <param name="eventType">事件类型</param>
        /// <param name="callback">回调函数</param>
        public void Unsubscribe(GameEventType eventType, Action<object> callback)
        {
            if (callback == null)
            {
                Debug.LogWarning($"[EventBus] Trying to unsubscribe with null callback for {eventType}");
                return;
            }

            if (eventDict.ContainsKey(eventType))
            {
                eventDict[eventType].Remove(callback);
                Debug.Log($"[EventBus] Unsubscribed from {eventType}. Remaining subscribers: {eventDict[eventType].Count}");

                // 如果没有订阅者了，移除这个键
                if (eventDict[eventType].Count == 0)
                {
                    eventDict.Remove(eventType);
                }
            }
        }

        /// <summary>
        /// 发布事件
        /// </summary>
        /// <param name="eventType">事件类型</param>
        /// <param name="data">事件数据</param>
        public void Publish(GameEventType eventType, object data = null)
        {
            // 统计调用次数
            if (!eventCallCount.ContainsKey(eventType))
            {
                eventCallCount[eventType] = 0;
            }
            eventCallCount[eventType]++;

            if (!eventDict.ContainsKey(eventType))
            {
                Debug.Log($"[EventBus] No subscribers for {eventType}");
                return;
            }

            // 创建回调列表的副本，避免在遍历时修改列表
            List<Action<object>> callbacks = new List<Action<object>>(eventDict[eventType]);

            Debug.Log($"[EventBus] Publishing {eventType} to {callbacks.Count} subscribers");

            foreach (var callback in callbacks)
            {
                try
                {
                    callback?.Invoke(data);
                }
                catch (Exception e)
                {
                    Debug.LogError($"[EventBus] Error invoking callback for {eventType}: {e.Message}\n{e.StackTrace}");
                }
            }
        }

        /// <summary>
        /// 清空所有订阅
        /// </summary>
        public void ClearAll()
        {
            eventDict.Clear();
            eventCallCount.Clear();
            Debug.Log("[EventBus] Cleared all subscriptions");
        }

        /// <summary>
        /// 清空指定事件的所有订阅
        /// </summary>
        public void ClearEvent(GameEventType eventType)
        {
            if (eventDict.ContainsKey(eventType))
            {
                int count = eventDict[eventType].Count;
                eventDict.Remove(eventType);
                Debug.Log($"[EventBus] Cleared {count} subscriptions for {eventType}");
            }
        }

        /// <summary>
        /// 获取指定事件的订阅数量
        /// </summary>
        public int GetSubscriberCount(GameEventType eventType)
        {
            return eventDict.ContainsKey(eventType) ? eventDict[eventType].Count : 0;
        }

        /// <summary>
        /// 获取事件调用统计
        /// </summary>
        public Dictionary<GameEventType, int> GetEventStats()
        {
            return new Dictionary<GameEventType, int>(eventCallCount);
        }

        /// <summary>
        /// 打印事件统计信息
        /// </summary>
        public void PrintStats()
        {
            Debug.Log("===== EventBus Statistics =====");
            foreach (var kvp in eventCallCount)
            {
                Debug.Log($"{kvp.Key}: {kvp.Value} calls");
            }
            Debug.Log($"Total active subscriptions: {eventDict.Count}");
        }
    }

    // ===== 事件数据类定义 =====

    /// <summary>
    /// 玩家受伤事件数据
    /// </summary>
    public class PlayerDamageEventData
    {
        public int damage;
        public int currentHealth;
        public int maxHealth;
    }

    /// <summary>
    /// 敌人被杀事件数据
    /// </summary>
    public class EnemyKillEventData
    {
        public string enemyID;
        public Vector3 position;
        public int expReward;
        public int goldReward;
    }

    /// <summary>
    /// 物品拾取事件数据
    /// </summary>
    public class ItemPickupEventData
    {
        public string itemID;
        public int count;
    }

    /// <summary>
    /// 任务完成事件数据
    /// </summary>
    public class QuestCompletedEventData
    {
        public string questID;
        public int expReward;
        public int goldReward;
    }
}