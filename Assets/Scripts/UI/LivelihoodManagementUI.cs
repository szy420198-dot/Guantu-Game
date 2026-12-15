using UnityEngine;
using UnityEngine.UI;

namespace Guantu
{
    public class LivelihoodManagementUI : MonoBehaviour
    {
        private GameObject window;
        private Text status;

        public void Initialize(Transform canvas, Transform panel)
        {
            MakeButton(panel, "民生保障", new Vector2(.66f,.92f),
                new Vector2(.95f,.98f), new Color(.12f,.38f,.38f), () => {
                    window.SetActive(true);
                    Refresh();
                });

            window = new GameObject("LivelihoodWindow",
                typeof(RectTransform), typeof(Image));
            window.transform.SetParent(canvas, false);
            window.GetComponent<Image>().color = new Color(.035f,.07f,.11f,.98f);
            SetRect(window.GetComponent<RectTransform>(),
                new Vector2(.04f,.06f), new Vector2(.96f,.94f));

            Text title = MakeText(window.transform, "民生与社会保障管理", 28);
            SetRect(title.rectTransform, new Vector2(.05f,.91f), new Vector2(.72f,.99f));
            MakeButton(window.transform, "关闭", new Vector2(.78f,.91f),
                new Vector2(.96f,.99f), Color.gray, () => window.SetActive(false));

            status = MakeText(window.transform, "", 17);
            status.alignment = TextAnchor.UpperLeft;
            SetRect(status.rectTransform, new Vector2(.05f,.68f), new Vector2(.95f,.90f));

            string[] names = {
                "教育提升（3000万元）", "医疗提升（3500万元）",
                "住房保障（4000万元）", "低收入家庭救助（2500万元）",
                "启动养老保障（3000万元）", "启动失业保障（2500万元）"
            };
            for (int i = 0; i < names.Length; i++)
            {
                int type = i;
                float top = .65f - i * .105f;
                MakeButton(window.transform, names[i],
                    new Vector2(.08f,top-.075f), new Vector2(.92f,top),
                    new Color(.13f,.30f,.42f), () => {
                        bool ok = GameManager.Instance.ApplyLivelihoodAction(type);
                        Refresh();
                        if (!ok) status.text += "\n执行失败：财政结余不足或保障项目已启动。";
                    });
            }
            window.SetActive(false);
        }

        private void Refresh()
        {
            var d = GameManager.Instance.Data;
            LivelihoodSystem.Initialize(d);
            var c = d.city;
            var l = d.livelihoodData;
            status.text =
                "财政结余：" + CityFinanceSystem.CalculateBalance(c) + "万元\n" +
                "教育水平：" + c.educationLevel + "  医疗水平：" + c.medicalLevel +
                "  住房水平：" + c.housingLevel + "\n" +
                "居民满意度：" + c.residentSatisfaction + "\n" +
                "养老保障覆盖率：" + l.pensionCoverage + "%\n" +
                "失业保障覆盖率：" + l.unemploymentCoverage + "%\n" +
                "医疗保险覆盖率：" + l.medicalInsuranceCoverage + "%\n" +
                "累计救助家庭：" + l.lowIncomeHouseholdsSupported + "\n" +
                "民生累计投入：" + l.totalInvestment + "万元";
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
            var text = MakeText(go.transform, label, 19);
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
