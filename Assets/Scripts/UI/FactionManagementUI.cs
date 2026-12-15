using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Guantu
{
    public class FactionManagementUI : MonoBehaviour
    {
        private Transform root;
        private GameObject window;
        private Text info;
        private List<FactionRecord> factions = new List<FactionRecord>();
        private int index;

        public void Initialize(Transform canvas, Transform panel)
        {
            root = canvas;
            MakeButton(panel, "派系管理", new Vector2(.65f,.92f),
                new Vector2(.95f,.98f), () =>
                {
                    Refresh();
                    window.SetActive(true);
                });

            window = new GameObject("FactionWindow",
                typeof(RectTransform), typeof(Image));
            window.transform.SetParent(root, false);
            window.GetComponent<Image>().color =
                new Color(.035f,.055f,.085f,.98f);
            Stretch(window.GetComponent<RectTransform>());
            window.SetActive(false);

            MakeText(window.transform, "官场派系与权力关系", 32,
                new Vector2(.08f,.88f), new Vector2(.92f,.97f));

            MakeButton(window.transform, "关闭", new Vector2(.76f,.91f),
                new Vector2(.94f,.97f), () => window.SetActive(false));

            info = MakeText(window.transform, "", 23,
                new Vector2(.08f,.40f), new Vector2(.92f,.86f));

            MakeButton(window.transform, "上一派系", new Vector2(.05f,.31f),
                new Vector2(.45f,.38f), () => Change(-1));
            MakeButton(window.transform, "下一派系", new Vector2(.55f,.31f),
                new Vector2(.95f,.38f), () => Change(1));

            MakeButton(window.transform, "创建新派系", new Vector2(.05f,.22f),
                new Vector2(.48f,.29f), Create);
            MakeButton(window.transform, "加入当前派系", new Vector2(.52f,.22f),
                new Vector2(.95f,.29f), Join);

            MakeButton(window.transform, "退出当前派系", new Vector2(.05f,.12f),
                new Vector2(.48f,.19f), Leave);
            MakeButton(window.transform, "刷新派系资料", new Vector2(.52f,.12f),
                new Vector2(.95f,.19f), Refresh);

            Refresh();
        }

        private void Refresh()
        {
            FactionSystem.Initialize(GameManager.Instance.Data);
            factions = GameManager.Instance.Data.factionData.factions;
            if (factions == null) factions = new List<FactionRecord>();
            index = factions.Count == 0 ? 0 :
                Mathf.Clamp(index, 0, factions.Count - 1);

            if (info == null) return;

            int support = PowerNetworkSystem.CalculateSupport(
                GameManager.Instance.Data);

            string result = "玩家综合支持度：" + support + "\n\n";
            result += "派系数量：" + factions.Count + "\n\n";

            if (factions.Count == 0)
                result += "当前没有已建立的派系。\n可以创建第一个派系。";
            else
            {
                var f = factions[index];
                result += "当前派系：" + f.factionName + "\n";
                result += "派系领袖：" + f.leaderId + "\n";
                result += "派系影响力：" + f.influence + "\n";
                result += "成员数量：" + f.members.Count + "\n\n";
                result += "【成员名单】\n";
                foreach (var m in f.members)
                    if (m != null)
                        result += m.personName + "（" + m.role +
                            "，忠诚度 " + m.loyalty + "）\n";
            }
            info.text = result;
        }

        private void Change(int step)
        {
            if (factions.Count == 0) return;
            index = (index + step + factions.Count) % factions.Count;
            Refresh();
        }

        private void Create()
        {
            int number = GameManager.Instance.Data.factionData.factions.Count + 1;
            bool ok = GameManager.Instance.CreateFaction(
                "青岚政治协作派系" + number);
            Refresh();
            info.text = (ok ? "派系创建成功！" : "创建失败。") + "\n\n" + info.text;
        }

        private void Join()
        {
            if (factions.Count == 0) return;
            bool ok = GameManager.Instance.JoinFaction(factions[index].factionId);
            Refresh();
            info.text = (ok ? "加入派系成功！" : "加入失败：可能已经是成员。")
                + "\n\n" + info.text;
        }

        private void Leave()
        {
            if (factions.Count == 0) return;
            bool ok = GameManager.Instance.LeaveFaction(factions[index].factionId);
            Refresh();
            info.text = (ok ? "退出派系成功！" :
                "退出失败：领袖不能直接退出，或你不是成员。")
                + "\n\n" + info.text;
        }

        private Button MakeButton(Transform parent, string title,
            Vector2 min, Vector2 max, UnityEngine.Events.UnityAction action)
        {
            var go = new GameObject(title,
                typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = new Color(.17f,.34f,.48f);
            var b = go.GetComponent<Button>();
            b.targetGraphic = image;
            b.onClick.AddListener(action);

            var t = MakeText(go.transform, title, 21, Vector2.zero, Vector2.one);
            t.alignment = TextAnchor.MiddleCenter;
            var r = go.GetComponent<RectTransform>();
            r.anchorMin = min;
            r.anchorMax = max;
            r.offsetMin = Vector2.zero;
            r.offsetMax = Vector2.zero;
            return b;
        }

        private Text MakeText(Transform parent, string value, int size,
            Vector2 min, Vector2 max)
        {
            var go = new GameObject("Text",
                typeof(RectTransform), typeof(Text));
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
            r.anchorMin = min;
            r.anchorMax = max;
            r.offsetMin = new Vector2(8,5);
            r.offsetMax = new Vector2(-8,-5);
            return t;
        }

        private static void Stretch(RectTransform r)
        {
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = Vector2.zero;
            r.offsetMax = Vector2.zero;
        }
    }
}
