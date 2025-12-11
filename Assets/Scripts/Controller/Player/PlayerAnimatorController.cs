using UnityEngine;
using System.Collections.Generic;

namespace Spider.Controller
{
    /// <summary>
    /// 玩家动画控制器
    /// 负责管理角色外观（Body/Head）切换、武器模型显示、动画控制器切换
    /// </summary>
    public class PlayerAnimatorController : MonoBehaviour
    {
        [Header("角色引用")]
        [SerializeField] private Transform bodyParent;      // Body节点的父对象（通常是角色根节点）
        [SerializeField] private Transform headParent;      // Head节点的父对象（通常是角色根节点）
        [SerializeField] private Animator animator;         // 角色Animator组件
        [SerializeField] private Transform rootBone;        // 骨骼根节点（root）

        [Header("武器挂点")]
        [SerializeField] private Transform handR;           // 右手挂点（hand_r）
        [SerializeField] private Transform handL;           // 左手挂点（hand_l）

        [Header("角色配置")]
        [SerializeField] private int bodyIndex = 0;         // 当前Body索引（0-19）
        [SerializeField] private int headIndex = 0;         // 当前Head索引（0-19）

        // Body和Head的GameObject数组（20个）
        private GameObject[] bodies = new GameObject[20];
        private GameObject[] heads = new GameObject[20];

        // 武器模型字典（武器名 -> GameObject）
        private Dictionary<string, GameObject> weaponModels = new Dictionary<string, GameObject>();

        // 当前武器的AnimatorController
        private RuntimeAnimatorController currentWeaponController;

        private void Awake()
        {
            // 自动查找必需的引用
            AutoFindReferences();
            InitializeCharacterStructure();
            InitializeWeaponMounts();
        }

        /// <summary>
        /// 自动查找必需的引用
        /// </summary>
        private void AutoFindReferences()
        {
            // 如果没有指定bodyParent，自动查找（HeroDefault的直接子对象就是Body和Head）
            if (bodyParent == null)
            {
                bodyParent = transform;
                Debug.Log("[PlayerAnimatorController] Auto-assigned bodyParent to transform root");
            }

            // 如果没有指定headParent，使用相同的父对象
            if (headParent == null)
            {
                headParent = transform;
                Debug.Log("[PlayerAnimatorController] Auto-assigned headParent to transform root");
            }

            // 自动查找Animator
            if (animator == null)
            {
                animator = GetComponentInChildren<Animator>();
                if (animator == null)
                {
                    Debug.LogError("[PlayerAnimatorController] Animator not found!");
                }
                else
                {
                    Debug.Log("[PlayerAnimatorController] Auto-found Animator component");
                }
            }

            // 自动查找root骨骼节点
            if (rootBone == null)
            {
                rootBone = transform.Find("root");
                if (rootBone == null)
                {
                    Debug.LogError("[PlayerAnimatorController] Root bone not found!");
                }
                else
                {
                    Debug.Log("[PlayerAnimatorController] Auto-found root bone");
                }
            }

            // 自动查找hand_r和hand_l
            if (rootBone != null)
            {
                if (handR == null)
                {
                    handR = FindDeepChild(rootBone, "hand_r");
                    if (handR != null)
                        Debug.Log("[PlayerAnimatorController] Auto-found hand_r");
                }

                if (handL == null)
                {
                    handL = FindDeepChild(rootBone, "hand_l");
                    if (handL != null)
                        Debug.Log("[PlayerAnimatorController] Auto-found hand_l");
                }
            }
        }

        /// <summary>
        /// 递归查找子对象
        /// </summary>
        private Transform FindDeepChild(Transform parent, string childName)
        {
            foreach (Transform child in parent)
            {
                if (child.name == childName)
                    return child;

                Transform result = FindDeepChild(child, childName);
                if (result != null)
                    return result;
            }
            return null;
        }

        /// <summary>
        /// 初始化角色结构
        /// </summary>
        private void InitializeCharacterStructure()
        {
            // 查找Body节点
            for (int i = 1; i <= 20; i++)
            {
                string bodyName = $"Body{i:D2}";
                Transform bodyTransform = bodyParent.Find(bodyName);

                if (bodyTransform != null)
                {
                    bodies[i - 1] = bodyTransform.gameObject;
                }
                else
                {
                    Debug.LogWarning($"[PlayerAnimatorController] Body {bodyName} not found");
                }
            }

            // 查找Head节点
            for (int i = 1; i <= 20; i++)
            {
                string headName = $"Head{i:D2}";
                Transform headTransform = headParent.Find(headName);

                if (headTransform != null)
                {
                    heads[i - 1] = headTransform.gameObject;
                }
                else
                {
                    Debug.LogWarning($"[PlayerAnimatorController] Head {headName} not found");
                }
            }

            // 初始化时应用默认的Body和Head
            ApplyBodyAndHead(bodyIndex, headIndex);
        }

