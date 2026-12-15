using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

namespace Quantu
{
    public class CommerceManagementUI : MonoBehaviour
    {
        private Transform root;
        private GameObject panel;
        private Text infoText;

        public void Initialize(Transform canvas, Transform mainPanel)
        {
            root = mainPanel;
            CreateUI();
        }

        private void CreateUI()
        {
            var entry = CreateButton(root, "城市商业", "商业中心",
                new Vector2(0.06f, 0.93f), new Vector2(0.32f, 0.98f),
                TogglePanel);

            panel = new GameObject("城市商业中心面板");
            panel.transform.SetParent(root, false);
            var rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.05f, 0.12f);
            rect.anchorMax = new Vector2(0.95f, 0.88f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var bg = panel.AddComponent<Image>();
            bg.color = new Color(0.08f, 0.12f, 0.18f, 0.97f);

            infoText = CreateText(panel.transform, "城市商业统计",
                new Vector2(0, 155), new Vector2(320, 115), 14);

            string[] shops = {
                "餐饮消费 80", "日用品购物 120", "服饰购物 300",
                "娱乐休闲 180", "数码商品 800"
            };
            string[] facilities = {
                "购物中心", "生活超市", "美食广场",
                "娱乐中心", "数码广场"
            };

            for (int i = 0; i < 5; i++)
            {
                int index = i;
                float y = 65 - i * 47;
                CreateButton(panel.transform, "购物" + i, shops[i],
                    new Vector2(0.04f, 0.5f), new Vector2(0.49f, 0.5f),
                    () => Shop(index), new Vector2(-78, y), new Vector2(145, 36));

                CreateButton(panel.transform, "升级" + i, "升级" + facilities[i],
                    new Vector2(0.51f, 0.5f), new Vector2(0.96f, 0.5f),
                    () => Upgrade(index), new Vector2(78, y), new Vector2(145, 36));
            }

            CreateButton(panel.transform, "关闭商业中心", "关闭面板",
                new Vector2(0.25f, 0.02f), new Vector2(0.75f, 0.02f),
                TogglePanel, Vector2.zero, new Vector2(180, 36));

            panel.SetActive(false);
            Refresh();
        }

        private Text CreateText(Transform parent, string value,
            Vector2 pos, Vector2 size, int fontSize)
        {
            var go = new GameObject(value);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = pos;
            rect.sizeDelta = size;
            var text = go.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleLeft;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.text = value;
            return text;
        }

        private Button CreateButton(Transform parent, string objectName,
            string label, Vector2 anchorMin, Vector2 anchorMax,
            UnityAction action, Vector2? position = null, Vector2? size = null)
        {
            var go = new GameObject(objectName);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            if (position.HasValue) rect.anchoredPosition = position.Value;
            if (size.HasValue) rect.sizeDelta = size.Value;

            var image = go.AddComponent<Image>();
            image.color = new Color(0.12f, 0.38f, 0.58f);
            var button = go.AddComponent<Button>();
            button.targetGraphic = image;
            var text = CreateText(go.transform, label, Vector2.zero,
                size ?? new Vector2(180, 36), 13);
            text.alignment = TextAnchor.MiddleCenter;
            button.onClick.AddListener(action);
            return button;
        }

        private void TogglePanel()
        {
            panel.SetActive(!panel.activeSelf);
            Refresh();
        }

        private void Shop(int type)
        {
            bool ok = GameManager.Instance != null &&
                GameManager.Instance.CommerceShop(type);
            infoText.text = ok ? "购物成功！" : "消费失败：请检查资金或营业状态";
            Refresh();
        }

        private void Upgrade(int index)
        {
            bool ok = GameManager.Instance != null &&
                GameManager.Instance.UpgradeCommerceFacility(index);
            infoText.text = ok ? "设施升级成功！" : "升级失败：请检查资金或设施等级";
            Refresh();
        }

        private void Refresh()
        {
            if (infoText == null || GameManager.Instance == null ||
                GameManager.Instance.Data == null) return;

            var data = GameManager.Instance.Data;
            infoText.text = CommerceSystem.GetSummary(data);
            if (data.commerceData != null && data.commerceData.records != null)
            {
                int count = data.commerceData.records.Count;
                int start = Mathf.Max(0, count - 3);
                for (int i = count - 1; i >= start; i--)
                {
                    var record = data.commerceData.records[i];
                    if (record == null) continue;
                    infoText.text += "\n" + record.itemName + " / " +
                        record.amount + "元";
                }
            }
        }
    }
}
