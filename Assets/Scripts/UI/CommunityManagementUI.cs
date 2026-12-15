using UnityEngine;
using UnityEngine.UI;

namespace Quantu
{
    public class CommunityManagementUI : MonoBehaviour
    {
        private Transform root;
        private GameObject window;
        private Text info;
        private Text message;
        private InputField tenantInput;
        private InputField neighborInput;
        private int selected;

        public void Initialize(Transform canvas, Transform mainPanel)
        {
            root = canvas;
            BuildWindow();
            MakeButton(mainPanel, "社区物业",
                new Vector2(.50f, .02f), new Vector2(.73f, .10f),
                ToggleWindow);
            window.SetActive(false);
            Refresh();
        }

        private PlayerData Data()
        {
            return GameManager.Instance == null ? null : GameManager.Instance.Data;
        }

        private PropertyAsset Selected()
        {
            var d = Data();
            if (d == null || d.assets == null || d.assets.properties == null ||
                d.assets.properties.Count == 0) return null;
            selected = Mathf.Clamp(selected, 0, d.assets.properties.Count - 1);
            return d.assets.properties[selected];
        }

        private PropertyCommunityData Community()
        {
            var d = Data();
            var p = Selected();
            if (d == null || p == null || d.communityData == null) return null;
            return d.communityData.communities.Find(
                x => x != null && x.propertyId == p.id);
        }

        private Text MakeText(Transform parent, string value,
            Vector2 min, Vector2 max, int size)
        {
            var go = new GameObject("CommunityText");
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
            t.alignment = TextAnchor.MiddleLeft;
            return t;
        }

        private void MakeButton(Transform parent, string label,
            Vector2 min, Vector2 max, UnityEngine.Events.UnityAction action)
        {
            var go = new GameObject(label);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var image = go.AddComponent<Image>();
            image.color = new Color(.20f, .34f, .44f);
            var b = go.AddComponent<Button>();
            b.targetGraphic = image;
            b.onClick.AddListener(action);
            var t = MakeText(go.transform, label, Vector2.zero, Vector2.one, 13);
            t.alignment = TextAnchor.MiddleCenter;
            t.raycastTarget = false;
        }

        private InputField MakeInput(Transform parent, string hint,
            Vector2 min, Vector2 max)
        {
            var go = new GameObject(hint);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            go.AddComponent<Image>().color = new Color(.16f, .20f, .26f);

            var input = go.AddComponent<InputField>();
            var text = MakeText(go.transform, "", new Vector2(.04f, .05f),
                new Vector2(.96f, .95f), 14);
            text.color = Color.white;
            input.textComponent = text;
            var placeholder = MakeText(go.transform, hint,
                new Vector2(.04f, .05f), new Vector2(.96f, .95f), 13);
            placeholder.color = Color.gray;
            input.placeholder = placeholder;
            return input;
        }

