using System.Collections.Generic;
using UnityEngine;
using Spider.Utilities;

namespace Spider.Core
{
    /// <summary>
    /// 对象池管理器
    /// 用于管理频繁创建和销毁的对象，如敌人、子弹、特效等
    /// </summary>
    public class ObjectPoolManager : MonoSingleton<ObjectPoolManager>
    {
        /// <summary>
        /// 对象池配置
        /// </summary>
        [System.Serializable]
        public class PoolConfig
        {
            public string poolKey;          // 池键名
            public GameObject prefab;       // 预制体
            public int initialSize;         // 初始大小
            public int maxSize;             // 最大大小（0表示无限制）
            public Transform parent;        // 父节点（用于组织层级）
        }

        /// <summary>
        /// 对象池类
        /// </summary>
        private class ObjectPool
        {
            public string poolKey;
            public GameObject prefab;
            public int maxSize;// 最大容量（0表示无限制）
            public Transform parent;// 池对象的父节点
            public Queue<GameObject> availableObjects;// 可用对象队列
            public List<GameObject> activeObjects;// 活跃对象列表

            public ObjectPool(string key, GameObject prefab, int initialSize, int maxSize, Transform parent)
            {
                this.poolKey = key;
                this.prefab = prefab;
                this.maxSize = maxSize;
                this.parent = parent;
                this.availableObjects = new Queue<GameObject>();
                this.activeObjects = new List<GameObject>();

                // 预创建对象
                for (int i = 0; i < initialSize; i++)
                {
                    GameObject obj = CreateNewObject();
                    availableObjects.Enqueue(obj);
                }
            }

            private GameObject CreateNewObject()
            {
                GameObject obj = GameObject.Instantiate(prefab, parent);
                obj.SetActive(false);

                // 添加 PooledObject 组件
                PooledObject pooledObj = obj.GetOrAddComponent<PooledObject>();
                pooledObj.poolKey = poolKey;

                return obj;
            }

            // 生成对象
            public GameObject Spawn(Vector3 position, Quaternion rotation)
            {
                GameObject obj;

                if (availableObjects.Count > 0)
                {
                    obj = availableObjects.Dequeue();
                }
                else
                {
                    // 检查是否达到最大容量
                    if (maxSize > 0 && activeObjects.Count >= maxSize)
                    {
                        Debug.LogWarning($"[ObjectPool] Pool '{poolKey}' reached max size {maxSize}. Reusing oldest object.");
                        obj = activeObjects[0];
                        activeObjects.RemoveAt(0);

                        // 触发回收事件
                        PooledObject pooledObj = obj.GetComponent<PooledObject>();
                        pooledObj?.OnRecycle();
                    }
                    else
                    {
                        obj = CreateNewObject();
                    }
                }

                obj.transform.position = position;
                obj.transform.rotation = rotation;
                obj.SetActive(true);
                activeObjects.Add(obj);

                // 触发生成事件
                PooledObject pooled = obj.GetComponent<PooledObject>();
                pooled?.OnSpawn();

                return obj;
            }

            // 回收对象
            public void Recycle(GameObject obj)
            {
                if (!activeObjects.Contains(obj))
                {
                    Debug.LogWarning($"[ObjectPool] Trying to recycle object that is not active in pool '{poolKey}'");
                    return;
                }

                activeObjects.Remove(obj);

                // 触发回收事件
                PooledObject pooled = obj.GetComponent<PooledObject>();
                pooled?.OnRecycle();

                obj.SetActive(false);
                obj.transform.SetParent(parent);
                availableObjects.Enqueue(obj);
            }

            // 清空池
            public void Clear()
            {
                foreach (var obj in activeObjects)
                {
                    if (obj != null)
                    {
                        GameObject.Destroy(obj);
                    }
                }
                activeObjects.Clear();

                while (availableObjects.Count > 0)
                {
                    GameObject obj = availableObjects.Dequeue();
                    if (obj != null)
                    {
                        GameObject.Destroy(obj);
                    }
                }
            }

            public int GetActiveCount() => activeObjects.Count;
            public int GetAvailableCount() => availableObjects.Count;
            public int GetTotalCount() => activeObjects.Count + availableObjects.Count;
        }

        // 对象池字典
        private Dictionary<string, ObjectPool> pools = new Dictionary<string, ObjectPool>();

        // 根节点
        private Transform poolRoot;

        protected override void Awake()
        {
            base.Awake();

            // 创建池根节点
            poolRoot = new GameObject("ObjectPools").transform;
            poolRoot.SetParent(transform);
        }

        /// <summary>
        /// 创建对象池
        /// </summary>
        public void CreatePool(string poolKey, GameObject prefab, int initialSize = 10, int maxSize = 0)
        {
            if (pools.ContainsKey(poolKey))
            {
                Debug.LogWarning($"[ObjectPoolManager] Pool '{poolKey}' already exists");
                return;
            }

            // 创建池的父节点
            Transform parent = new GameObject($"Pool_{poolKey}").transform;
            parent.SetParent(poolRoot);

            ObjectPool pool = new ObjectPool(poolKey, prefab, initialSize, maxSize, parent);
            pools[poolKey] = pool;

            Debug.Log($"[ObjectPoolManager] Created pool '{poolKey}' with initial size {initialSize}");
        }

