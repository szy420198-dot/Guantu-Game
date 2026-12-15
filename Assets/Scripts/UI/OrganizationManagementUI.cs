using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Quantu
{
    public class OrganizationManagementUI : MonoBehaviour
    {
        private Transform canvasRoot;
        private GameObject window;
        private Text unitText;
        private Text departmentText;
        private Text personText;
        private Text detailsText;
        private InputField nameInput;
        private InputField countInput;

        private int unitIndex;
        private int departmentIndex;
        private int personIndex;
        private string message = "";

        private List<AdministrativeUnit> Units
        {
            get
            {
                var d = GameManager.Instance.Data.organization;
                return d.administrativeUnits;
            }
        }

        private AdministrativeUnit CurrentUnit
        {
            get
            {
                if (Units == null || Units.Count == 0) return null;
                unitIndex = Mathf.Clamp(unitIndex, 0, Units.Count - 1);
                return Units[unitIndex];
            }
        }

        private string CurrentGovernment
        {
            get
            {
                var u = CurrentUnit;
                return u == null ? "" : u.governmentName;
            }
        }

        private List<OrganizationDepartment> CurrentDepartments()
        {
            var result = new List<OrganizationDepartment>();
            var data = GameManager.Instance.Data.organization;
            if (data.departments == null) return result;

            foreach (var d in data.departments)
                if (d != null && d.isActive &&
                    d.unitName == CurrentGovernment)
                    result.Add(d);

            return result;
        }

        private OrganizationDepartment CurrentDepartment()
        {
            var list = CurrentDepartments();
            if (list.Count == 0) return null;
            departmentIndex = Mathf.Clamp(
                departmentIndex, 0, list.Count - 1);
            return list[departmentIndex];
        }

        private List<PersonnelRecord> ActivePeople()
        {
            var result = new List<PersonnelRecord>();
            var records = GameManager.Instance.Data.personnel.records;
            if (records == null) return result;

            foreach (var p in records)
                if (p != null && p.isActive)
                    result.Add(p);
            return result;
        }

        private PersonnelRecord CurrentPerson()
        {
            var list = ActivePeople();
            if (list.Count == 0) return null;
            personIndex = Mathf.Clamp(personIndex, 0, list.Count - 1);
            return list[personIndex];
        }

        public void Initialize(Transform canvas, Transform mainPanel)
        {
            canvasRoot = canvas;

            var open = MakeButton(mainPanel, "部门编制",
                new Vector2(.52f, .13f), new Vector2(.95f, .19f),
                new Color(.12f, .40f, .36f));
            open.onClick.AddListener(Show);

            window = new GameObject("OrganizationManagementWindow",
                typeof(RectTransform), typeof(Image));
            window.transform.SetParent(canvasRoot, false);
            window.GetComponent<Image>().color =
                new Color(.035f, .055f, .085f, .98f);

            var rect = window.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(.03f, .07f);
            rect.anchorMax = new Vector2(.97f, .94f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            MakeText(window.transform, "政府部门与编制管理", 25,
                new Vector2(.04f, .91f), new Vector2(.76f, .99f));

            var close = MakeButton(window.transform, "关闭",
                new Vector2(.79f, .91f), new Vector2(.96f, .99f),
                new Color(.55f, .20f, .18f));
            close.onClick.AddListener(() => window.SetActive(false));

            unitText = MakeText(window.transform, "", 17,
                new Vector2(.08f, .82f), new Vector2(.92f, .90f));

            var up = MakeButton(window.transform, "上一个行政单位",
                new Vector2(.06f, .75f), new Vector2(.48f, .81f),
                new Color(.16f, .30f, .46f));
            up.onClick.AddListener(() => ChangeUnit(-1));

            var down = MakeButton(window.transform, "下一个行政单位",
                new Vector2(.52f, .75f), new Vector2(.94f, .81f),
                new Color(.16f, .30f, .46f));
            down.onClick.AddListener(() => ChangeUnit(1));

            departmentText = MakeText(window.transform, "", 17,
                new Vector2(.06f, .67f), new Vector2(.94f, .74f));

            var dp = MakeButton(window.transform, "上一个部门",
                new Vector2(.06f, .60f), new Vector2(.48f, .66f),
                new Color(.20f, .34f, .48f));
            dp.onClick.AddListener(() => ChangeDepartment(-1));

            var dn = MakeButton(window.transform, "下一个部门",
                new Vector2(.52f, .60f), new Vector2(.94f, .66f),
                new Color(.20f, .34f, .48f));
            dn.onClick.AddListener(() => ChangeDepartment(1));

            detailsText = MakeText(window.transform, "", 15,
                new Vector2(.07f, .47f), new Vector2(.93f, .59f));
            detailsText.alignment = TextAnchor.MiddleLeft;

            nameInput = MakeInput(window.transform, "新部门名称",
                new Vector2(.07f, .39f), new Vector2(.93f, .45f));

            countInput = MakeInput(window.transform, "编制人数",
                new Vector2(.07f, .32f), new Vector2(.93f, .38f));
            countInput.text = "8";
            countInput.contentType = InputField.ContentType.IntegerNumber;

            var add = MakeButton(window.transform, "新增部门",
                new Vector2(.06f, .25f), new Vector2(.48f, .31f),
                new Color(.12f, .42f, .30f));
            add.onClick.AddListener(AddDepartment);

            var adjust = MakeButton(window.transform, "调整编制",
                new Vector2(.52f, .25f), new Vector2(.94f, .31f),
                new Color(.16f, .34f, .52f));
            adjust.onClick.AddListener(AdjustPositions);

            var remove = MakeButton(window.transform, "撤销空编部门",
                new Vector2(.06f, .18f), new Vector2(.48f, .24f),
                new Color(.52f, .24f, .20f));
            remove.onClick.AddListener(RemoveDepartment);

            var merge = MakeButton(window.transform, "合并到下一个部门",
                new Vector2(.52f, .18f), new Vector2(.94f, .24f),
                new Color(.48f, .32f, .16f));
            merge.onClick.AddListener(MergeDepartments);

            personText = MakeText(window.transform, "", 15,
                new Vector2(.06f, .11f), new Vector2(.94f, .17f));

            var prev = MakeButton(window.transform, "上一名干部",
                new Vector2(.06f, .045f), new Vector2(.48f, .10f),
                new Color(.20f, .30f, .42f));
            prev.onClick.AddListener(() => ChangePerson(-1));

            var transfer = MakeButton(window.transform, "调入所选部门",
                new Vector2(.52f, .045f), new Vector2(.94f, .10f),
                new Color(.12f, .42f, .36f));
            transfer.onClick.AddListener(TransferPerson);

            window.SetActive(false);
        }

        private void Show()
        {
            Refresh();
            window.SetActive(true);
        }

        private void Refresh()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Data == null) return;

            OrganizationSystem.Initialize(gm.Data.organization);
            OrganizationSystem.RebuildOccupancy(
                gm.Data.organization, gm.Data.personnel);

            var u = CurrentUnit;
            unitText.text = u == null
                ? "暂无行政单位"
                : "当前单位：" + u.unitName + "（" + u.governmentName + "）";

            var departments = CurrentDepartments();
            var d = CurrentDepartment();

            departmentText.text = d == null
                ? "当前部门：暂无部门"
                : "当前部门：" + d.departmentName +
                  "  |  " + (departmentIndex + 1) +
                  "/" + departments.Count;

            var stats = OrganizationSystem.GetStatistics(
                gm.Data.organization, CurrentGovernment);

            detailsText.text =
                "单位部门数：" + stats.departmentCount +
                "   总编制：" + stats.authorizedPositions +
                "\n在岗：" + stats.filledPositions +
                "   空缺：" + stats.vacantPositions;

            if (d != null)
                detailsText.text += "\n部门编制：" +
                    d.authorizedPositions + "  在岗：" +
                    d.filledPositions + "  空缺：" +
                    d.VacantPositions +
                    "\n上级部门ID：" +
                    (string.IsNullOrEmpty(d.parentDepartmentId)
                        ? "无" : d.parentDepartmentId);

            if (!string.IsNullOrEmpty(message))
                detailsText.text += "\n" + message;

            var p = CurrentPerson();
            personText.text = p == null
                ? "暂无可调动干部"
                : "待调动：" + p.personName +
                  "（" + p.positionName + "）";
        }

        private void ChangeUnit(int step)
        {
            if (Units == null || Units.Count == 0) return;
            unitIndex = (unitIndex + step + Units.Count) % Units.Count;
            departmentIndex = 0;
            message = "";
            Refresh();
        }

        private void ChangeDepartment(int step)
        {
            var list = CurrentDepartments();
            if (list.Count == 0) return;
            departmentIndex = (departmentIndex + step + list.Count)
                % list.Count;
            message = "";
            Refresh();
        }

        private void ChangePerson(int step)
        {
            var list = ActivePeople();
            if (list.Count == 0) return;
            personIndex = (personIndex + step + list.Count) % list.Count;
            Refresh();
        }

        private bool ReadCount(out int count)
        {
            return int.TryParse(countInput.text, out count) &&
                count >= 0;
        }

        private void AddDepartment()
        {
            var u = CurrentUnit;
            int count;
            if (u == null || string.IsNullOrWhiteSpace(nameInput.text) ||
                !ReadCount(out count))
            {
                message = "请填写部门名称和有效编制人数";
                Refresh();
                return;
            }

            var parent = CurrentDepartment();
            bool ok = GameManager.Instance.OrganizationAddDepartment(
                u.governmentName, nameInput.text.Trim(), count,
                parent == null ? "" : parent.departmentId,
                "通过部门编制管理界面新增");

            message = ok ? "新增部门成功" : "新增失败，请检查名称或行政单位";
            if (ok) departmentIndex = CurrentDepartments().Count - 1;
            Refresh();
        }

        private void AdjustPositions()
        {
            var d = CurrentDepartment();
            int count;
            if (d == null || !ReadCount(out count))
            {
                message = "请选择部门并填写有效人数";
                Refresh();
                return;
            }

            bool ok = GameManager.Instance.OrganizationAdjustPositions(
                CurrentGovernment, d.departmentName, count);
            message = ok ? "编制调整成功" : "调整失败";
            Refresh();
        }

        private void RemoveDepartment()
        {
            var d = CurrentDepartment();
            if (d == null) return;

            bool ok = GameManager.Instance.OrganizationRemoveDepartment(
                CurrentGovernment, d.departmentName);
            message = ok ? "部门已撤销" : "撤销失败：部门可能仍有在岗人员";
            departmentIndex = 0;
            Refresh();
        }

        private void MergeDepartments()
        {
            var list = CurrentDepartments();
            if (list.Count < 2 || CurrentDepartment() == null)
            {
                message = "至少需要两个部门才能合并";
                Refresh();
                return;
            }

            int targetIndex = (departmentIndex + 1) % list.Count;
            var source = list[departmentIndex];
            var target = list[targetIndex];

            bool ok = GameManager.Instance.OrganizationMergeDepartments(
                CurrentGovernment, source.departmentName,
                target.departmentName);

            message = ok
                ? "已将 " + source.departmentName +
                  " 合并到 " + target.departmentName
                : "合并失败";
            departmentIndex = 0;
            Refresh();
        }

        private void TransferPerson()
        {
            var p = CurrentPerson();
            var d = CurrentDepartment();
            if (p == null || d == null)
            {
                message = "请选择干部和目标部门";
                Refresh();
                return;
            }

            bool ok = GameManager.Instance.PersonnelTransfer(
                p.personId, CurrentGovernment, d.departmentName);
            message = ok ? "干部调动成功" : "调动失败：请检查目标部门空缺";
            Refresh();
        }

        private Button MakeButton(
            Transform parent, string label,
            Vector2 min, Vector2 max, Color color)
        {
            var go = new GameObject(label,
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

            var text = MakeText(go.transform, label, 15,
                Vector2.zero, Vector2.one);
            text.alignment = TextAnchor.MiddleCenter;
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

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return text;
        }

        private InputField MakeInput(
            Transform parent, string placeholder,
            Vector2 min, Vector2 max)
        {
            var go = new GameObject("Input_" + placeholder,
                typeof(RectTransform), typeof(Image), typeof(InputField));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color =
                new Color(.13f, .16f, .21f, 1f);

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var input = go.GetComponent<InputField>();
            var text = MakeText(go.transform, "", 16,
                new Vector2(.04f, .05f), new Vector2(.96f, .95f));
            text.alignment = TextAnchor.MiddleLeft;

            var hint = MakeText(go.transform, placeholder, 15,
                new Vector2(.04f, .05f), new Vector2(.96f, .95f));
            hint.alignment = TextAnchor.MiddleLeft;
            hint.color = new Color(.65f, .68f, .72f);

            input.textComponent = text;
            input.placeholder = hint;
            input.targetGraphic = go.GetComponent<Image>();
            return input;
        }
    }
}