        private void BuildWindow()
        {
            window = new GameObject("CommunityManagementWindow");
            window.transform.SetParent(root, false);
            var rt = window.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(.04f, .08f);
            rt.anchorMax = new Vector2(.96f, .92f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            window.AddComponent<Image>().color = new Color(.07f, .10f, .15f, .98f);

            MakeText(window.transform, "社区与物业管理",
                new Vector2(.08f,.91f), new Vector2(.92f,.98f), 20);

            info = MakeText(window.transform, "",
                new Vector2(.08f,.52f), new Vector2(.92f,.90f), 15);
            message = MakeText(window.transform, "请选择房产进行管理",
                new Vector2(.08f,.46f), new Vector2(.92f,.52f), 13);

            tenantInput = MakeInput(window.transform, "租客姓名",
                new Vector2(.08f,.39f), new Vector2(.58f,.45f));
            MakeButton(window.transform, "登记租客",
                new Vector2(.62f,.39f), new Vector2(.92f,.45f), SetTenant);

            neighborInput = MakeInput(window.transform, "邻居姓名",
                new Vector2(.08f,.31f), new Vector2(.58f,.37f));
            MakeButton(window.transform, "添加邻居",
                new Vector2(.62f,.31f), new Vector2(.92f,.37f), AddNeighbor);

            MakeButton(window.transform, "上一套",
                new Vector2(.08f,.22f), new Vector2(.27f,.29f), () => Change(-1));
            MakeButton(window.transform, "下一套",
                new Vector2(.29f,.22f), new Vector2(.48f,.29f), () => Change(1));
            MakeButton(window.transform, "移除租客",
                new Vector2(.50f,.22f), new Vector2(.72f,.29f), RemoveTenant);
            MakeButton(window.transform, "拜访首位邻居",
                new Vector2(.74f,.22f), new Vector2(.92f,.29f), VisitNeighbor);

            MakeButton(window.transform, "绿化升级",
                new Vector2(.08f,.12f), new Vector2(.34f,.19f), () => Upgrade(0));
            MakeButton(window.transform, "治安升级",
                new Vector2(.37f,.12f), new Vector2(.63f,.19f), () => Upgrade(1));
            MakeButton(window.transform, "设施升级",
                new Vector2(.66f,.12f), new Vector2(.92f,.19f), () => Upgrade(2));
            MakeButton(window.transform, "物业维修",
                new Vector2(.30f,.03f), new Vector2(.70f,.10f), Repair);
        }

        private void ToggleWindow()
        {
            window.SetActive(!window.activeSelf);
            Refresh();
        }

        private void Change(int amount)
        {
            var d = Data();
            if (d == null || d.assets == null || d.assets.properties.Count == 0)
            { message.text = "请先购买房产"; return; }
            selected = (selected + amount + d.assets.properties.Count) %
                d.assets.properties.Count;
            Refresh();
        }

        private void SetTenant()
        {
            var p = Selected();
            if (p == null) { message.text = "请先购买房产"; return; }
            bool ok = GameManager.Instance.SetCommunityTenant(p.id, tenantInput.text);
            message.text = ok ? "租客登记成功" : "登记失败：请先在资产管理中将房产设为出租状态";
            Refresh();
        }

        private void RemoveTenant()
        {
            var p = Selected();
            if (p == null) return;
            bool ok = GameManager.Instance.RemoveCommunityTenant(p.id);
            message.text = ok ? "租客资料已移除" : "移除失败";
            Refresh();
        }

        private void AddNeighbor()
        {
            var p = Selected();
            if (p == null) return;
            bool ok = GameManager.Instance.AddCommunityNeighbor(p.id, neighborInput.text);
            message.text = ok ? "邻居已添加" : "添加失败：姓名重复或邻居数量已达上限";
            Refresh();
        }

        private void VisitNeighbor()
        {
            var p = Selected();
            var c = Community();
            if (p == null || c == null || c.neighbors.Count == 0)
            { message.text = "请先添加邻居"; return; }
            bool ok = GameManager.Instance.VisitCommunityNeighbor(p.id, 0);
            message.text = ok ? "拜访成功，关系有所改善" : "拜访失败：检查精力";
            Refresh();
        }

        private void Upgrade(int type)
        {
            var p = Selected();
            if (p == null) return;
            bool ok = GameManager.Instance.UpgradeCommunity(p.id, type);
            message.text = ok ? "社区升级成功" : "升级失败：资金不足";
            Refresh();
        }

        private void Repair()
        {
            var p = Selected();
            if (p == null) return;
            bool ok = GameManager.Instance.RepairCommunity(p.id);
            message.text = ok ? "维修完成" : "维修失败：资金不足或无需维修";
            Refresh();
        }

        private void Refresh()
        {
            var d = Data();
            var p = Selected();
            var c = Community();
            if (p == null || c == null)
            {
                info.text = "暂无可管理房产\n请先在资产管理中购买房产。";
                return;
            }

            string tenant = c.tenant == null ? "暂无" : c.tenant.name +
                "（合同剩余 " + c.tenant.contractMonths + " 个月）";
            string neighbors = "";
            foreach (var n in c.neighbors)
                if (n != null) neighbors += "\n" + n.name + "：关系 " +
                    n.relationship + "，拜访 " + n.visits + " 次";

            info.text = "房产：" + p.name +
                "\n房屋状态：" + (p.status == 2 ? "出租" : "非出租") +
                "\n租客：" + tenant +
                "\n月租金：" + p.monthlyRent + "（由资产系统结算）" +
                "\n物业费/月：" + c.propertyFee +
                "\n治安：" + c.security + "  绿化：" + c.greenery +
                "\n公共设施：" + c.facilities +
                "\n环境清洁：" + c.cleanliness +
                "\n维护水平：" + c.maintenanceLevel +
                "\n邻居：" + (c.neighbors.Count) + neighbors +
                "\n社区事件：" + d.communityData.communityEvents +
                "\n账户资金：" + d.money;
        }
    }
}
