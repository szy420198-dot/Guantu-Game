using UnityEngine;
using UnityEngine.UI;

namespace Quantu
{
    public class LifestyleManagementUI : MonoBehaviour
    {
        private Transform root;
        private GameObject window;
        private Text info;
        private Text message;

        public void Initialize(Transform canvas, Transform mainPanel)
        {
            root = canvas;
            var button = MakeButton(root, "个人生活",
                new Vector2(.52f,.05f), new Vector2(.95f,.11f), Open);
            button.GetComponent<Image>().color = new Color(.32f,.38f,.28f);
            BuildWindow();
        }

        private Text MakeText(Transform parent, string value,
            Vector2 min, Vector2 max, int size)
        {
            var go = new GameObject("LifestyleText");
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
            image.color = new Color(.20f,.34f,.44f);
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
            window = new GameObject("LifestyleWindow");
            window.transform.SetParent(root, false);
            var rt = window.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(.04f,.08f);
            rt.anchorMax = new Vector2(.96f,.92f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            window.AddComponent<Image>().color =
                new Color(.07f,.10f,.15f,.98f);

            var title = MakeText(window.transform, "个人生活与消费",
                new Vector2(.05f,.91f), new Vector2(.95f,.98f), 23);
            title.alignment = TextAnchor.MiddleCenter;

            info = MakeText(window.transform, "",
                new Vector2(.07f,.58f), new Vector2(.93f,.89f), 16);
            message = MakeText(window.transform, "",
                new Vector2(.07f,.52f), new Vector2(.93f,.57f), 14);

            MakeButton(window.transform, "日常餐饮 80",
                new Vector2(.05f,.43f), new Vector2(.48f,.50f),
                () => Spend(0));
            MakeButton(window.transform, "日用品 200",
                new Vector2(.52f,.43f), new Vector2(.95f,.50f),
                () => Spend(1));
            MakeButton(window.transform, "交通出行 100",
                new Vector2(.05f,.35f), new Vector2(.48f,.42f),
                () => Spend(2));

            MakeButton(window.transform, "购买服装 1200",
                new Vector2(.52f,.35f), new Vector2(.95f,.42f),
                () => Buy(0));
            MakeButton(window.transform, "购买手机 3500",
                new Vector2(.05f,.27f), new Vector2(.48f,.34f),
                () => Buy(1));
            MakeButton(window.transform, "购买家居用品 1800",
                new Vector2(.52f,.27f), new Vector2(.95f,.34f),
                () => Buy(2));

            MakeButton(window.transform, "看电影 150",
                new Vector2(.05f,.19f), new Vector2(.48f,.26f),
                () => Leisure(0));
            MakeButton(window.transform, "健身休闲 200",
                new Vector2(.52f,.19f), new Vector2(.95f,.26f),
                () => Leisure(1));
            MakeButton(window.transform, "周末旅游 800",
                new Vector2(.05f,.11f), new Vector2(.48f,.18f),
                () => Leisure(2));
            MakeButton(window.transform, "关闭",
                new Vector2(.52f,.11f), new Vector2(.95f,.18f), Close);

            window.SetActive(false);
        }

        private void Open()
        {
            LifestyleSystem.Initialize(GameManager.Instance.Data);
            Refresh();
            window.SetActive(true);
        }

        private void Refresh()
        {
            var d = GameManager.Instance.Data;
            LifestyleSystem.Initialize(d);
            var l = d.lifestyle;

            info.text =
                "当前资金：" + d.money +
                "\n心情：" + l.mood +
                "    生活品质：" + l.quality +
                "    居住舒适度：" + l.comfort +
                "\n健康：" + d.health +
                "    精力：" + d.energy +
                "\n累计消费：" + l.totalExpense +
                "    休闲次数：" + l.leisureCount +
                "\n拥有物品：" +
                (l.belongings.Count == 0 ?
                    "暂无" : string.Join("、", l.belongings.ToArray()));

            message.text = "最近消费：" +
                (l.records.Count == 0 ? "暂无记录" :
                l.records[l.records.Count - 1].description);
        }

        private void Spend(int type)
        {
            Result(GameManager.Instance.LifestyleSpend(type));
        }

        private void Buy(int type)
        {
            Result(GameManager.Instance.LifestyleBuyItem(type));
        }

        private void Leisure(int type)
        {
            Result(GameManager.Instance.LifestyleLeisure(type));
        }

        private void Result(bool success)
        {
            Refresh();
            message.text = success ? "操作成功，数据已保存。" :
                "操作失败：资金不足或当前状态不满足条件。";
        }

        private void Close()
        {
            window.SetActive(false);
        }
    }
}
