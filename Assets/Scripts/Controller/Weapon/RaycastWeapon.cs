using UnityEngine;
using Spider.Core;

namespace Spider.Controller.Weapon
{
    /// <summary>
    /// Raycast武器（即时命中武器）
    /// 适用于：手枪、步枪、冲锋枪、霰弹枪、狙击枪等
    /// </summary>
    public class RaycastWeapon : WeaponController
    {
        [Header("Raycast设置")]
        [SerializeField] private LayerMask hitLayers;              // 可命中的层
        [SerializeField] private float maxRange = 100f;            // 最大射程
        [SerializeField] private int pelletsPerShot = 1;           // 每次射击的弹丸数（霰弹枪用）
        [SerializeField] private float spreadAngle = 0f;           // 散布角度（霰弹枪用）

        [Header("特效")]
        [SerializeField] private GameObject muzzleFlashPrefab;     // 枪口火光
        [SerializeField] private GameObject impactEffectPrefab;    // 命中特效
        [SerializeField] private GameObject bulletTracerPrefab;    // 子弹轨迹（可选）
        [SerializeField] private GameObject shellEjectPrefab;      // 弹壳

        [Header("后坐力")]
        [SerializeField] private float recoilAmount = 1f;          // 后坐力强度
        [SerializeField] private float recoilRecoverySpeed = 5f;   // 后坐力恢复速度

        private Camera mainCamera;
        private float currentRecoil;

        protected override void Awake()
        {
            base.Awake();
            mainCamera = Camera.main;

            if (hitLayers == 0)
            {
                hitLayers = ~0; // 默认所有层
            }
        }

        /// <summary>
        /// 执行射击
        /// </summary>
        protected override void Fire()
        {
            // 播放音效
            PlayFireSound();

            // 播放枪口火光
            PlayMuzzleFlash();

            // 抛出弹壳
            EjectShell();

            // 发射弹丸（霰弹枪可能多发）
            for (int i = 0; i < pelletsPerShot; i++)
            {
                FireRaycast();
            }

            // 应用后坐力
            ApplyRecoil();

            Debug.Log($"[RaycastWeapon] Fired! Ammo: {currentAmmoInMag}/{currentReserveAmmo}");
        }

        /// <summary>
        /// 发射射线
        /// </summary>
        private void FireRaycast()
        {
            if (muzzlePoint == null || mainCamera == null)
            {
                Debug.LogError("[RaycastWeapon] MuzzlePoint or MainCamera is null!");
                return;
            }

            // 计算射击方向（屏幕中心 + 散布）
            Vector3 shootDirection = CalculateShootDirection();

            // 发射射线
            Ray ray = new Ray(muzzlePoint.position, shootDirection);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, maxRange, hitLayers))
            {
                // 命中目标
                ProcessHit(hit);

                // 绘制调试射线
                Debug.DrawLine(muzzlePoint.position, hit.point, Color.red, 0.5f);
            }
            else
            {
                // 未命中
                Debug.DrawRay(muzzlePoint.position, shootDirection * maxRange, Color.yellow, 0.5f);
            }

