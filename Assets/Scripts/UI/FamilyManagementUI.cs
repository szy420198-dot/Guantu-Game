using UnityEngine;
using UnityEngine.UI;

namespace Quantu
{
    public class FamilyManagementUI : MonoBehaviour
    {
        private Transform root;
        private GameObject window;
        private Text info;

        public void Initialize(Transform canvas, Transform mainPanel)
        {
            root = canvas;
            var button = MakeButton(root, "家庭管理",
                new Vector2(.52f,.05f), new Vector2(.95f,.11f), Open);
            button.GetComponent<Image>().color = new Color(.40f,.25f,.38f);
            BuildWindow();
        }

        private Text MakeText(Transform parent, string value,
            Vector2 min, Vector2 max, int size)
        {
            var go = new GameObject("FamilyText");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = min; rt.anchorMax = max;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var t = go.AddComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.fontSize = size;
            t.color = Color.white;
            t.alignment = TextAnchor.UpperLeft;
            t.text = value;
            return t;
        }

        private Button MakeButton(Transform parent, string label,
            Vector2 min, Vector2 max, UnityEngine.Events.UnityAction action)
        {
            var go = new GameObject(label);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = min; rt.anchorMax = max;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var image = go.AddComponent<Image>();
            image.color = new Color(.20f,.32f,.40f);
            var b = go.AddComponent<Button>();
            b.targetGraphic = image;
            b.onClick.AddListener(action);
            var t = MakeText(go.transform, label, Vector2.zero,
                Vector2.one, 17);
            t.alignment = TextAnchor.MiddleCenter;
            t.raycastTarget = false;
            return b;
        }

        private void BuildWindow()
        {
            window = new GameObject("FamilyWindow");
            window.transform.SetParent(root, false);
            var rt = window.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(.04f,.08f);
            rt.anchorMax = new Vector2(.96f,.92f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            window.AddComponent<Image>().color =
                new Color(.07f,.10f,.15f,.98f);

            var title = MakeText(window.transform, "家庭与婚姻管理",
                new Vector2(.05f,.91f), new Vector2(.95f,.98f), 27);
            title.alignment = TextAnchor.MiddleCenter;

            info = MakeText(window.transform, "",
                new Vector2(.07f,.38f), new Vector2(.93f,.89f), 18);

            MakeButton(window.transform, "结婚（费用2000）",
                new Vector2(.05f,.29f), new Vector2(.95f,.36f), Marry);
            MakeButton(window.transform, "生育子女（费用1000）",
                new Vector2(.05f,.21f), new Vector2(.95f,.28f), HaveChild);
            MakeButton(window.transform, "改善夫妻关系（费用100）",
                new Vector2(.05f,.13f), new Vector2(.95f,.20f), Improve);
            MakeButton(window.transform, "关闭",
                new Vector2(.25f,.04f), new Vector2(.75f,.11f), Close);
            window.SetActive(false);
        }

        private void Open()
        {
            Refresh();
            window.SetActive(true);
        }

        private void Close() { window.SetActive(false); }

        private void Marry()
        {
            bool ok = GameManager.Instance.FamilyMarry("林婉清");
            Refresh(ok ? "婚姻关系已建立。" : "暂时无法结婚：检查资金或现有婚姻。");
        }

        private void HaveChild()
        {
            bool ok = GameManager.Instance.FamilyHaveChild("家庭子女");
            Refresh(ok ? "家庭迎来了新成员。" : "暂时无法生育：需要配偶、资金且子女不超过五名。");
        }

        private void Improve()
        {
            GameManager.Instance.FamilyImproveRelationship();
            Refresh("已尝试改善夫妻关系。");
        }

        private void Refresh(string message = "")
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Data == null) return;
            FamilySystem.Initialize(gm.Data);
            var f = gm.Data.family;

            string s = "当前资金：" + gm.Data.money + "\n";
            s += "家庭幸福度：" + f.familyHappiness + "\n";
            s += "家庭成员：\n";

            if (f.spouse == null) s += "尚未结婚\n";
            else s += "配偶：" + f.spouse.name + "，年龄：" +
                f.spouse.age + "，感情：" + f.spouse.affection + "\n";

            for (int i = 0; i < f.children.Count; i++)
            {
                var c = f.children[i];
                if (c == null) continue;
                s += "子女：" + c.name + "，年龄：" + c.age +
                    "，状态：" + c.occupation +
                    "，能力：" + c.ability + "\n";
            }

            s += "\n每月基础生活费：" + f.monthlyLivingCost;
            s += "\n每名子女教育费：" + f.monthlyEducationCost;
            s += "\n上月家庭支出：" + f.lastMonthlyExpense;
            s += "\n累计家庭事件：" + f.familyEvents;
            if (!string.IsNullOrEmpty(message)) s += "\n\n" + message;
            info.text = s;
        }
    }
}
