using UnityEngine;
using UnityEngine.UI;

namespace Quantu
{
    public class TransportManagementUI : MonoBehaviour
    {
        private Transform root;
        private Text infoText;
        private InputField destinationInput;
        private InputField distanceInput;
        private GameObject panel;

        public void Initialize(Transform canvas, Transform mainPanel)
        {
            root = mainPanel;
            CreateUI();
        }

        private void CreateUI()
        {
            GameObject button = new GameObject("交通出行");
            button.transform.SetParent(root, false);
            var buttonRect = button.AddComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(0.68f, 0.93f);
            buttonRect.anchorMax = new Vector2(0.94f, 0.98f);
            buttonRect.offsetMin = Vector2.zero;
            buttonRect.offsetMax = Vector2.zero;

            var openButton = button.AddComponent<Button>();
            var buttonText = button.AddComponent<Text>();
            buttonText.text = "交通出行";
            buttonText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            buttonText.color = Color.white;
            buttonText.alignment = TextAnchor.MiddleCenter;
            openButton.targetGraphic = button.AddComponent<Image>();
            openButton.targetGraphic.color = new Color(0.12f, 0.38f, 0.58f);
            openButton.onClick.AddListener(TogglePanel);

            panel = new GameObject("交通管理面板");
            panel.transform.SetParent(root, false);
            var panelRect = panel.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.05f, 0.12f);
            panelRect.anchorMax = new Vector2(0.95f, 0.88f);
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;
            panelRect.anchoredPosition = Vector2.zero;

            infoText = CreateText(panel.transform, "交通统计", 14, new Vector2(0, 175), new Vector2(310, 120));

            destinationInput = CreateInput(panel.transform, "输入目的地", new Vector2(0, 85));
            distanceInput = CreateInput(panel.transform, "距离公里数", new Vector2(0, 35));

            CreateActionButton(panel.transform, "公交出行", 0, new Vector2(0, -25));
            CreateActionButton(panel.transform, "地铁出行", 1, new Vector2(0, -70));
            CreateActionButton(panel.transform, "出租车出行", 2, new Vector2(0, -115));
            CreateActionButton(panel.transform, "私人汽车", 3, new Vector2(0, -160));

            var close = CreateActionButton(panel.transform, "关闭面板", -1, new Vector2(0, -210));
            panel.SetActive(false);
            Refresh();
        }

        private Text CreateText(Transform parent, string value, int size, Vector2 pos, Vector2 dimensions)
        {
            var go = new GameObject(value);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchoredPosition = pos;
            rect.sizeDelta = dimensions;
            var text = go.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = size;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleLeft;
            text.text = value;
            return text;
        }

        private InputField CreateInput(Transform parent, string hint, Vector2 pos)
        {
            var go = new GameObject(hint);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchoredPosition = pos;
            rect.sizeDelta = new Vector2(280, 38);

            var image = go.AddComponent<Image>();
            image.color = new Color(0.15f, 0.18f, 0.23f);

            var input = go.AddComponent<InputField>();
            var text = CreateText(go.transform, "", 14, Vector2.zero, new Vector2(260, 34));
            input.textComponent = text;
            input.targetGraphic = image;

            var placeholder = CreateText(go.transform, hint, 13, Vector2.zero, new Vector2(260, 34));
            placeholder.color = Color.gray;
            input.placeholder = placeholder;
            return input;
        }

        private Button CreateActionButton(Transform parent, string label, int mode, Vector2 pos)
        {
            var go = new GameObject(label);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchoredPosition = pos;
            rect.sizeDelta = new Vector2(220, 36);
            var image = go.AddComponent<Image>();
            image.color = new Color(0.12f, 0.38f, 0.58f);

            var button = go.AddComponent<Button>();
            button.targetGraphic = image;
            var text = CreateText(go.transform, label, 14, Vector2.zero, new Vector2(210, 34));
            text.alignment = TextAnchor.MiddleCenter;

            if (mode == -1)
                button.onClick.AddListener(() => panel.SetActive(false));
            else
                button.onClick.AddListener(() => Travel(mode));

            return button;
        }

        private void TogglePanel()
        {
            panel.SetActive(!panel.activeSelf);
            Refresh();
        }

        private void Travel(int mode)
        {
            string destination = destinationInput.text.Trim();
            if (!int.TryParse(distanceInput.text, out int distance))
            {
                infoText.text = "请输入正确的距离公里数";
                return;
            }

            bool result = GameManager.Instance != null &&
                GameManager.Instance.StartLocalTransport(mode, destination, distance);

            infoText.text = result ? "出行成功！" : "出行失败：请检查资金、目的地、距离或车辆";
            Refresh();
        }

        private void Refresh()
        {
            if (infoText == null || GameManager.Instance == null ||
                GameManager.Instance.Data == null) return;

            var data = GameManager.Instance.Data;
            infoText.text = TransportSystem.GetSummary(data);
            if (data.transportData != null && data.transportData.history != null)
            {
                int count = data.transportData.history.Count;
                int start = Mathf.Max(0, count - 3);
                for (int i = count - 1; i >= start; i--)
                {
                    var trip = data.transportData.history[i];
                    if (trip == null) continue;
                    infoText.text += "\\n" + trip.destination + " / " +
                        trip.modeName + " / " + trip.distanceKm + "公里";
                }
            }
        }
    }
}
