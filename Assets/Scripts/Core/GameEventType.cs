namespace Spider.Core
{
    /// <summary>
    /// 游戏事件类型枚举
    /// </summary>
    public enum GameEventType
    {
        // ===== 玩家事件 =====
        PlayerSpawned,              // 玩家生成
        PlayerDamaged,              // 玩家受伤
        PlayerHealed,               // 玩家治疗
        PlayerDied,                 // 玩家死亡
        PlayerRevived,              // 玩家复活
        PlayerLevelUp,              // 玩家升级
        PlayerExpChanged,           // 玩家经验变化
        PlayerStaminaChanged,       // 玩家体力变化

        // ===== 武器事件 =====
        WeaponChanged,              // 武器切换
        WeaponFired,                // 武器开火
        WeaponReloading,            // 武器换弹
        WeaponReloaded,             // 武器换弹完成
        WeaponRecoil,               // 武器后坐力
        AmmoChanged,                // 弹药变化

        // ===== 敌人事件 =====
        EnemySpawned,               // 敌人生成
        EnemyDamaged,               // 敌人受伤
        EnemyKilled,                // 敌人击杀
        EnemyWaveCleared,           // 敌人波次清除
        BossSpawned,                // Boss生成
        BossDied,                   // Boss死亡

        // ===== 物品事件 =====
        ItemPicked,                 // 物品拾取
        ItemDropped,                // 物品丢弃
        ItemUsed,                   // 物品使用
        InventoryChanged,           // 背包变化
        BackpackCapacityChanged,    // 背包容量变化

        // ===== 任务事件 =====
        QuestAccepted,              // 任务接受
        QuestProgressUpdated,       // 任务进度更新
        QuestCompleted,             // 任务完成
        QuestFailed,                // 任务失败

        // ===== 成就事件 =====
        AchievementUnlocked,        // 成就解锁
        AchievementProgressUpdated, // 成就进度更新

        // ===== UI事件 =====
        RedDotUpdate,               // 红点更新
        PanelOpened,                // 面板打开
        PanelClosed,                // 面板关闭
        NotificationShown,          // 通知显示

        // ===== 网络事件 =====
        PlayerJoinedRoom,           // 玩家加入房间
        PlayerLeftRoom,             // 玩家离开房间
        RoomCreated,                // 房间创建
        RoomClosed,                 // 房间关闭
        MatchmakingStarted,         // 匹配开始
        MatchmakingCompleted,       // 匹配完成

        // ===== 关卡事件 =====
        DungeonEntered,             // 进入地牢
        DungeonAreaChanged,         // 地牢区域切换
        DoorOpened,                 // 门打开
        DoorLocked,                 // 门锁定
        BattleStarted,              // 战斗开始
        BattleEnded,                // 战斗结束
        VictoryAchieved,            // 胜利达成
        DefeatOccurred,             // 失败发生

        // ===== 商店事件 =====
        ItemPurchased,              // 物品购买
        ItemSold,                   // 物品出售
        ShopRefreshed,              // 商店刷新

        // ===== 社交事件 =====
        FriendRequestSent,          // 好友请求发送
        FriendRequestReceived,      // 好友请求接收
        FriendAdded,                // 好友添加
        FriendRemoved,              // 好友移除
        ChatMessageReceived,        // 聊天消息接收

        // ===== 系统事件 =====
        GamePaused,                 // 游戏暂停
        GameResumed,                // 游戏继续
        SettingsChanged,            // 设置改变
        SaveCompleted,              // 保存完成
        LoadCompleted,              // 加载完成
    }
}