            // 生成子弹轨迹（可选）
            if (bulletTracerPrefab != null)
            {
                Vector3 endPoint = hit.collider != null ? hit.point : muzzlePoint.position + shootDirection * maxRange;
                CreateBulletTracer(muzzlePoint.position, endPoint);
            }
        }

        /// <summary>
        /// 计算射击方向（包含散布）
        /// </summary>
        private Vector3 CalculateShootDirection()
        {
            // 从屏幕中心发射
            Vector3 baseDirection = mainCamera.transform.forward;

            // 添加散布（随机偏移）
            if (spreadAngle > 0f)
            {
                float randomX = Random.Range(-spreadAngle, spreadAngle);
                float randomY = Random.Range(-spreadAngle, spreadAngle);

                Quaternion spreadRotation = Quaternion.Euler(randomX, randomY, 0f);
                baseDirection = spreadRotation * baseDirection;
            }

            return baseDirection.normalized;
        }

        /// <summary>
        /// 处理命中
        /// </summary>
        private void ProcessHit(RaycastHit hit)
        {
            Debug.Log($"[RaycastWeapon] Hit: {hit.collider.name} at {hit.point}");

            // 生成命中特效
            if (impactEffectPrefab != null)
            {
                GameObject impact = Instantiate(impactEffectPrefab, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(impact, 2f);
            }

            // 尝试对目标造成伤害
            IDamageable damageable = hit.collider.GetComponent<IDamageable>();
            if (damageable != null)
            {
                int damage = finalWeaponStats.damage;
                damageable.TakeDamage(damage, hit.point, -hit.normal);

                Debug.Log($"[RaycastWeapon] Dealt {damage} damage to {hit.collider.name}");
            }

            // 应用物理力（如果有刚体）
            Rigidbody rb = hit.collider.GetComponent<Rigidbody>();
            if (rb != null && !rb.isKinematic)
            {
                rb.AddForceAtPosition(-hit.normal * 10f, hit.point, ForceMode.Impulse);
            }
        }

        #region 特效

        /// <summary>
        /// 播放枪口火光
        /// </summary>
        private void PlayMuzzleFlash()
        {
            if (muzzleFlashPrefab != null && muzzlePoint != null)
            {
                GameObject flash = Instantiate(muzzleFlashPrefab, muzzlePoint.position, muzzlePoint.rotation);
                flash.transform.SetParent(muzzlePoint);
                Destroy(flash, 0.1f);
            }
        }

        /// <summary>
        /// 抛出弹壳
        /// </summary>
        private void EjectShell()
        {
            if (shellEjectPrefab != null && shellEjectPoint != null)
            {
                GameObject shell = Instantiate(shellEjectPrefab, shellEjectPoint.position, shellEjectPoint.rotation);

                // 给弹壳添加随机力
                Rigidbody shellRb = shell.GetComponent<Rigidbody>();
                if (shellRb != null)
                {
                    Vector3 ejectDirection = shellEjectPoint.right + shellEjectPoint.up * 0.5f;
                    shellRb.AddForce(ejectDirection * Random.Range(2f, 4f), ForceMode.Impulse);
                    shellRb.AddTorque(Random.insideUnitSphere * 10f, ForceMode.Impulse);
                }

                Destroy(shell, 3f);
            }
        }

        /// <summary>
        /// 创建子弹轨迹
        /// </summary>
        private void CreateBulletTracer(Vector3 start, Vector3 end)
        {
            GameObject tracer = Instantiate(bulletTracerPrefab, start, Quaternion.identity);
            LineRenderer lineRenderer = tracer.GetComponent<LineRenderer>();

            if (lineRenderer != null)
            {
                lineRenderer.SetPosition(0, start);
                lineRenderer.SetPosition(1, end);
            }

            Destroy(tracer, 0.1f);
        }

        #endregion

        #region 后坐力

        /// <summary>
        /// 应用后坐力
        /// </summary>
        private void ApplyRecoil()
        {
            currentRecoil += recoilAmount;

            // 这里可以通过事件通知PlayerController应用相机后坐力
            EventBus.Instance?.Publish(GameEventType.WeaponRecoil, new
            {
                amount = recoilAmount,
                stability = finalWeaponStats.stability
            });
        }

        private void Update()
        {
            // 后坐力恢复
            if (currentRecoil > 0f)
            {
                currentRecoil = Mathf.Lerp(currentRecoil, 0f, Time.deltaTime * recoilRecoverySpeed);
            }
        }

        #endregion

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            // 绘制射程范围
            if (muzzlePoint != null)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawRay(muzzlePoint.position, muzzlePoint.forward * maxRange);
            }
        }
#endif
    }
}