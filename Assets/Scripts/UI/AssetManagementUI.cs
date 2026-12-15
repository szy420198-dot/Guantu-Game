using UnityEngine;
using UnityEngine.UI;

namespace Quantu
{
    public class AssetManagementUI : MonoBehaviour
    {
        private Transform canvasRoot;
        private GameObject window;
        private Text info;
        private Text moneyText;

        public void Initialize(Transform canvas, Transform mainPanel)
        {
            canvasRoot = canvas;
            var launcher = MakeButton(canvasRoot, "资产管理", new Vector2(.05f,.05f),
                new Vector2(.48f,.11f), Open);
            launcher.GetComponent<Image>().color = new Color(.16f,.38f,.48f);
            BuildWindow();
        }

        private void BuildWindow()
        {
            window = new GameObject("AssetWindow");
            window.transform.SetParent(canvasRoot, false);
            var rt = window.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(.04f,.08f);
            rt.anchorMax = new Vector2(.96f,.92f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var bg = window.AddComponent<Image>();
            bg.color = new Color(.06f,.10f,.15f,.98f);

            MakeText(window.transform, "资产管理", new Vector2(.05f,.90f),
                new Vector2(.95f,.98f), 30, TextAnchor.MiddleCenter);

            moneyText = MakeText(window.transform, "", new Vector2(.05f,.82f),
                new Vector2(.95f,.90f), 22, TextAnchor.MiddleCenter);

            info = MakeText(window.transform, "", new Vector2(.06f,.34f),
                new Vector2(.94f,.81f), 19, TextAnchor.UpperLeft);

            MakeButton(window.transform, "购买小户型住宅（10000）",
                new Vector2(.05f,.25f), new Vector2(.95f,.32f), BuyHome);
            MakeButton(window.transform, "购买代步车辆（8000）",
                new Vector2(.05f,.17f), new Vector2(.95f,.24f), BuyCar);
            MakeButton(window.transform, "房产用途切换",
                new Vector2(.03f,.10f), new Vector2(.34f,.16f), CycleHome);
            MakeButton(window.transform, "出售房产",
                new Vector2(.35f,.10f), new Vector2(.65f,.16f), SellHome);
            MakeButton(window.transform, "出售车辆",
                new Vector2(.66f,.10f), new Vector2(.97f,.16f), SellCar);
            MakeButton(window.transform, "关闭",
                new Vector2(.25f,.025f), new Vector2(.75f,.085f), Close);
            window.SetActive(false);
        }

        private Text MakeText(Transform parent, string value, Vector2 min,
            Vector2 max, int size, TextAnchor anchor)
        {
            var go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = min; rt.anchorMax = max;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var t = go.AddComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.fontSize = size; t.color = Color.white;
            t.alignment = anchor; t.text = value;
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
            image.color = new Color(.13f,.30f,.40f);
            var button = go.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(action);
            var text = MakeText(go.transform, label, Vector2.zero,
                Vector2.one, 18, TextAnchor.MiddleCenter);
            text.raycastTarget = false;
            return button;
        }

        private void Open()
        {
            Refresh();
            window.SetActive(true);
        }

        private void Close() { window.SetActive(false); }

        private void BuyHome()
        {
            if (GameManager.Instance.BuyProperty("青岚小区住宅",10000,1200))
                Refresh();
            else Refresh("资金不足，暂时无法购买住宅。");
        }

        private void BuyCar()
        {
            if (GameManager.Instance.BuyVehicle("家用代步车",8000,180))
                Refresh();
            else Refresh("资金不足，暂时无法购买车辆。");
        }


        private void CycleHome()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Data == null) return;
            AssetSystem.Initialize(gm.Data);
            var list = gm.Data.assets.properties;
            if (list.Count == 0) { Refresh("暂无房产可操作。"); return; }
            var item = list[0];
            int next = item.status == 0 ? 2 : item.status == 2 ? 1 : 0;
            gm.SetPropertyStatus(item.id, next);
            Refresh("已切换房产用途。");
        }

        private void SellHome()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Data == null) return;
            AssetSystem.Initialize(gm.Data);
            var list = gm.Data.assets.properties;
            if (list.Count == 0) { Refresh("暂无房产可出售。"); return; }
            gm.SellProperty(list[0].id);
            Refresh("已出售第一套房产。");
        }

        private void SellCar()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Data == null) return;
            AssetSystem.Initialize(gm.Data);
            var list = gm.Data.assets.vehicles;
            if (list.Count == 0) { Refresh("暂无车辆可出售。"); return; }
            gm.SellVehicle(list[0].id);
            Refresh("已出售第一辆车。");
        }

        private void Refresh(string message = "")
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Data == null) return;
            AssetSystem.Initialize(gm.Data);
            var a = gm.Data.assets;
            moneyText.text = "当前资金：" + gm.Data.money + " 万元";
            var s = "【房产】\n";
            foreach (var x in a.properties)
            {
                if (x == null) continue;
                string status = x.status == 2 ? "出租中" :
                    x.status == 1 ? "空置" : "自住";
                s += x.name + " 价值：" + x.value + "  租金：" +
                    x.monthlyRent + "  状态：" + status + "\n";
            }
            if (a.properties.Count == 0) s += "暂无房产\n";

            s += "\n【车辆】\n";
            foreach (var v in a.vehicles)
            {
                if (v == null) continue;
                s += v.name + " 价值：" + v.value +
                    "  月维护：" + v.monthlyMaintenance + "\n";
            }
            if (a.vehicles.Count == 0) s += "暂无车辆\n";

            s += "\n上月租金收入：" + a.totalRentIncome +
                "\n上月维护支出：" + a.totalMaintenance +
                "\n上月资产净收益：" + a.lastMonthlyNet;
            if (!string.IsNullOrEmpty(message)) s += "\n\n" + message;
            info.text = s;
        }
    }
}
