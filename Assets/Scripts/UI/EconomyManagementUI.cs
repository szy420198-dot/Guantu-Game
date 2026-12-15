using UnityEngine;
using UnityEngine.UI;

namespace Guantu
{
    public class EconomyManagementUI : MonoBehaviour
    {
        private GameObject window;
        private Text status;

        public void Initialize(Transform canvas, Transform panel)
        {
            MakeButton(panel, "招商项目", new Vector2(.35f,.92f),
                new Vector2(.64f,.98f), new Color(.48f,.32f,.12f), () => {
                    window.SetActive(true);
                    Refresh();
                });

            window = new GameObject("EconomyWindow",
                typeof(RectTransform), typeof(Image));
            window.transform.SetParent(canvas, false);
            window.GetComponent<Image>().color =
                new Color(.035f,.07f,.11f,.98f);

            RectTransform wr = window.GetComponent<RectTransform>();
            SetRect(wr, new Vector2(.04f,.08f), new Vector2(.96f,.92f));

            Text title = MakeText(window.transform,
                "经济发展与招商引资", 30);
            SetRect(title.rectTransform,
                new Vector2(.05f,.91f), new Vector2(.72f,.99f));

            MakeButton(window.transform, "关闭",
                new Vector2(.78f,.91f), new Vector2(.96f,.99f),
                Color.gray, () => window.SetActive(false));

            status = MakeText(window.transform, "", 19);
            status.alignment = TextAnchor.UpperLeft;
            SetRect(status.rectTransform,
                new Vector2(.05f,.64f), new Vector2(.95f,.90f));

            string[] names = {
                "智能制造产业园",
                "新能源产业基地",
                "现代农业示范项目",
                "数字经济产业中心"
            };

            for (int i = 0; i < names.Length; i++)
            {
                int type = i;
                float top = .61f - i * .13f;
                MakeButton(window.transform, "签约：" + names[i],
                    new Vector2(.08f,top-.09f),
                    new Vector2(.92f,top),
                    new Color(.13f,.32f,.45f),
                    () => {
                        bool ok = GameManager.Instance.StartInvestmentProject(type);
                        Refresh();
                        if (!ok)
                            status.text += "\n签约失败：财政补贴不足或同类项目正在建设。";
                    });
            }

            window.SetActive(false);
        }

        private void Refresh()
        {
            var d = GameManager.Instance.Data;
            EconomySystem.Initialize(d);

            long balance = CityFinanceSystem.CalculateBalance(d.city);
            string s = "城市财政结余：" + balance + "万元\n";
            s += "招商项目记录：\n";

            if (d.economyData.projects.Count == 0)
                s += "暂无项目\n";

            foreach (var p in d.economyData.projects)
            {
                if (p == null) continue;
                s += p.projectName + "｜" + p.status;
                if (!p.completed)
                    s += "｜建设进度 " + p.elapsedMonths +
                        "/" + p.durationMonths + "个月";
                else
                    s += "｜月税收 " + p.monthlyTax + "万元";
                s += "\n";
            }

            s += "\n企业投资和政府补贴分别记录。";
            status.text = s;
        }

        private Button MakeButton(Transform parent, string label,
            Vector2 min, Vector2 max, Color color,
            UnityEngine.Events.UnityAction action)
        {
            var go = new GameObject(label,
                typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = color;

            var button = go.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(action);

            var text = MakeText(go.transform, label, 21);
            text.alignment = TextAnchor.MiddleCenter;
            SetRect(text.rectTransform, Vector2.zero, Vector2.one);
            SetRect(go.GetComponent<RectTransform>(), min, max);
            return button;
        }

        private Text MakeText(Transform parent, string value, int size)
        {
            var go = new GameObject("Text",
                typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.text = value;
            t.fontSize = size;
            t.color = Color.white;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }

        private void SetRect(RectTransform r, Vector2 min, Vector2 max)
        {
            r.anchorMin = min;
            r.anchorMax = max;
            r.offsetMin = Vector2.zero;
            r.offsetMax = Vector2.zero;
        }
    }
}
