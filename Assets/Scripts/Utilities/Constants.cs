namespace Spider.Utilities
{
    /// <summary>
    /// 游戏常量定义
    /// </summary>
    public static class GameConstants
    {
        // ===== 玩家相关 =====
        public const int DEFAULT_BACKPACK_CAPACITY = 30;
        public const int LEVEL2_BACKPACK_CAPACITY = 35;
        public const int LEVEL3_BACKPACK_CAPACITY = 45;
        public const int BASE_EXP_REQUIREMENT = 800;
        public const int EXP_INCREMENT_PER_LEVEL = 200;

        // ===== 武器相关 =====
        public const int MAIN_WEAPON_SIZE = 10;
        public const int SECONDARY_WEAPON_SIZE = 5;
        public const int MELEE_WEAPON_SIZE = 4;
        public const int THROWABLE_SIZE = 3;

        // ===== 弹药相关 =====
        public const int AMMO_9MM_SIZE = 2;
        public const int AMMO_556_SIZE = 2;
        public const int AMMO_762_SIZE = 2;
        public const int AMMO_12GAUGE_SIZE = 2;

        // ===== 消耗品相关 =====
        public const int HEALTH_POTION_SIZE = 1;//1 个血瓶占 1 个格子
        public const int ADRENALINE_SIZE = 1;// 1 个肾上腺素占 1 个格子 adrenaline
        public const int FIRST_AID_KIT_SIZE = 2;// 1 个急救包占 2 个格子
        public const int BODY_ARMOR_SIZE = 2;// 1 件防弹衣占 2 个格子
        public const int HELMET_SIZE = 1;// 1 个头盔占 1 个格子
        public const int MAGNETIC_ENERGY_SIZE = 2;// 1 个磁能占 2 个格子

        // ===== 场景相关 =====
        public const float ENTRANCE_WAIT_TIME = 30f;// 进入场景等待时间，单位秒
        public const int MAX_TEAM_SIZE = 4;// 最大队伍人数

        // ===== 动画参数 =====
        public static class AnimParams
        {
            public const string IS_MOVING = "IsMoving";
            public const string MOVE_SPEED = "MoveSpeed";
            public const string IS_JUMPING = "IsJumping";
            public const string IS_SHOOTING = "IsShooting";
            public const string RELOAD = "Reload";
            public const string GET_HIT = "GetHit";
            public const string DIE = "Die";
            public const string HORIZONTAL = "Horizontal";
            public const string VERTICAL = "Vertical";
        }

        // ===== 图层定义 =====
        public static class Layers
        {
            public const string PLAYER = "Player";
            public const string ENEMY = "Enemy";
            public const string GROUND = "Ground";
            public const string ITEM = "Item";
            public const string OBSTACLE = "Obstacle";
        }

        // ===== 标签定义 =====
        public static class Tags
        {
            public const string PLAYER = "Player";
            public const string ENEMY = "Enemy";
            public const string WEAPON = "Weapon";
            public const string ITEM = "Item";
        }

        // ===== 路径定义 =====
        public static class Paths
        {
            public const string SAVE_FILE = "PlayerSave.json";// 保存文件路径
            public const string CONFIG_PATH = "Configs/";// 配置文件根路径
            public const string WEAPON_CONFIG_PATH = "Configs/Weapons/";// 武器配置文件路径
            public const string ENEMY_CONFIG_PATH = "Configs/Enemies/";
            public const string ITEM_CONFIG_PATH = "Configs/Items/";
            public const string DUNGEON_CONFIG_PATH = "Configs/Dungeons/";
        }

        // ===== Addressable 地址 =====
        public static class AddressableKeys
        {
            public const string HERO_DEFAULT = "HeroDefault";// 默认英雄角色地址
            public const string WEAPON_PREFIX = "Weapon_";// 武器地址前缀
            public const string ENEMY_PREFIX = "Enemy_";// 敌人地址前缀
            public const string EFFECT_PREFIX = "VFX_";// 特效地址前缀
            public const string UI_PREFIX = "UI_";
        }
    }

    /// <summary>
    /// 扩展方法
    /// </summary>
    public static class Extensions
    {
        /// <summary>
        /// 安全获取组件，如果没有则添加
        /// </summary>
        public static T GetOrAddComponent<T>(this UnityEngine.GameObject go) where T : UnityEngine.Component
        {
            T component = go.GetComponent<T>();
            if (component == null)
            {
                component = go.AddComponent<T>();
            }
            return component;
        }

        /// <summary>
        /// 递归查找子对象
        /// </summary>
        public static UnityEngine.Transform FindDeepChild(this UnityEngine.Transform parent, string childName)
        {
            UnityEngine.Transform result = parent.Find(childName);
            if (result != null)
                return result;

            foreach (UnityEngine.Transform child in parent)
            {
                result = child.FindDeepChild(childName);
                if (result != null)
                    return result;
            }

            return null;
        }

        /// <summary>
        /// 设置 Layer 递归
        /// </summary>
        public static void SetLayerRecursively(this UnityEngine.GameObject go, int layer)
        {
            go.layer = layer;
            foreach (UnityEngine.Transform child in go.transform)
            {
                child.gameObject.SetLayerRecursively(layer);
            }
        }
    }
}