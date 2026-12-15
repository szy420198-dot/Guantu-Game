using System;

namespace Guantu
{
    public static class PowerNetworkSystem
    {
        public static void Initialize(PlayerData data)
        {
            if (data == null) return;
            if (data.powerRelations == null)
                data.powerRelations = new PowerRelationData();
            if (data.powerRelations.relations == null)
                data.powerRelations.relations =
                    new System.Collections.Generic.List<PowerRelationRecord>();
        }

        public static PowerRelationRecord Find(
            PlayerData data, string fromId, string toId)
        {
            Initialize(data);
            return data.powerRelations.relations.Find(
                x => x != null && x.fromId == fromId && x.toId == toId);
        }

        public static void ChangeRelation(
            PlayerData data, string fromId, string toId,
            int trustChange, int supportChange, string relation)
        {
            if (data == null || string.IsNullOrWhiteSpace(fromId) ||
                string.IsNullOrWhiteSpace(toId)) return;

            Initialize(data);
            var item = Find(data, fromId, toId);
            if (item == null)
            {
                item = new PowerRelationRecord
                {
                    fromId = fromId,
                    toId = toId
                };
                data.powerRelations.relations.Add(item);
            }

            item.trust = Clamp(item.trust + trustChange);
            item.support = Clamp(item.support + supportChange);
            if (!string.IsNullOrWhiteSpace(relation))
                item.relation = relation;
        }

        public static int GetPlayerSupportBonus(PlayerData data)
        {
            if (data == null) return 0;
            Initialize(data);
            int total = 0;
            int count = 0;
            foreach (var r in data.powerRelations.relations)
            {
                if (r == null || r.toId != "PLAYER") continue;
                total += r.support;
                count++;
            }
            int relationBonus = count == 0 ? 0 :
                (total / count - 50) / 5;
            return ClampBonus(
                relationBonus + FactionSystem.GetPlayerFactionBonus(data));
        }

        public static int CalculateSupport(PlayerData data)
        {
            if (data == null || data.npcDatabase == null ||
                data.npcDatabase.npcs == null) return 0;

            int total = 0;
            int count = 0;
            foreach (var npc in data.npcDatabase.npcs)
            {
                if (npc == null) continue;
                int weight = npc.relationType == NPCRelationType.Superior ? 2 : 1;
                total += npc.evaluation * weight;
                count += weight;
            }
            if (count == 0) return 0;

            return Math.Max(0, Math.Min(100,
                total / count + GetPlayerSupportBonus(data)));
        }

        private static int Clamp(int value)
        {
            return Math.Max(0, Math.Min(100, value));
        }

        private static int ClampBonus(int value)
        {
            return Math.Max(-20, Math.Min(20, value));
        }
    }
}
