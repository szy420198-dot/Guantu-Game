using UnityEngine;
using UnityEngine.UI;

namespace Guantu
{
    public class CrisisManagementUI : MonoBehaviour
    {
        private GameObject panel;
        private Text details;
        private Button[] buttons = new Button[3];

        public void Initialize(Transform canvas, Transform parent)
        {
            panel = new GameObject("CrisisPanel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(parent, false);
            var bg = panel.GetComponent<Image>();
            bg.color = new Color(.12f, .16f, .22f, .98f);
            var r = panel.GetComponent<RectTransform>();
            r.anchorMin = new Vector2(.06f, .39f);
            r.anchorMax = new Vector2(.94f, .79f);
            r.offsetMin = Vector2.zero;
            r.offsetMax = Vector2.zero;

            details = MakeText(panel.transform, "CrisisDetails",
                new Vector2(.06f, .48f), new Vector2(.94f, .96f), 25);

            string[] names = { "常规处置", "紧急响应", "专项救援" };
            for (int i = 0; i < 3; i++)
            {
                int choice = i;
                buttons[i] = MakeButton(panel.transform, names[i],
                    new Vector2(.05f + i * .31f, .08f),
                    new Vector2(.33f + i * .31f, .32f),
                    () => GameManager.Instance.ResolveCrisis(choice));
            }

            GameManager.Instance.OnDataChanged += Refresh;
            Refresh();
        }

        private Text MakeText(Transform parent, string name, Vector2 min, Vector2 max, int size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.fontSize = size;
            t.color = Color.white;
            t.alignment = TextAnchor.MiddleLeft;
            var r = t.rectTransform;
            r.anchorMin = min;
            r.anchorMax = max;
            r.offsetMin = Vector2.zero;
            r.offsetMax = Vector2.zero;
            return t;
        }

        private Button MakeButton(Transform parent, string label,
            Vector2 min, Vector2 max, UnityEngine.Events.UnityAction action)
        {
            var go = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var b = go.GetComponent<Button>();
            b.targetGraphic = go.GetComponent<Image>();
            go.GetComponent<Image>().color = new Color(.16f, .38f, .58f);
            b.onClick.AddListener(action);

            var t = MakeText(go.transform, "Label", Vector2.zero, Vector2.one, 19);
            t.text = label;
            t.alignment = TextAnchor.MiddleCenter;
            var r = go.GetComponent<RectTransform>();
            r.anchorMin = min;
            r.anchorMax = max;
            r.offsetMin = Vector2.zero;
            r.offsetMax = Vector2.zero;
            return b;
        }

        private void Refresh()
        {
            if (GameManager.Instance == null || panel == null) return;
            var d = GameManager.Instance.Data;
            if (d == null || d.crisisData == null ||
                d.crisisData.activeCrisis == null)
            {
                panel.SetActive(false);
                return;
            }

            panel.SetActive(true);
            var c = d.crisisData.activeCrisis;
            details.text = "【突发危机】\n" + c.title + "\n" +
                c.description + "\n\n政府公信力：" +
                d.crisisData.governmentCredibility +
                "\n处置预算：常规500万元 / 紧急1500万元 / 专项3000万元";
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnDataChanged -= Refresh;
        }
    }
}
