using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Guantu
{
    public class PersonnelManagementUI : MonoBehaviour
    {
        private Transform canvasRoot;
        private GameObject window;
        private Text details;
        private RectTransform detailsContent;
        private RectTransform detailsViewport;
        private Text personLabel;
        private Text departmentLabel;
        private Text positionLabel;
        private List<PersonnelRecord> people = new List<PersonnelRecord>();
        private List<OrganizationDepartment> departments = new List<OrganizationDepartment>();
        private readonly OfficialPosition[] positions = (OfficialPosition[])Enum.GetValues(typeof(OfficialPosition));
        private int personIndex;
        private int departmentIndex;
        private int positionIndex;

        public void Initialize(Transform root, Transform mainPanel)
        {
            canvasRoot = root;
            MakeButton(mainPanel, "人事管理", new Vector2(.05f,.015f),
                new Vector2(.95f,.065f), new Color(.20f,.42f,.36f),
                () => { RefreshData(); window.SetActive(true); });

            window = new GameObject("PersonnelWindow", typeof(RectTransform), typeof(Image));
            window.transform.SetParent(canvasRoot, false);
            var bg = window.GetComponent<Image>();
            bg.color = new Color(.035f,.055f,.085f,.98f);
            Stretch(window.GetComponent<RectTransform>());
            window.SetActive(false);

            MakeText(window.transform, "人事管理中心", 34,
                new Vector2(.08f,.91f), new Vector2(.92f,.98f));

            MakeButton(window.transform, "关闭面板", new Vector2(.72f,.91f),
                new Vector2(.94f,.97f), new Color(.55f,.20f,.18f),
                () => window.SetActive(false));

            CreateDetailsScrollArea();

            MakeButton(window.transform, "上一位", new Vector2(.05f,.49f),
                new Vector2(.25f,.55f), new Color(.18f,.30f,.43f),
                () => ChangePerson(-1));
            personLabel = MakeText(window.transform, "", 20,
                new Vector2(.27f,.49f), new Vector2(.73f,.55f));
            MakeButton(window.transform, "下一位", new Vector2(.75f,.49f),
                new Vector2(.95f,.55f), new Color(.18f,.30f,.43f),
                () => ChangePerson(1));

            MakeButton(window.transform, "上一部门", new Vector2(.05f,.41f),
                new Vector2(.25f,.47f), new Color(.18f,.30f,.43f),
                () => ChangeDepartment(-1));
            departmentLabel = MakeText(window.transform, "", 20,
                new Vector2(.27f,.41f), new Vector2(.73f,.47f));
            MakeButton(window.transform, "下一部门", new Vector2(.75f,.41f),
                new Vector2(.95f,.47f), new Color(.18f,.30f,.43f),
                () => ChangeDepartment(1));

            MakeButton(window.transform, "上一职务", new Vector2(.05f,.33f),
                new Vector2(.25f,.39f), new Color(.18f,.30f,.43f),
                () => ChangePosition(-1));
            positionLabel = MakeText(window.transform, "", 20,
                new Vector2(.27f,.33f), new Vector2(.73f,.39f));
            MakeButton(window.transform, "下一职务", new Vector2(.75f,.33f),
                new Vector2(.95f,.39f), new Color(.18f,.30f,.43f),
                () => ChangePosition(1));

            MakeButton(window.transform, "玩家任命晋升", new Vector2(.05f,.24f),
                new Vector2(.48f,.30f), new Color(.12f,.38f,.65f),
                AppointPlayer);
            MakeButton(window.transform, "人员调动", new Vector2(.52f,.24f),
                new Vector2(.95f,.30f), new Color(.16f,.43f,.36f),
                TransferPerson);
            MakeButton(window.transform, "人员免职", new Vector2(.05f,.16f),
                new Vector2(.48f,.22f), new Color(.58f,.22f,.20f),
                RemovePerson);
            MakeButton(window.transform, "NPC干部任命", new Vector2(.52f,.16f),
                new Vector2(.95f,.22f), new Color(.48f,.34f,.14f),
                AppointNPC);
            MakeButton(window.transform, "刷新档案", new Vector2(.20f,.07f),
                new Vector2(.80f,.13f), new Color(.25f,.30f,.40f),
                RefreshData);

            RefreshData();
        }

        private void CreateDetailsScrollArea()
        {
            var scrollObject = new GameObject(
                "PersonnelDetailsScroll",
                typeof(RectTransform), typeof(Image), typeof(ScrollRect));
            scrollObject.transform.SetParent(window.transform, false);

        var scrollImage = scrollObject.GetComponent<Image>();
        scrollImage.color = new Color(1f, 1f, 1f, 0f);
        scrollImage.raycastTarget = true;

            var scrollRect = scrollObject.GetComponent<RectTransform>();
            scrollRect.anchorMin = new Vector2(.07f, .57f);
            scrollRect.anchorMax = new Vector2(.93f, .89f);
            scrollRect.offsetMin = Vector2.zero;
            scrollRect.offsetMax = Vector2.zero;

            var scroll = scrollObject.GetComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 30f;

            var viewport = new GameObject(
                "Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            viewport.transform.SetParent(scrollObject.transform, false);
            var viewportRect = viewport.GetComponent<RectTransform>();
            Stretch(viewportRect);
            viewport.GetComponent<Image>().color = Color.white;
            viewport.GetComponent<Mask>().showMaskGraphic = false;

            var content = new GameObject("Content", typeof(RectTransform));
            content.transform.SetParent(viewport.transform, false);
            detailsContent = content.GetComponent<RectTransform>();
            detailsContent.anchorMin = new Vector2(0, 1);
            detailsContent.anchorMax = new Vector2(1, 1);
            detailsContent.pivot = new Vector2(.5f, 1);
            detailsContent.anchoredPosition = Vector2.zero;
            detailsContent.sizeDelta = Vector2.zero;

            details = MakeText(content.transform, "", 21,
                Vector2.zero, Vector2.one);
            var detailsRect = details.GetComponent<RectTransform>();
            detailsRect.anchorMin = new Vector2(0, 1);
            detailsRect.anchorMax = new Vector2(1, 1);
            detailsRect.pivot = new Vector2(.5f, 1);
            detailsRect.anchoredPosition = Vector2.zero;
            detailsRect.sizeDelta = Vector2.zero;

            detailsViewport = viewportRect;
            scroll.viewport = viewportRect;
            scroll.content = detailsContent;
        }

        private void UpdateDetailsScroll()
        {
            if (details == null || detailsContent == null ||
                detailsViewport == null) return;

            Canvas.ForceUpdateCanvases();

            var detailsRect = details.GetComponent<RectTransform>();
            float textHeight = details.preferredHeight + 10f;
            detailsRect.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Vertical, textHeight);

            float height = Mathf.Max(
                detailsViewport.rect.height, textHeight + 10f);
            detailsContent.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Vertical, height);

            Canvas.ForceUpdateCanvases();
        }

        private void RefreshData()
        {
            var data = GameManager.Instance.Data;
            PersonnelSystem.Initialize(data);
            people = data.personnel.records.FindAll(x => x != null);
            departments = data.organization.departments.FindAll(x => x != null);
            if (people.Count == 0) personIndex = 0;
            else personIndex = Mathf.Clamp(personIndex, 0, people.Count - 1);
            if (departments.Count == 0) departmentIndex = 0;
            else departmentIndex = Mathf.Clamp(departmentIndex, 0, departments.Count - 1);
            positionIndex = Mathf.Clamp(positionIndex, 0, positions.Length - 1);
            RefreshDisplay();
        }

        private void RefreshDisplay()
        {
            if (details == null) return;
            var data = GameManager.Instance.Data;
            var p = CurrentPerson();
            var d = CurrentDepartment();

            personLabel.text = p == null ? "暂无人员" : p.personName;
            departmentLabel.text = d == null ? "暂无部门" : d.departmentName;
            positionLabel.text = positions[positionIndex].ToString();

            string text = "【部门编制】\n";
            foreach (var item in departments)
                text += item.departmentName + "  " + item.filledPositions +
                    "/" + item.authorizedPositions + "\n";

            text += "\n【人员档案】\n";
            if (p != null)
                text += "姓名：" + p.personName + "\n身份：" +
                    (p.isPlayer ? "玩家" : "NPC干部") + "\n职务：" +
                    p.positionName + "\n部门：" + p.departmentName +
                    "\n状态：" + (p.isActive ? "在岗" : "已免职") + "\n";

            text += "\n【最近人事记录】\n";
            var history = data.personnel.history;
            int start = Mathf.Max(0, history.Count - 5);
            for (int i = history.Count - 1; i >= start; i--)
            {
                var h = history[i];
                text += h.year + "/" + h.month + " " + h.personName +
                    " " + h.changeType + "\n";
            }
            details.text = text;
            UpdateDetailsScroll();
        }

        private PersonnelRecord CurrentPerson()
        {
            return people.Count == 0 ? null : people[personIndex];
        }

        private OrganizationDepartment CurrentDepartment()
        {
            return departments.Count == 0 ? null : departments[departmentIndex];
        }

        private void ChangePerson(int step)
        {
            if (people.Count == 0) return;
            personIndex = (personIndex + step + people.Count) % people.Count;
            RefreshDisplay();
        }

        private void ChangeDepartment(int step)
        {
            if (departments.Count == 0) return;
            departmentIndex = (departmentIndex + step + departments.Count) % departments.Count;
            RefreshDisplay();
        }

        private void ChangePosition(int step)
        {
            positionIndex = (positionIndex + step + positions.Length) % positions.Length;
            RefreshDisplay();
        }

        private void AppointPlayer()
        {
            var d = CurrentDepartment();
            if (d == null) return;
            bool ok = GameManager.Instance.PersonnelAppointPlayer(positions[positionIndex], d.departmentName);
            ShowResult(ok, "玩家任命成功", "任命失败：请检查职务等级和部门空缺");
        }

        private void TransferPerson()
        {
            var p = CurrentPerson();
            var d = CurrentDepartment();
            if (p == null || d == null) return;
            bool ok = GameManager.Instance.PersonnelTransfer(p.personId, d.departmentName);
            ShowResult(ok, "调动成功", "调动失败：请检查部门编制或人员档案");
        }

        private void RemovePerson()
        {
            var p = CurrentPerson();
            if (p == null) return;
            bool ok = GameManager.Instance.PersonnelRemove(p.personId);
            ShowResult(ok, "免职成功", "免职失败：人员可能已经免职");
        }

        private void AppointNPC()
        {
            var p = CurrentPerson();
            var d = CurrentDepartment();
            if (p == null || d == null || p.isPlayer) return;
            bool ok = GameManager.Instance.PersonnelAppointNPC(p.personId, d.departmentName);
            ShowResult(ok, "NPC任命成功", "任命失败：请检查人员和部门编制");
        }

        private void ShowResult(bool ok, string success, string failure)
        {
            RefreshData();
            details.text = (ok ? success : failure) + "\n\n" + details.text;
            UpdateDetailsScroll();
        }

        private Button MakeButton(Transform parent, string title,
            Vector2 min, Vector2 max, Color color, UnityEngine.Events.UnityAction action)
        {
            var go = new GameObject(title, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = color;
            var button = go.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(action);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = min; rect.anchorMax = max;
            rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
            var label = MakeText(go.transform, title, 20, Vector2.zero, Vector2.one);
            label.alignment = TextAnchor.MiddleCenter;
            return button;
        }

        private Text MakeText(Transform parent, string value, int size,
            Vector2 min, Vector2 max)
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.text = value;
            t.fontSize = size;
            t.color = Color.white;
            t.alignment = TextAnchor.UpperLeft;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            var r = go.GetComponent<RectTransform>();
            r.anchorMin = min; r.anchorMax = max;
            r.offsetMin = new Vector2(8, 5);
            r.offsetMax = new Vector2(-8, -5);
            return t;
        }

        private static void Stretch(RectTransform r)
        {
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
            r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
        }
    }
}
