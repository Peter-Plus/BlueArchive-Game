using UnityEngine;
using Spider.Core;
using Spider.Controller;

namespace Spider.UI
{
    public class AmmoUI : MonoBehaviour
    {
        [Header("UI设置")]
        [SerializeField] private int fontSize = 24;
        [SerializeField] private Color textColor = Color.white;
        [SerializeField] private Vector2 position = new Vector2(20, 20);

        private PlayerController playerController;
        private int currentAmmo;
        private int reserveAmmo;

        private void Start()
        {
            playerController = FindObjectOfType<PlayerController>();
            EventBus.Instance.Subscribe(GameEventType.AmmoChanged, OnAmmoChanged);
        }

        private void OnDestroy()
        {
            EventBus.Instance?.Unsubscribe(GameEventType.AmmoChanged, OnAmmoChanged);
        }

        private void OnAmmoChanged(object data)
        {
            // 解析匿名对象
            var type = data.GetType();
            var currentAmmoProp = type.GetProperty("currentAmmo");
            var reserveAmmoProp = type.GetProperty("reserveAmmo");

            if (currentAmmoProp != null && reserveAmmoProp != null)
            {
                currentAmmo = (int)currentAmmoProp.GetValue(data);
                reserveAmmo = (int)reserveAmmoProp.GetValue(data);
            }
        }

        private void Update()
        {
            if (playerController != null && playerController.GetCurrentWeapon() != null)
            {
                var weapon = playerController.GetCurrentWeapon();
                currentAmmo = weapon.CurrentAmmoInMag;
                reserveAmmo = weapon.CurrentReserveAmmo;
            }
        }

        private void OnGUI()
        {
            if (playerController == null || playerController.GetCurrentWeapon() == null)
                return;

            GUIStyle style = new GUIStyle();
            style.fontSize = fontSize;
            style.normal.textColor = textColor;
            style.fontStyle = FontStyle.Bold;

            string ammoText = $"{currentAmmo} / {reserveAmmo}";
            float x = position.x;
            float y = Screen.height - position.y - fontSize;

            // 阴影
            GUI.color = Color.black;
            GUI.Label(new Rect(x + 2, y + 2, 200, fontSize + 10), ammoText, style);

            // 主文本
            GUI.color = textColor;
            GUI.Label(new Rect(x, y, 200, fontSize + 10), ammoText, style);

            // 武器名
            string weaponName = playerController.GetCurrentWeapon().WeaponConfig.weaponName;
            GUI.color = Color.gray;
            GUI.Label(new Rect(x, y - 25, 200, 20), weaponName, new GUIStyle()
            {
                fontSize = 14,
                normal = new GUIStyleState() { textColor = Color.gray }
            });

            // 换弹提示
            if (playerController.GetCurrentWeapon().IsReloading)
            {
                GUI.color = Color.yellow;
                GUI.Label(new Rect(Screen.width / 2 - 50, Screen.height / 2 + 50, 100, 30),
                    "RELOADING...",
                    new GUIStyle()
                    {
                        fontSize = 18,
                        normal = new GUIStyleState() { textColor = Color.yellow },
                        alignment = TextAnchor.MiddleCenter
                    });
            }
        }
    }
}