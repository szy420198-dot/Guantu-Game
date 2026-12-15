using UnityEngine;
using UnityEngine.UI;

namespace Quantu
{
    public class SocialManagementUI : MonoBehaviour
    {
        private Transform root;
        private GameObject window;
        private Text info;
        private int selectedIndex;

        public void Initialize(Transform canvas, Transform mainPanel)
        {
            root = canvas;
            var button = MakeButton(root, "社交人脉",
                new Vector2(.05f,.05f), new Vector2(.48f,.11f), Open);
            button.GetComponent<Image>().color = new Color(.25f,.38f,.48f);
            BuildWindow();
        }

        private Text MakeText(Transform parent, string value,
            Vector2 min, Vector2 max, int size)
        {
            var go = new GameObject("SocialText");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = min; rt.anchorMax = max;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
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
            rt.anchorMin = min; rt.anchorMax = max;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var image = go.AddComponent<Image>();
            image.color = new Color(.20f,.34f,.44f);
            var b = go.AddComponent<Button>();
            b.targetGraphic = image;
            b.onClick.AddListener(action);
            var t = MakeText(go.transform, label, Vector2.zero, Vector2.one, 16);
            t.alignment = TextAnchor.MiddleCenter;
            t.raycastTarget = false;
            return b;
        }

        private void BuildWindow()
        {
            window = new GameObject("SocialWindow");
            window.transform.SetParent(root, false);
            var rt = window.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(.04f,.08f);
            rt.anchorMax = new Vector2(.96f,.92f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            window.AddComponent<Image>().color = new Color(.07f,.10f,.15f,.98f);

            var title = MakeText(window.transform, "社交关系与人脉网络",
                new Vector2(.05f,.91f), new Vector2(.95f,.98f), 25);
            title.alignment = TextAnchor.MiddleCenter;

            info = MakeText(window.transform, "",
                new Vector2(.07f,.39f), new Vector2(.93f,.89f), 17);

            MakeButton(window.transform, "上一位联系人",
                new Vector2(.05f,.31f), new Vector2(.48f,.37f), Previous);
            MakeButton(window.transform, "下一位联系人",
                new Vector2(.52f,.31f), new Vector2(.95f,.37f), Next);

            MakeButton(window.transform, "交流",
                new Vector2(.05f,.23f), new Vector2(.48f,.29f), () => Act(0));
            MakeButton(window.transform, "拜访（100）",
                new Vector2(.52f,.23f), new Vector2(.95f,.29f), () => Act(1));
            MakeButton(window.transform, "提供帮助（200）",
                new Vector2(.05f,.15f), new Vector2(.48f,.21f), () => Act(2));
            MakeButton(window.transform, "合作（150）",
                new Vector2(.52f,.15f), new Vector2(.95f,.21f), () => Act(3));
            MakeButton(window.transform, "关闭",
                new Vector2(.25f,.04f), new Vector2(.75f,.11f), Close);

            window.SetActive(false);
        }

        private void Open()
        {
            selectedIndex = 0;
            Refresh();
            window.SetActive(true);
        }

        private void Close() { window.SetActive(false); }

        private NPCData Selected()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Data == null ||
                gm.Data.npcDatabase == null ||
                gm.Data.npcDatabase.npcs == null) return null;

            var list = gm.Data.npcDatabase.npcs;
            list.RemoveAll(x => x == null);
            if (list.Count == 0) return null;

            selectedIndex = Mathf.Clamp(selectedIndex, 0, list.Count - 1);
            return list[selectedIndex];
        }

        private void Previous()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Data.npcDatabase.npcs.Count == 0) return;
            selectedIndex--;
            if (selectedIndex < 0)
                selectedIndex = gm.Data.npcDatabase.npcs.Count - 1;
            Refresh();
        }

        private void Next()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Data.npcDatabase.npcs.Count == 0) return;
            selectedIndex++;
            if (selectedIndex >= gm.Data.npcDatabase.npcs.Count)
                selectedIndex = 0;
            Refresh();
        }

        private void Act(int action)
        {
            var npc = Selected();
            if (npc == null)
            {
                Refresh("目前没有联系人。");
                return;
            }

            bool ok = GameManager.Instance.SocialInteract(npc.npcId, action);
            Refresh(ok ? "互动成功，关系已更新。" :
                "互动未成功，请检查资金、精力或联系人数据。");
        }

        private void Refresh(string message = "")
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Data == null) return;

            SocialSystem.Initialize(gm.Data);
            var npc = Selected();
            var social = gm.Data.socialData;

            string s = "人脉影响力：" + social.networkInfluence + "\n";
            s += "累计社交次数：" + social.totalInteractions + "\n";
            s += "联系人数量：" + social.contacts.Count + "\n";
            s += "当前资金：" + gm.Data.money +
                "    精力：" + gm.Data.energy + "\n\n";

            if (npc == null) s += "暂无联系人";
            else
            {
                s += "姓名：" + npc.npcName + "\n";
                s += "关系：" + SocialSystem.GetRelationName(npc) + "\n";
                s += "职务：" + npc.position + "\n";
                s += "部门：" + npc.department + "\n";
                s += "单位：" + npc.unitName + "\n";
                s += "信任度：" + npc.trust + "\n";
                s += "好感度：" + npc.favorability + "\n";
                s += "对你的评价：" + npc.evaluation + "\n";
            }

            if (social.history.Count > 0)
                s += "\n最近经历：" + social.history[social.history.Count - 1];

            if (!string.IsNullOrEmpty(message))
                s += "\n\n" + message;

            info.text = s;
        }
    }
}
