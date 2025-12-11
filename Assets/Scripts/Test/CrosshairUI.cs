using UnityEngine;
using UnityEngine.UI;

namespace Spider.UI
{
    /// <summary>
    /// 简单准星UI
    /// </summary>
    public class CrosshairUI : MonoBehaviour
    {
        [Header("准星设置")]
        [SerializeField] private Color crosshairColor = Color.white;
        [SerializeField] private float crosshairSize = 20f;
        [SerializeField] private float crosshairThickness = 2f;
        [SerializeField] private float crosshairGap = 5f;

        private void OnGUI()
        {
            // 屏幕中心点
            float centerX = Screen.width / 2f;
            float centerY = Screen.height / 2f;

            // 创建准星贴图
            Texture2D texture = new Texture2D(1, 1);
            texture.SetPixel(0, 0, crosshairColor);
            texture.Apply();

            GUI.color = crosshairColor;

            // 上
            GUI.DrawTexture(new Rect(
                centerX - crosshairThickness / 2f,
                centerY - crosshairGap - crosshairSize,
                crosshairThickness,
                crosshairSize
            ), texture);

            // 下
            GUI.DrawTexture(new Rect(
                centerX - crosshairThickness / 2f,
                centerY + crosshairGap,
                crosshairThickness,
                crosshairSize
            ), texture);

            // 左
            GUI.DrawTexture(new Rect(
                centerX - crosshairGap - crosshairSize,
                centerY - crosshairThickness / 2f,
                crosshairSize,
                crosshairThickness
            ), texture);

            // 右
            GUI.DrawTexture(new Rect(
                centerX + crosshairGap,
                centerY - crosshairThickness / 2f,
                crosshairSize,
                crosshairThickness
            ), texture);

            // 中心点
            GUI.DrawTexture(new Rect(
                centerX - 1,
                centerY - 1,
                2,
                2
            ), texture);

            Destroy(texture);
        }
    }
}