        /// <summary>
        /// 初始化武器挂点，查找所有武器模型
        /// </summary>
        private void InitializeWeaponMounts()
        {
            if (handR == null)
            {
                Debug.LogError("[PlayerAnimatorController] hand_r not found! Cannot initialize weapons.");
                return;
            }

            // 遍历hand_r下的所有武器模型
            foreach (Transform child in handR)
            {
                weaponModels[child.name] = child.gameObject;
                child.gameObject.SetActive(false); // 初始时隐藏所有武器
            }

            // 遍历hand_l下的所有辅助武器模型（如果有）
            if (handL != null)
            {
                foreach (Transform child in handL)
                {
                    weaponModels[child.name] = child.gameObject;
                    child.gameObject.SetActive(false);
                }
            }

            Debug.Log($"[PlayerAnimatorController] Found {weaponModels.Count} weapon models");
        }

        /// <summary>
        /// 应用Body和Head组合
        /// </summary>
        /// <param name="bodyIdx">Body索引（0-19）</param>
        /// <param name="headIdx">Head索引（0-19）</param>
        public void ApplyBodyAndHead(int bodyIdx, int headIdx)
        {
            // 验证索引
            if (bodyIdx < 0 || bodyIdx >= 20)
            {
                Debug.LogError($"[PlayerAnimatorController] Invalid body index: {bodyIdx}");
                return;
            }
            if (headIdx < 0 || headIdx >= 20)
            {
                Debug.LogError($"[PlayerAnimatorController] Invalid head index: {headIdx}");
                return;
            }

            // 禁用所有Body
            for (int i = 0; i < bodies.Length; i++)
            {
                if (bodies[i] != null)
                    bodies[i].SetActive(false);
            }

            // 禁用所有Head
            for (int i = 0; i < heads.Length; i++)
            {
                if (heads[i] != null)
                    heads[i].SetActive(false);
            }

            // 启用指定的Body和Head
            if (bodies[bodyIdx] != null)
            {
                bodies[bodyIdx].SetActive(true);
                bodyIndex = bodyIdx;
            }
            else
            {
                Debug.LogError($"[PlayerAnimatorController] Body{bodyIdx + 1:D2} is null");
            }

            if (heads[headIdx] != null)
            {
                heads[headIdx].SetActive(true);
                headIndex = headIdx;
            }
            else
            {
                Debug.LogError($"[PlayerAnimatorController] Head{headIdx + 1:D2} is null");
            }

            Debug.Log($"[PlayerAnimatorController] Applied Body{bodyIdx + 1:D2} + Head{headIdx + 1:D2}");
        }

        /// <summary>
        /// 切换武器动画控制器
        /// </summary>
        /// <param name="controller">武器对应的AnimatorController</param>
        public void SwitchWeaponAnimator(RuntimeAnimatorController controller)
        {
            if (animator == null)
            {
                Debug.LogError("[PlayerAnimatorController] Animator is null");
                return;
            }

            if (controller == null)
            {
                Debug.LogWarning("[PlayerAnimatorController] Trying to switch to null AnimatorController");
                return;
            }

            animator.runtimeAnimatorController = controller;
            currentWeaponController = controller;

            Debug.Log($"[PlayerAnimatorController] Switched to AnimatorController: {controller.name}");
        }

        /// <summary>
        /// 显示指定武器模型
        /// </summary>
        /// <param name="weaponName">武器模型名称（如"AssaultRifleDefault"）</param>
        public void ShowWeapon(string weaponName)
        {
            // 隐藏所有武器
            HideAllWeapons();

            // 显示指定武器
            if (weaponModels.ContainsKey(weaponName))
            {
                weaponModels[weaponName].SetActive(true);
                Debug.Log($"[PlayerAnimatorController] Showing weapon: {weaponName}");

                // 只对特定武器显示左手辅助模型（排除手枪、匕首等单手武器）
                if (NeedsLeftHandModel(weaponName))
                {
                    string leftHandWeaponName = weaponName + "_Left";
                    if (weaponModels.ContainsKey(leftHandWeaponName))
                    {
                        weaponModels[leftHandWeaponName].SetActive(true);
                        Debug.Log($"[PlayerAnimatorController] Showing left hand weapon: {leftHandWeaponName}");
                    }
                }
            }
            else
            {
                Debug.LogWarning($"[PlayerAnimatorController] Weapon model not found: {weaponName}");
            }
        }

