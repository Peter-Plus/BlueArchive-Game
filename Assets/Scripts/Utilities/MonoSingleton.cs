using UnityEngine;

namespace Spider.Utilities
{
    /// <summary>
    /// MonoBehaviour 单例基类
    /// 适用于需要挂载到 GameObject 上的管理器类
    /// </summary>
    public class MonoSingleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        private static T _instance;
        private static object _lock = new object();
        private static bool _applicationIsQuitting = false;

        public static T Instance
        {
            get
            {
                if(_applicationIsQuitting)
                {
                    Debug.LogWarning($"[MonoSingleton] Instance of {typeof(T)} already destroyed.Returning null");
                    return null;
                }
                lock(_lock)
                {
                    if(_instance == null)
                    {
                        //尝试在场景中查找现有实例
                        _instance = FindObjectOfType<T>();
                        if(_instance == null)
                        {
                            //创建新的 GameObject 并附加组件
                            GameObject singletonObject = new GameObject($"[Singleton] {typeof(T).Name}");
                            _instance = singletonObject.AddComponent<T>();
                            DontDestroyOnLoad(singletonObject);
                        }
                        else
                        {
                            Debug.Log($"[MonoSingleton] Using existing instance of {typeof(T)} found in scene.");
                        }
                    }
                    return _instance;
                }
            }
        }

        protected virtual void Awake()
        {
            if(_instance == null)
            {
                _instance =this as T;
                DontDestroyOnLoad(gameObject);
            }
            else if(_instance != this)
            {
                Debug.LogWarning($"[MonoSingleton] Another instance of {typeof(T)} already exists. Destroying this one.");
                Destroy(gameObject);
            }
        }

        protected virtual void OnApplicationQuit()
        {
            _applicationIsQuitting = true;
        }

        protected virtual void OnDestroy()
        {
            if(_instance == this)
            {
                _instance = null;
            }
        }
    }
}