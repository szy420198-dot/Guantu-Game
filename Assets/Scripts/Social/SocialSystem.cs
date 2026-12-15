using System;

namespace Quantu
{
    public static class SocialSystem
    {
        public static void Initialize(PlayerData data)
        {
            if (data == null) return;
            if (data.socialData == null) data.socialData = new SocialData();
            if (data.socialData.contacts == null)
                data.socialData.contacts = new System.Collections.Generic.List<SocialContact>();
            if (data.socialData.history == null)
                data.socialData.history = new System.Collections.Generic.List<string>();

            if (data.npcDatabase == null)
                data.npcDatabase = new NPCDatabase();
            data.npcDatabase.Initialize();

            foreach (var npc in data.npcDatabase.npcs)
            {
                if (npc == null || string.IsNullOrEmpty(npc.npcId)) continue;
                EnsureContact(data, npc);
            }
        }

        private static SocialContact EnsureContact(PlayerData data, NPCData npc)
        {
            var contact = data.socialData.contacts.Find(
                x => x != null && x.npcId == npc.npcId);
            if (contact == null)
            {
                contact = new SocialContact {
                    npcId = npc.npcId,
                    source = npc.relationType == NPCRelationType.Friend
                        ? "朋友" : "职场结识"
                };
                data.socialData.contacts.Add(contact);
            }
            return contact;
        }

        public static bool Interact(PlayerData data, string npcId, int action)
        {
            Initialize(data);
            if (data == null || data.npcDatabase == null) return false;

            NPCData npc = data.npcDatabase.Find(npcId);
            if (npc == null) return false;

            int cost = action == 1 ? 100 : action == 2 ? 200 : action == 3 ? 150 : 0;
            int energy = action == 3 ? 5 : action == 2 ? 3 : 2;
            if (data.money < cost || data.energy < energy) return false;

            data.money -= cost;
            data.energy = Math.Max(0, data.energy - energy);

            string description = "";
            switch (action)
            {
                case 0:
                    NPCRelationshipSystem.ChangeFavorability(npc, 3);
                    NPCRelationshipSystem.ChangeTrust(npc, 1);
                    description = "交流";
                    break;
                case 1:
                    NPCRelationshipSystem.ChangeFavorability(npc, 5);
                    NPCRelationshipSystem.ChangeTrust(npc, 3);
                    description = "拜访";
                    break;
                case 2:
                    NPCRelationshipSystem.ChangeFavorability(npc, 4);
                    NPCRelationshipSystem.ChangeTrust(npc, 5);
                    NPCRelationshipSystem.ChangeEvaluation(npc, 3);
                    description = "提供帮助";
                    break;
                case 3:
                    NPCRelationshipSystem.CompleteCooperation(npc, true);
                    description = "合作";
                    break;
                default:
                    return false;
            }

            var contact = EnsureContact(data, npc);
            contact.interactionCount++;
            contact.lastInteractionDay = data.daysPassed;
            contact.lastInteraction = description;

            data.socialData.totalInteractions++;
            data.socialData.networkInfluence = Math.Min(100,
                data.socialData.networkInfluence + 1);

            data.socialData.history.Add(
                data.year + "年" + data.month + "月" + data.day +
                "日：与" + npc.npcName + description + "。");

            if (data.socialData.history.Count > 100)
                data.socialData.history.RemoveAt(0);

            if (npc.favorability >= 75 &&
                npc.relationType != NPCRelationType.Superior &&
                npc.relationType != NPCRelationType.Subordinate &&
                npc.relationType != NPCRelationType.Family)
                npc.relationType = NPCRelationType.Friend;

            return true;
        }

        public static string GetRelationName(NPCData npc)
        {
            if (npc == null) return "未知";
            switch (npc.relationType)
            {
                case NPCRelationType.Superior: return "上级";
                case NPCRelationType.Colleague: return "同事";
                case NPCRelationType.Subordinate: return "下属";
                case NPCRelationType.Competitor: return "竞争者";
                case NPCRelationType.Friend: return "朋友";
                case NPCRelationType.Family: return "家人";
                default: return "联系人";
            }
        }
    }
}
