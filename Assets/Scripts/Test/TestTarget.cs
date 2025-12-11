using UnityEngine;
using Spider.Controller.Weapon;

namespace Spider.Test
{
    /// <summary>
    /// 测试目标 - 用于测试武器伤害
    /// </summary>
    public class TestTarget : MonoBehaviour, IDamageable
    {
        [Header("目标设置")]
        [SerializeField] private int maxHealth = 100;
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color hitColor = Color.red;
        [SerializeField] private float hitFlashDuration = 0.1f;

        private int currentHealth;
        private Renderer targetRenderer;
        private Material targetMaterial;
        private bool isFlashing;

        private void Awake()
        {
            currentHealth = maxHealth;
            targetRenderer = GetComponent<Renderer>();

            if (targetRenderer != null)
            {
                // 创建材质实例（避免修改共享材质）
                targetMaterial = new Material(targetRenderer.material);
                targetRenderer.material = targetMaterial;
                targetMaterial.color = normalColor;
            }
        }

        public void TakeDamage(int damage, Vector3 hitPoint, Vector3 hitDirection)
        {
            currentHealth -= damage;

            Debug.Log($"[TestTarget] Took {damage} damage! Health: {currentHealth}/{maxHealth}");
            Debug.Log($"[TestTarget] Hit at: {hitPoint}, Direction: {hitDirection}");

            // 显示命中反馈
            ShowHitEffect(hitPoint);

            // 检查是否死亡
            if (currentHealth <= 0)
            {
                Die();
            }
        }

        private void ShowHitEffect(Vector3 hitPoint)
        {
            // 闪红
            if (!isFlashing && targetMaterial != null)
            {
                StartCoroutine(FlashRed());
            }

            // 在命中点创建标记
            CreateHitMarker(hitPoint);
        }

        private System.Collections.IEnumerator FlashRed()
        {
            isFlashing = true;
            targetMaterial.color = hitColor;
            yield return new UnityEngine.WaitForSeconds(hitFlashDuration);
            targetMaterial.color = normalColor;
            isFlashing = false;
        }

        private void CreateHitMarker(Vector3 position)
        {
            // 创建一个小球体标记命中点
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            marker.transform.position = position;
            marker.transform.localScale = Vector3.one * 0.1f;
            marker.GetComponent<Renderer>().material.color = Color.yellow;
            Destroy(marker.GetComponent<Collider>()); // 移除碰撞体
            Destroy(marker, 2f); // 2秒后销毁
        }

        private void Die()
        {
            Debug.Log("[TestTarget] Target destroyed!");

            // 创建爆炸效果（可选）
            // Instantiate(explosionEffect, transform.position, Quaternion.identity);

            // 销毁目标
            Destroy(gameObject);
        }

        // 在Scene视图显示生命值
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(transform.position + Vector3.up * 2.5f, Vector3.one * 0.3f);
        }

        private void OnGUI()
        {
            // 在Game视图显示生命值（调试用）
            Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2.5f);

            if (screenPos.z > 0) // 在相机前方
            {
                GUI.Label(new Rect(screenPos.x - 50, Screen.height - screenPos.y - 20, 100, 40),
                    $"HP: {currentHealth}/{maxHealth}",
                    new GUIStyle()
                    {
                        fontSize = 16,
                        normal = new GUIStyleState() { textColor = Color.white },
                        alignment = TextAnchor.MiddleCenter
                    });
            }
        }

        // 重置生命值（测试用）
        [ContextMenu("Reset Health")]
        public void ResetHealth()
        {
            currentHealth = maxHealth;
            Debug.Log("[TestTarget] Health reset!");
        }
    }
}