        /// <summary>
        /// 判断武器是否需要左手模型
        /// </summary>
        private bool NeedsLeftHandModel(string weaponName)
        {
            // 单手武器列表（不需要左手模型）
            string[] singleHandWeapons = new string[]
            {
                "PistolDefault",
                "KnifeDefault",
                "GrenadeDefault",
                "SmokeGrenadeDefault"
            };

            // 检查是否为单手武器
            foreach (string singleHand in singleHandWeapons)
            {
                if (weaponName.Equals(singleHand, System.StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }

            return true; // 默认需要左手模型（双手武器）
        }

        /// <summary>
        /// 隐藏所有武器模型
        /// </summary>
        public void HideAllWeapons()
        {
            foreach (var kvp in weaponModels)
            {
                kvp.Value.SetActive(false);
            }
        }

        /// <summary>
        /// 根据武器类型获取对应的AnimatorController路径
        /// </summary>
        public string GetAnimatorControllerPath(Spider.Model.WeaponType weaponType)
        {
            // 这些路径对应Assets/BattleRoyaleHeroesPA/Animator/WeaponAnimator/
            switch (weaponType)
            {
                case Spider.Model.WeaponType.AssaultRifle:
                    return "AssaultRifleAnimator";
                case Spider.Model.WeaponType.SMG:
                    return "SMGGunAnimator";
                case Spider.Model.WeaponType.Pistol:
                    return "PistolAnimator";
                case Spider.Model.WeaponType.Shotgun:
                    return "ShotGunAnimator";
                case Spider.Model.WeaponType.HuntingRifle:
                    return "HuntingRifleAnimator";
                case Spider.Model.WeaponType.MiniGun:
                    return "MiniGunAnimator";
                case Spider.Model.WeaponType.HMG:
                    return "HMGAnimator";
                case Spider.Model.WeaponType.Knife:
                    return "KnifeAnimator";
                case Spider.Model.WeaponType.None:
                    return "NoWeaponAnimator";
                // 进阶武器（v1.0暂不实现）
                case Spider.Model.WeaponType.SniperRifle:
                    return "SniperRifleAnimator";
                case Spider.Model.WeaponType.CrossBow:
                    return "CrossBowAnimator";
                case Spider.Model.WeaponType.Bazooka:
                    return "BazookaAnimator";
                case Spider.Model.WeaponType.RailGun:
                    return "RailGunAnimator";
                case Spider.Model.WeaponType.GravityGun:
                    return "GravityGunAnimator";
                case Spider.Model.WeaponType.ChemicalGun:
                    return "ChemicalGunAnimator";
                case Spider.Model.WeaponType.FlameThrower:
                    return "FlameThrowerAnimator";
                case Spider.Model.WeaponType.ElectricGun:
                    return "ElectricGunAnimator";
                case Spider.Model.WeaponType.SawGun:
                    return "SawGunAnimator";
                case Spider.Model.WeaponType.Grenade:
                    return "GrenadeAnimator";
                case Spider.Model.WeaponType.SmokeGrenade:
                    return "SmokeGrenadeAnimator";
                default:
                    Debug.LogWarning($"[PlayerAnimatorController] Unknown weapon type: {weaponType}");
                    return "NoWeaponAnimator";
            }
        }

        /// <summary>
        /// 根据武器类型获取武器模型名称
        /// </summary>
        public string GetWeaponModelName(Spider.Model.WeaponType weaponType)
        {
            switch (weaponType)
            {
                case Spider.Model.WeaponType.AssaultRifle:
                    return "AssaultRifleDefault";
                case Spider.Model.WeaponType.SMG:
                    return "SMGDefault";
                case Spider.Model.WeaponType.Pistol:
                    return "PistolDefault";
                case Spider.Model.WeaponType.Shotgun:
                    return "ShotgunDefault";
                case Spider.Model.WeaponType.HuntingRifle:
                    return "HuntingRifleDefault";
                case Spider.Model.WeaponType.MiniGun:
                    return "MiniGunDefault";
                case Spider.Model.WeaponType.HMG:
                    return "HMGDefault";
                case Spider.Model.WeaponType.Knife:
                    return "KnifeDefault";
                case Spider.Model.WeaponType.CrossBow:
                    return "CrossBowDefault";
                case Spider.Model.WeaponType.Bazooka:
                    return "BazookaDefault";
                case Spider.Model.WeaponType.SniperRifle:
                    return "SniperRifleDefault";
                case Spider.Model.WeaponType.RailGun:
                    return "RailGunDefault";
                case Spider.Model.WeaponType.GravityGun:
                    return "GravityGunDefault";
                case Spider.Model.WeaponType.ChemicalGun:
                    return "ChemicalGunDefault";
                case Spider.Model.WeaponType.FlameThrower:
                    return "FlameThrowerDefault";
                case Spider.Model.WeaponType.ElectricGun:
                    return "ElectricGunDefault";
                case Spider.Model.WeaponType.SawGun:
                    return "SawGunDefault";
                case Spider.Model.WeaponType.Grenade:
                    return "GrenadeDefault";
                case Spider.Model.WeaponType.SmokeGrenade:
                    return "SmokeGrenadeDefault";
                default:
                    return null;
            }
        }

#if UNITY_EDITOR
        /// <summary>
        /// 编辑器下预览Body/Head组合
        /// </summary>
        [ContextMenu("Preview Current Body/Head")]
        private void PreviewCurrentBodyHead()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning("[PlayerAnimatorController] This function only works in Play mode");
                return;
            }
            ApplyBodyAndHead(bodyIndex, headIndex);
        }

        /// <summary>
        /// 编辑器下测试随机Body/Head
        /// </summary>
        [ContextMenu("Random Body/Head")]
        private void RandomBodyHead()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning("[PlayerAnimatorController] This function only works in Play mode");
                return;
            }
            int randomBody = Random.Range(0, 20);
            int randomHead = Random.Range(0, 20);
            ApplyBodyAndHead(randomBody, randomHead);
        }
#endif
    }
}