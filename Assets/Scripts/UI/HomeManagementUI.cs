
using UnityEngine;
using UnityEngine.UI;

namespace Quantu
{
    public class HomeManagementUI : MonoBehaviour
    {
        private Transform root;
        private GameObject window;
        private Text info;
        private Text message;
        private int selected;

        public void Initialize(Transform canvas, Transform mainPanel)
        {
            root = canvas;
            BuildWindow();
            MakeButton(mainPanel, "房屋装修",
                new Vector2(.75f, .02f), new Vector2(.98f, .10f),
                ToggleWindow);
            window.SetActive(false);
            Refresh();
        }

        private Text MakeText(Transform parent, string value,
            Vector2 min, Vector2 max, int size)
        {
            var go = new GameObject("HomeText");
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
            var t = MakeText(go.transform, label, Vector2.zero, Vector2.one, 14);
            t.alignment = TextAnchor.MiddleCenter;
            t.raycastTarget = false;
        }

        private void BuildWindow()
        {
            window = new GameObject("HomeManagementWindow");
            window.transform.SetParent(root, false);
            var rt = window.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(.04f, .08f);
            rt.anchorMax = new Vector2(.96f, .92f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            window.AddComponent<Image>().color = new Color(.07f,.10f,.15f,.98f);

            var title = MakeText(window.transform, "房产装修与家庭居住",
                new Vector2(.05f,.91f), new Vector2(.95f,.98f), 21);
            title.alignment = TextAnchor.MiddleCenter;
            info = MakeText(window.transform, "",
                new Vector2(.07f,.61f), new Vector2(.93f,.89f), 15);
            message = MakeText(window.transform, "",
                new Vector2(.07f,.55f), new Vector2(.93f,.60f), 13);

            MakeButton(window.transform, "上一套房产",
                new Vector2(.05f,.47f), new Vector2(.48f,.53f), () => Change(-1));
            MakeButton(window.transform, "下一套房产",
                new Vector2(.52f,.47f), new Vector2(.95f,.53f), () => Change(1));
            MakeButton(window.transform, "装修升级",
                new Vector2(.05f,.38f), new Vector2(.48f,.45f), () => Act(0));
            MakeButton(window.transform, "设为自住房",
                new Vector2(.52f,.38f), new Vector2(.95f,.45f), () => Act(1));
            MakeButton(window.transform, "建造卧室",
                new Vector2(.05f,.29f), new Vector2(.48f,.36f), () => Act(2));
            MakeButton(window.transform, "建造客厅",
                new Vector2(.52f,.29f), new Vector2(.95f,.36f), () => AddRoom(1));
            MakeButton(window.transform, "购买卧室家具",
                new Vector2(.05f,.20f), new Vector2(.48f,.27f), () => Act(3));
            MakeButton(window.transform, "购买客厅沙发",
                new Vector2(.52f,.20f), new Vector2(.95f,.27f), () => BuyFurniture(1));
            MakeButton(window.transform, "关闭",
                new Vector2(.30f,.08f), new Vector2(.70f,.15f), ToggleWindow);
        }

        private void ToggleWindow()
        {
            window.SetActive(!window.activeSelf);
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

        private PropertyHomeData Home()
        {
            var d = Data();
            var p = Selected();
            if (d == null || p == null || d.homeData == null) return null;
            return d.homeData.homes.Find(x => x != null && x.propertyId == p.id);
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

        private void Act(int action)
        {
            var p = Selected();
            if (p == null) { message.text = "请先购买房产"; return; }
            var gm = GameManager.Instance;
            bool ok = action == 0 ? gm.HomeUpgradeRenovation(p.id) :
                action == 1 ? gm.HomeSetPrimaryResidence(p.id) :
                action == 2 ? gm.HomeAddRoom(p.id, 0) :
                gm.HomeBuyFurniture(p.id, 0, 1);
            message.text = ok ? "操作成功" : "操作失败：资金不足、房屋状态不符或条件未满足";
            Refresh();
        }

        private void AddRoom(int type)
        {
            var p = Selected();
            if (p == null) { message.text = "请先购买房产"; return; }
            bool ok = GameManager.Instance.HomeAddRoom(p.id, type);
            message.text = ok ? "客厅建造成功" : "建造失败：检查资金或房型";
            Refresh();
        }

        private void BuyFurniture(int type)
        {
            var p = Selected();
            if (p == null) { message.text = "请先购买房产"; return; }
            bool ok = GameManager.Instance.HomeBuyFurniture(p.id, type, 0);
            message.text = ok ? "家具购买成功" : "购买失败：请先建造客厅并检查资金";
            Refresh();
        }

        private void Refresh()
        {
            var d = Data();
            var p = Selected();
            var h = Home();
            if (p == null || h == null)
            {
                info.text = "暂无可管理房产\n请先在资产管理中购买房产。";
                return;
            }
            info.text = "房产：" + p.name +
                "\n估值：" + p.value +
                "\n装修等级：" + h.renovationLevel + "/3" +
                "\n房间数量：" + h.rooms.Count +
                "\n家具数量：" + h.furniture.Count +
                "\n居住舒适度：" + h.comfort +
                "\n清洁度：" + h.cleanliness +
                "\n自住房：" + (h.isPrimaryResidence ? "是" : "否") +
                "\n账户资金：" + d.money;
        }
    }
}
