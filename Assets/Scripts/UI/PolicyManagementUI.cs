using UnityEngine;
using UnityEngine.UI;

namespace Guantu
{
    public class PolicyManagementUI : MonoBehaviour
    {
        private GameObject window;
        private Text status;
        private Transform root;

        public void Initialize(Transform canvas, Transform panel)
        {
            root = panel;
            Button open = MakeButton(panel, "政策施政", new Vector2(.05f,.92f),
                new Vector2(.34f,.98f), new Color(.12f,.42f,.30f), () => {
                    window.SetActive(true);
                    Refresh();
                });

            window = new GameObject("PolicyWindow", typeof(RectTransform), typeof(Image));
            window.transform.SetParent(canvas, false);
            Image bg = window.GetComponent<Image>();
            bg.color = new Color(.035f,.07f,.11f,.98f);
            RectTransform wr = window.GetComponent<RectTransform>();
            wr.anchorMin = new Vector2(.04f,.08f);
            wr.anchorMax = new Vector2(.96f,.92f);
            wr.offsetMin = Vector2.zero;
            wr.offsetMax = Vector2.zero;

            Text title = MakeText(window.transform, "政策施政管理", 30);
            SetRect(title.rectTransform, new Vector2(.05f,.91f), new Vector2(.72f,.99f));

            MakeButton(window.transform, "关闭", new Vector2(.78f,.91f),
                new Vector2(.96f,.99f), Color.gray, () => window.SetActive(false));

            status = MakeText(window.transform, "", 19);
            status.alignment = TextAnchor.UpperLeft;
            SetRect(status.rectTransform, new Vector2(.05f,.70f), new Vector2(.95f,.90f));

            string[] names = {
                "重点产业扶持", "招商引资行动", "教育质量提升",
                "基层医疗改善", "城市交通优化", "生态环境治理"
            };

            for (int i = 0; i < names.Length; i++)
            {
                int index = i;
                float top = .68f - i * .105f;
                MakeButton(window.transform, names[i], new Vector2(.08f,top-.075f),
                    new Vector2(.92f,top), new Color(.13f,.29f,.43f),
                    () => {
                        bool ok = GameManager.Instance.StartPolicy(index);
                        Refresh();
                        if (!ok) status.text += "\n启动失败：财政结余不足或该政策正在执行。";
                    });
            }

            window.SetActive(false);
        }

        private void Refresh()
        {
            var d = GameManager.Instance.Data;
            PolicySystem.Initialize(d);
            long surplus = d.city.fiscalRevenue - d.city.fiscalExpenditure;
            string s = "财政可用结余：" + surplus + "万元\n";
            s += "执行中政策：\n";
            if (d.policyData.activePolicies.Count == 0) s += "暂无\n";
            foreach (var p in d.policyData.activePolicies)
                s += p.policyName + "：" + p.elapsedMonths + "/" + p.durationMonths +
                    "个月，负责部门：" + p.department + "\n";
            s += "已完成政策：" + d.policyData.history.Count;
            status.text = s;
        }

        private Button MakeButton(Transform parent, string label, Vector2 min,
            Vector2 max, Color color, UnityEngine.Events.UnityAction action)
        {
            var go = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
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
            var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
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
