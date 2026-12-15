using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

namespace Quantu
{
    public class TourismManagementUI : MonoBehaviour
    {
        private Transform canvasRoot;
        private Transform mainPanel;
        private GameObject panel;
        private Text infoText;
        private Button[] visitButtons = new Button[5];
        private Button[] upgradeButtons = new Button[5];

        private readonly string[] attractionNames =
        {
            "城市公园", "历史博物馆", "古城街区",
            "自然风景区", "主题乐园"
        };

        public void Initialize(Transform canvas, Transform main)
        {
            canvasRoot = canvas;
            mainPanel = main;

            CreateUI();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnDataChanged += Refresh;
            }
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnDataChanged -= Refresh;
        }

        private void CreateUI()
        {
            var open = CreateButton(
                mainPanel, "TourismEntry", "旅游度假",
                new Vector2(.34f, .93f),
                new Vector2(.62f, .98f),
                new Vector2(0, 0),
                TogglePanel);

            panel = new GameObject("TourismPanel");
            panel.transform.SetParent(canvasRoot, false);

            var rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(.05f, .12f);
            rect.anchorMax = new Vector2(.95f, .88f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var bg = panel.AddComponent<Image>();
            bg.color = new Color(.08f, .13f, .19f, .97f);

            infoText = CreateText(
                panel.transform, "TourismInfo",
                new Vector2(.05f, .43f),
                new Vector2(.95f, .94f),
                17);

            for (int i = 0; i < 5; i++)
            {
                int index = i;
                float top = .36f - i * .055f;
                float bottom = top - .045f;

                visitButtons[i] = CreateButton(
                    panel.transform,
                    "Visit_" + i,
                    "游览" + attractionNames[i],
                    new Vector2(.04f, bottom),
                    new Vector2(.53f, top),
                    new Vector2(0, 0),
                    () => Visit(index));

                upgradeButtons[i] = CreateButton(
                    panel.transform,
                    "Upgrade_" + i,
                    "景点升级",
                    new Vector2(.56f, bottom),
                    new Vector2(.96f, top),
                    new Vector2(0, 0),
                    () => Upgrade(index));
            }

            CreateButton(
                panel.transform, "TourismClose", "关闭旅游面板",
                new Vector2(.25f, .015f),
                new Vector2(.75f, .075f),
                new Vector2(0, 0),
                TogglePanel);

            panel.SetActive(false);
            Refresh();
        }

        private Text CreateText(
            Transform parent, string name,
            Vector2 min, Vector2 max, int fontSize)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);

            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var text = go.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = TextAnchor.UpperLeft;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private Button CreateButton(
            Transform parent, string name, string title,
            Vector2 min, Vector2 max, Vector2 size,
            UnityAction action)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);

            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = new Vector2(-size.x / 2, -size.y / 2);
            rect.offsetMax = new Vector2(size.x / 2, size.y / 2);

            var image = go.AddComponent<Image>();
            image.color = new Color(.16f, .38f, .52f, 1f);

            var button = go.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(action);

            var label = CreateText(
                go.transform, "Label",
                Vector2.zero, Vector2.one, 16);
            label.text = title;
            label.alignment = TextAnchor.MiddleCenter;

            return button;
        }

        private void TogglePanel()
        {
            if (panel == null) return;
            panel.SetActive(!panel.activeSelf);
            Refresh();
        }

        private void Visit(int type)
        {
            if (GameManager.Instance == null) return;
            GameManager.Instance.VisitTourismAttraction(type);
            Refresh();
        }

        private void Upgrade(int type)
        {
            if (GameManager.Instance == null) return;
            GameManager.Instance.UpgradeTourismAttraction(type);
            Refresh();
        }

        private void Refresh()
        {
            if (infoText == null || GameManager.Instance == null) return;

            infoText.text = TourismSystem.GetSummary(
                GameManager.Instance.Data);
        }
    }
}
