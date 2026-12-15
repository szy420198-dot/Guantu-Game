using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace Guantu
{
    public class NPCLifeManagementUI : MonoBehaviour
    {
        private Transform root;
        private GameObject window;
        private Text details;
        private Text personLabel;
        private List<NPCData> people = new List<NPCData>();
        private int index;

        public void Initialize(Transform canvasRoot, Transform mainPanel)
        {
            root = canvasRoot;

            MakeButton(mainPanel, "NPC人生", new Vector2(.05f,.075f),
                new Vector2(.95f,.125f), new Color(.35f,.30f,.52f),
                OpenPanel);

            window = new GameObject("NPCLifeWindow",
                typeof(RectTransform), typeof(Image));
            window.transform.SetParent(root, false);
            window.GetComponent<Image>().color =
                new Color(.035f,.055f,.085f,.98f);

            var rect = window.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            window.SetActive(false);

            MakeText(window.transform, "NPC人生与成长档案", 32,
                new Vector2(.06f,.91f), new Vector2(.94f,.98f));

            MakeButton(window.transform, "关闭", new Vector2(.76f,.91f),
                new Vector2(.94f,.97f), new Color(.55f,.20f,.18f),
                () => window.SetActive(false));

            details = MakeText(window.transform, "", 21,
                new Vector2(.07f,.27f), new Vector2(.93f,.88f));

            MakeButton(window.transform, "上一位", new Vector2(.05f,.18f),
                new Vector2(.27f,.24f), new Color(.18f,.30f,.43f),
                () => ChangePerson(-1));

            personLabel = MakeText(window.transform, "", 20,
                new Vector2(.30f,.18f), new Vector2(.70f,.24f));

            MakeButton(window.transform, "下一位", new Vector2(.73f,.18f),
                new Vector2(.95f,.24f), new Color(.18f,.30f,.43f),
                () => ChangePerson(1));

            MakeButton(window.transform, "与TA交谈", new Vector2(.12f,.08f),
                new Vector2(.88f,.15f), new Color(.18f,.42f,.34f),
                Talk);

            RefreshData();
        }

        private void OpenPanel()
        {
            RefreshData();
            window.SetActive(true);
        }

        private void RefreshData()
        {
            if (GameManager.Instance == null ||
                GameManager.Instance.Data == null) return;

            NPCLifeSystem.Initialize(GameManager.Instance.Data);
            people = GameManager.Instance.Data.npcDatabase.npcs
                .FindAll(x => x != null);

            if (people.Count == 0) index = 0;
            else index = Mathf.Clamp(index, 0, people.Count - 1);

            RefreshDisplay();
        }

        private NPCData Current()
        {
            return people.Count == 0 ? null : people[index];
        }

        private void ChangePerson(int amount)
        {
            if (people.Count == 0) return;
            index = (index + amount + people.Count) % people.Count;
            RefreshDisplay();
        }

        private void RefreshDisplay()
        {
            if (details == null) return;

            var npc = Current();
            if (npc == null)
            {
                personLabel.text = "暂无NPC";
                details.text = "当前没有可查看的人物档案。";
                return;
            }

            var life = npc.life;
            personLabel.text = npc.npcName;

            string value =
                "【人物档案】\n" +
                "姓名：" + npc.npcName + "\n" +
                "年龄：" + npc.age + "\n" +
                "职务：" + npc.position + "\n" +
                "部门：" + npc.department + "\n" +
                "性格：" + npc.personality + "\n\n" +
                "【能力与关系】\n" +
                "工作能力：" + npc.ability + "\n" +
                "社会影响力：" + npc.influence + "\n" +
                "信任度：" + npc.trust + "\n" +
                "好感度：" + npc.favorability + "\n" +
                "评价：" + npc.evaluation + "\n\n" +
                "【人生与职业成长】\n" +
                "工作经验：" + life.careerExperience + "个月\n" +
                "工作表现：" + life.workPerformance + "\n" +
                "职业进取心：" + life.ambition + "\n" +
                "职业稳定性：" + life.stability + "\n\n" +
                "【近期人生经历】\n";

            int start = Mathf.Max(0, life.history.Count - 5);
            for (int i = life.history.Count - 1; i >= start; i--)
            {
                var item = life.history[i];
                value += item.year + "/" + item.month + " " +
                    item.title + "\n" + item.description + "\n";
            }

            if (life.history.Count == 0)
                value += "暂时没有人生经历记录。\n";

            details.text = value;
        }

        private void Talk()
        {
            var npc = Current();
            if (npc == null) return;

            string result = NPCInteractionSystem.Talk(npc);
            NPCLifeSystem.AddEvent(npc, "人物互动", result,
                GameManager.Instance.Data.year,
                GameManager.Instance.Data.month);

            GameManager.Instance.Save();
            RefreshDisplay();
        }

        private void MakeButton(Transform parent, string title,
            Vector2 min, Vector2 max, Color color, UnityEngine.Events.UnityAction action)
        {
            var obj = new GameObject(title, typeof(RectTransform),
                typeof(Image), typeof(Button));
            obj.transform.SetParent(parent, false);

            var rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            obj.GetComponent<Image>().color = color;
            obj.GetComponent<Button>().onClick.AddListener(action);

            var label = MakeText(obj.transform, title, 20,
                Vector2.zero, Vector2.one);
            label.alignment = TextAnchor.MiddleCenter;
        }

        private Text MakeText(Transform parent, string value, int size,
            Vector2 min, Vector2 max)
        {
            var obj = new GameObject("Text", typeof(RectTransform), typeof(Text));
            obj.transform.SetParent(parent, false);

            var rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var text = obj.GetComponent<Text>();
            text.text = value;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = size;
            text.color = Color.white;
            text.alignment = TextAnchor.UpperLeft;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }
    }
}
