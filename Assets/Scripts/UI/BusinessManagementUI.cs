using UnityEngine;
using UnityEngine.UI;

namespace Quantu
{
    public class BusinessManagementUI : MonoBehaviour
    {
        private Transform root;
        private GameObject window;
        private Text info;
        private int selectedIndex;

        public void Initialize(Transform canvas, Transform mainPanel)
        {
            root = canvas;
            var button = MakeButton(root, "个人事业",
                new Vector2(.52f,.05f), new Vector2(.95f,.11f), Open);
            button.GetComponent<Image>().color =
                new Color(.35f,.30f,.18f);
            BuildWindow();
        }

        private Text MakeText(Transform parent, string value,
            Vector2 min, Vector2 max, int size)
        {
            var go = new GameObject("BusinessText");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var t = go.AddComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.fontSize = size;
            t.color = Color.white;
            t.text = value;
            t.alignment = TextAnchor.UpperLeft;
            return t;
        }

        private Button MakeButton(Transform parent, string label,
            Vector2 min, Vector2 max,
            UnityEngine.Events.UnityAction action)
        {
            var go = new GameObject(label);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var image = go.AddComponent<Image>();
            image.color = new Color(.22f,.34f,.40f);

            var b = go.AddComponent<Button>();
            b.targetGraphic = image;
            b.onClick.AddListener(action);

            var t = MakeText(go.transform, label,
                Vector2.zero, Vector2.one, 15);
            t.alignment = TextAnchor.MiddleCenter;
            t.raycastTarget = false;
            return b;
        }

        private void BuildWindow()
        {
            window = new GameObject("BusinessWindow");
            window.transform.SetParent(root, false);
            var rt = window.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(.04f,.08f);
            rt.anchorMax = new Vector2(.96f,.92f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            window.AddComponent<Image>().color =
                new Color(.07f,.10f,.15f,.98f);

            var title = MakeText(window.transform,
                "个人事业与企业经营",
                new Vector2(.05f,.91f),
                new Vector2(.95f,.98f), 24);
            title.alignment = TextAnchor.MiddleCenter;

            info = MakeText(window.transform, "",
                new Vector2(.07f,.43f),
                new Vector2(.93f,.89f), 16);

            MakeButton(window.transform, "上一家",
                new Vector2(.05f,.35f),
                new Vector2(.48f,.41f), Previous);
            MakeButton(window.transform, "下一家",
                new Vector2(.52f,.35f),
                new Vector2(.95f,.41f), Next);

            MakeButton(window.transform, "创办商贸公司（5000）",
                new Vector2(.05f,.27f),
                new Vector2(.95f,.33f), () => Start(0));
            MakeButton(window.transform, "创办餐饮门店（8000）",
                new Vector2(.05f,.19f),
                new Vector2(.95f,.25f), () => Start(1));
            MakeButton(window.transform, "创办科技企业（15000）",
                new Vector2(.05f,.11f),
                new Vector2(.95f,.17f), () => Start(2));

            MakeButton(window.transform, "雇佣员工（500）",
                new Vector2(.05f,.03f),
                new Vector2(.34f,.09f), () => Manage(0));
            MakeButton(window.transform, "企业扩张",
                new Vector2(.36f,.03f),
                new Vector2(.65f,.09f), () => Manage(1));
            MakeButton(window.transform, "关闭",
                new Vector2(.68f,.03f),
                new Vector2(.95f,.09f), Close);

            window.SetActive(false);
        }

        private void Open()
        {
            selectedIndex = 0;
            Refresh();
            window.SetActive(true);
        }

        private void Close()
        {
            window.SetActive(false);
        }

        private void Start(int type)
        {
            bool ok = GameManager.Instance.StartPersonalBusiness(type);
            Refresh(ok ? "创业成功。" : "创业失败，请检查资金。");
        }

        private void Manage(int action)
        {
            bool ok = action == 0
                ? GameManager.Instance.HireBusinessEmployee(selectedIndex)
                : GameManager.Instance.ExpandPersonalBusiness(selectedIndex);
            Refresh(ok ? "经营操作成功。" :
                "操作失败，请检查资金或企业状态。");
        }

        private void Previous()
        {
            var data = GameManager.Instance.Data.businessData;
            if (data.companies.Count == 0) return;
            selectedIndex = (selectedIndex - 1 +
                data.companies.Count) % data.companies.Count;
            Refresh();
        }

        private void Next()
        {
            var data = GameManager.Instance.Data.businessData;
            if (data.companies.Count == 0) return;
            selectedIndex = (selectedIndex + 1) %
                data.companies.Count;
            Refresh();
        }

        private void Refresh(string message = "")
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Data == null) return;

            BusinessSystem.Initialize(gm.Data);
            var data = gm.Data.businessData;

            string s = "玩家资金：" + gm.Data.money + "\n";
            s += "企业数量：" + data.companies.Count + "\n";
            s += "累计营业收入：" + data.totalRevenue + "\n";
            s += "累计经营利润：" + data.totalProfit + "\n\n";

            if (data.companies.Count == 0)
                s += "目前没有企业。请选择下方项目开始创业。";
            else
            {
                selectedIndex = Mathf.Clamp(selectedIndex,
                    0, data.companies.Count - 1);
                var c = data.companies[selectedIndex];
                s += "企业：" + c.companyName + "\n";
                s += "类型：" + c.businessType + "\n";
                s += "等级：" + c.level + "\n";
                s += "员工：" + c.employees + "\n";
                s += "企业资金：" + c.companyFunds + "\n";
                s += "月营业收入：" +
                    c.monthlyRevenue * c.level + "\n";
                s += "月经营成本：" + c.monthlyExpense + "\n";
                s += "累计利润：" + c.totalProfit + "\n";
                s += "经营风险：" + c.riskLevel + "\n";
                s += "状态：" + c.status + "\n";
            }

            if (!string.IsNullOrEmpty(message))
                s += "\n" + message;

            info.text = s;
        }
    }
}
