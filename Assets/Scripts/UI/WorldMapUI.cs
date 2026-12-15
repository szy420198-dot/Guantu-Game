using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Quantu
{
    public class WorldMapUI : MonoBehaviour
    {
        private Transform canvasRoot;
        private GameObject window;
        private Text locationText;
        private Text destinationText;
        private Text detailsText;
        private int destinationIndex;
        private string message = "";

        private List<AdministrativeUnit> Destinations
        {
            get
            {
                var result = new List<AdministrativeUnit>();
                var data = GameManager.Instance.Data.organization;
                if (data.administrativeUnits == null) return result;

                foreach (var unit in data.administrativeUnits)
                    if (unit != null &&
                        unit.unitId !=
                        GameManager.Instance.Data.worldMapData.currentUnitId)
                        result.Add(unit);

                return result;
            }
        }

        private AdministrativeUnit SelectedDestination
        {
            get
            {
                var list = Destinations;
                if (list.Count == 0) return null;
                destinationIndex = Mathf.Clamp(
                    destinationIndex, 0, list.Count - 1);
                return list[destinationIndex];
            }
        }

        public void Initialize(Transform canvas, Transform mainPanel)
        {
            canvasRoot = canvas;

            var open = MakeButton(mainPanel, "全国地图",
                new Vector2(.05f, .13f), new Vector2(.48f, .19f),
                new Color(.12f, .34f, .48f));
            open.onClick.AddListener(Show);

            window = new GameObject("WorldMapWindow",
                typeof(RectTransform), typeof(Image));
            window.transform.SetParent(canvasRoot, false);
            window.GetComponent<Image>().color =
                new Color(.035f, .055f, .085f, .98f);

            var rect = window.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(.03f, .07f);
            rect.anchorMax = new Vector2(.97f, .94f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            MakeText(window.transform, "全国行政地图与出行", 24,
                new Vector2(.04f, .91f), new Vector2(.76f, .99f));

            var close = MakeButton(window.transform, "关闭",
                new Vector2(.79f, .91f), new Vector2(.96f, .99f),
                new Color(.55f, .20f, .18f));
            close.onClick.AddListener(() => window.SetActive(false));

            locationText = MakeText(window.transform, "", 19,
                new Vector2(.06f, .78f), new Vector2(.94f, .88f));

            MakeText(window.transform, "选择出行目的地", 19,
                new Vector2(.06f, .69f), new Vector2(.94f, .76f));

            var previous = MakeButton(window.transform, "上一个区域",
                new Vector2(.06f, .60f), new Vector2(.48f, .67f),
                new Color(.16f, .30f, .46f));
            previous.onClick.AddListener(() => ChangeDestination(-1));

            var next = MakeButton(window.transform, "下一个区域",
                new Vector2(.52f, .60f), new Vector2(.94f, .67f),
                new Color(.16f, .30f, .46f));
            next.onClick.AddListener(() => ChangeDestination(1));

            destinationText = MakeText(window.transform, "", 18,
                new Vector2(.06f, .49f), new Vector2(.94f, .58f));

            detailsText = MakeText(window.transform, "", 16,
                new Vector2(.07f, .30f), new Vector2(.93f, .47f));
            detailsText.alignment = TextAnchor.MiddleLeft;

            var travel = MakeButton(window.transform, "确认出行",
                new Vector2(.12f, .20f), new Vector2(.88f, .28f),
                new Color(.12f, .43f, .32f));
            travel.onClick.AddListener(StartTravel);

            window.SetActive(false);
        }

        private void Show()
        {
            message = "";
            Refresh();
            window.SetActive(true);
        }

        private void ChangeDestination(int step)
        {
            var list = Destinations;
            if (list.Count == 0) return;

            destinationIndex =
                (destinationIndex + step + list.Count) % list.Count;
            message = "";
            Refresh();
        }

        private void StartTravel()
        {
            var target = SelectedDestination;
            if (target == null) return;

            bool ok = GameManager.Instance.StartWorldTravel(target.unitId);
            message = ok ? "行程已安排，开始出发" :
                GameManager.Instance.Data.worldMapData.lastTravelMessage;

            Refresh();
        }

        private void Refresh()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Data == null ||
                gm.Data.worldMapData == null) return;

            WorldMapSystem.Initialize(gm.Data);
            var map = gm.Data.worldMapData;

            locationText.text =
                "当前位置：" + map.currentUnitName +
                "\n行政级别：" +
                AdministrativeHierarchySystem.GetLevelName(
                    map.currentUnitLevel);

            var target = SelectedDestination;
            if (target == null)
            {
                destinationText.text = "暂无可前往的其他行政区域";
                detailsText.text = map.lastTravelMessage;
                return;
            }

            destinationText.text =
                "目的地：" + target.unitName +
                "（" + AdministrativeHierarchySystem.GetLevelName(
                    target.level) + "）";

            int days = WorldMapSystem.GetTravelDays(
                gm.Data, target.unitId);
            int cost = WorldMapSystem.GetTravelCost(
                gm.Data, target.unitId);

            detailsText.text =
                "预计路程：" + (days < 0 ? "无法抵达" : days + "天") +
                "\n预计路费：" + cost +
                "\n当前资金：" + gm.Data.money +
                "\n";

            if (map.travelDaysRemaining > 0)
                detailsText.text +=
                    "\n旅途中：前往" + map.destinationUnitName +
                    "\n剩余天数：" + map.travelDaysRemaining;
            else
                detailsText.text += "\n当前没有进行中的行程";

            detailsText.text += "\n\n最近状态：" + map.lastTravelMessage;

            if (!string.IsNullOrEmpty(message))
                detailsText.text += "\n" + message;
        }

        private Button MakeButton(
            Transform parent, string title,
            Vector2 min, Vector2 max, Color color)
        {
            var go = new GameObject(title,
                typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);

            var image = go.GetComponent<Image>();
            image.color = color;

            var button = go.GetComponent<Button>();
            button.targetGraphic = image;

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var label = MakeText(go.transform, title, 18,
                Vector2.zero, Vector2.one);
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;

            return button;
        }

        private Text MakeText(
            Transform parent, string value, int size,
            Vector2 min, Vector2 max)
        {
            var go = new GameObject("Text",
                typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);

            var text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.text = value;
            text.fontSize = size;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;

            var rect = text.rectTransform;
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            return text;
        }
    }
}