        /// <summary>
        /// 创建对象池（使用配置）
        /// </summary>
        public void CreatePool(PoolConfig config)
        {
            Transform parent = config.parent;
            if (parent == null)
            {
                parent = new GameObject($"Pool_{config.poolKey}").transform;
                parent.SetParent(poolRoot);
            }

            if (pools.ContainsKey(config.poolKey))
            {
                Debug.LogWarning($"[ObjectPoolManager] Pool '{config.poolKey}' already exists");
                return;
            }

            ObjectPool pool = new ObjectPool(config.poolKey, config.prefab, config.initialSize, config.maxSize, parent);
            pools[config.poolKey] = pool;

            Debug.Log($"[ObjectPoolManager] Created pool '{config.poolKey}' with initial size {config.initialSize}");
        }

        /// <summary>
        /// 生成对象
        /// </summary>
        public GameObject Spawn(string poolKey, Vector3 position, Quaternion rotation)
        {
            if (!pools.ContainsKey(poolKey))
            {
                Debug.LogError($"[ObjectPoolManager] Pool '{poolKey}' does not exist. Call CreatePool first.");
                return null;
            }

            return pools[poolKey].Spawn(position, rotation);
        }

        /// <summary>
        /// 生成对象（默认位置和旋转）
        /// </summary>
        public GameObject Spawn(string poolKey)
        {
            return Spawn(poolKey, Vector3.zero, Quaternion.identity);
        }

        /// <summary>
        /// 回收对象
        /// </summary>
        public void Recycle(string poolKey, GameObject obj)
        {
            if (!pools.ContainsKey(poolKey))
            {
                Debug.LogError($"[ObjectPoolManager] Pool '{poolKey}' does not exist");
                return;
            }

            pools[poolKey].Recycle(obj);
        }

        /// <summary>
        /// 回收对象（自动检测池）
        /// </summary>
        public void Recycle(GameObject obj)
        {
            PooledObject pooled = obj.GetComponent<PooledObject>();
            if (pooled == null)
            {
                Debug.LogError($"[ObjectPoolManager] Object {obj.name} does not have PooledObject component");
                return;
            }

            Recycle(pooled.poolKey, obj);
        }

        /// <summary>
        /// 延迟回收对象
        /// </summary>
        public void RecycleDelayed(string poolKey, GameObject obj, float delay)
        {
            StartCoroutine(RecycleDelayedCoroutine(poolKey, obj, delay));
        }

        private System.Collections.IEnumerator RecycleDelayedCoroutine(string poolKey, GameObject obj, float delay)
        {
            yield return new UnityEngine.WaitForSeconds(delay);
            Recycle(poolKey, obj);
        }

        /// <summary>
        /// 清空指定池
        /// </summary>
        public void ClearPool(string poolKey)
        {
            if (!pools.ContainsKey(poolKey))
            {
                Debug.LogWarning($"[ObjectPoolManager] Pool '{poolKey}' does not exist");
                return;
            }

            pools[poolKey].Clear();
            pools.Remove(poolKey);
            Debug.Log($"[ObjectPoolManager] Cleared pool '{poolKey}'");
        }

        /// <summary>
        /// 清空所有池
        /// </summary>
        public void ClearAllPools()
        {
            foreach (var pool in pools.Values)
            {
                pool.Clear();
            }
            pools.Clear();
            Debug.Log("[ObjectPoolManager] Cleared all pools");
        }

        /// <summary>
        /// 获取池的统计信息
        /// </summary>
        public string GetPoolStats(string poolKey)
        {
            if (!pools.ContainsKey(poolKey))
            {
                return $"Pool '{poolKey}' does not exist";
            }

            ObjectPool pool = pools[poolKey];
            return $"Pool '{poolKey}': Active={pool.GetActiveCount()}, Available={pool.GetAvailableCount()}, Total={pool.GetTotalCount()}";
        }

        /// <summary>
        /// 预热对象池
        /// </summary>
        public void WarmupPool(string poolKey, int count)
        {
            if (!pools.ContainsKey(poolKey))
            {
                Debug.LogError($"[ObjectPoolManager] Pool '{poolKey}' does not exist");
                return;
            }

            List<GameObject> tempObjects = new List<GameObject>();
            for (int i = 0; i < count; i++)
            {
                GameObject obj = Spawn(poolKey);
                tempObjects.Add(obj);
            }

            foreach (var obj in tempObjects)
            {
                Recycle(poolKey, obj);
            }

            Debug.Log($"[ObjectPoolManager] Warmed up pool '{poolKey}' with {count} objects");
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            ClearAllPools();
        }

#if UNITY_EDITOR
        [ContextMenu("Print All Pool Stats")]
        private void PrintAllPoolStats()
        {
            foreach (var kvp in pools)
            {
                Debug.Log(GetPoolStats(kvp.Key));
            }
        }
#endif
    }

    /// <summary>
    /// 池化对象组件
    /// 附加到对象池中的对象上，用于标识和管理
    /// </summary>
    public class PooledObject : MonoBehaviour
    {
        [HideInInspector] public string poolKey;

        // 生成时回调
        public System.Action onSpawn;
        // 回收时回调
        public System.Action onRecycle;

        public void OnSpawn()
        {
            onSpawn?.Invoke();
        }

        public void OnRecycle()
        {
            onRecycle?.Invoke();
        }

        /// <summary>
        /// 自动回收（从对象本身调用）
        /// </summary>
        public void RecycleSelf()
        {
            ObjectPoolManager.Instance.Recycle(this.gameObject);
        }

        /// <summary>
        /// 延迟自动回收
        /// </summary>
        public void RecycleSelfDelayed(float delay)
        {
            ObjectPoolManager.Instance.RecycleDelayed(poolKey, this.gameObject, delay);
        }
    }
}