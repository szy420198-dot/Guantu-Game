using UnityEngine;
using UnityEngine.UI;

namespace Quantu
{
    public class AdministrativeHierarchyUI : MonoBehaviour
    {
        private Transform canvasRoot;
        private GameObject window;
        private Text content;

        public void Initialize(Transform canvas, Transform mainPanel)
        {
            canvasRoot = canvas;
            var open = MakeButton(mainPanel, "行政层级", new Vector2(.05f, .13f),
                new Vector2(.48f, .19f), new Color(.16f, .34f, .52f));
            open.onClick.AddListener(Show);

            window = new GameObject("AdministrativeHierarchyWindow", typeof(RectTransform), typeof(Image));
            window.transform.SetParent(canvasRoot, false);
            var bg = window.GetComponent<Image>();
            bg.color = new Color(.035f, .055f, .085f, .98f);
            var rect = window.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(.04f, .12f);
            rect.anchorMax = new Vector2(.96f, .90f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var title = MakeText(window.transform, "地方行政组织架构", 30,
                new Vector2(.06f, .88f), new Vector2(.80f, .97f));
            title.alignment = TextAnchor.MiddleLeft;

            var close = MakeButton(window.transform, "关闭", new Vector2(.78f, .89f),
                new Vector2(.94f, .97f), new Color(.55f, .20f, .18f));
            close.onClick.AddListener(() => window.SetActive(false));

            content = MakeText(window.transform, "", 22,
                new Vector2(.07f, .12f), new Vector2(.93f, .86f));
            content.alignment = TextAnchor.UpperLeft;
            content.horizontalOverflow = HorizontalWrapMode.Wrap;
            content.verticalOverflow = VerticalWrapMode.Overflow;

            window.SetActive(false);
        }

        private void Show()
        {
            Refresh();
            window.SetActive(true);
        }

        private void Refresh()
        {
            var data = GameManager.Instance.Data;
            AdministrativeHierarchySystem.Initialize(data.organization);
            OrganizationSystem.Initialize(data.organization);
            OrganizationSystem.RebuildOccupancy(data.organization, data.personnel);

            var result = "行政层级：中央 → 省 → 地市 → 县 → 乡镇\n\n";
            var units = data.organization.administrativeUnits;
            foreach (var unit in units)
            {
                if (unit == null) continue;
                int children = AdministrativeHierarchySystem.CountSubordinates(
                    data.organization, unit.unitId);
                result += "【" + AdministrativeHierarchySystem.GetLevelName(unit.level) +
                    "】" + unit.unitName + "\n";
                result += unit.governmentName + "\n";
                result += "下辖机构：" + children + "\n";
                result += string.IsNullOrEmpty(unit.description) ? "" : unit.description + "\n";
                result += "\n";
            }

            result += "县级部门编制情况\n";
            foreach (var department in data.organization.departments)
            {
                if (department == null) continue;
                result += department.departmentName + "\n";
                result += "编制 " + department.authorizedPositions +
                    " 人 / 在岗 " + department.filledPositions + " 人\n\n";
            }

            content.text = result;
        }

        private Button MakeButton(Transform parent, string label,
            Vector2 min, Vector2 max, Color color)
        {
            var go = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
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

            var text = MakeText(go.transform, label, 20,
                Vector2.zero, Vector2.one);
            text.alignment = TextAnchor.MiddleCenter;
            return button;
        }

        private Text MakeText(Transform parent, string value, int size,
            Vector2 min, Vector2 max)
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.text = value;
            text.fontSize = size;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return text;
        }
    }
}
