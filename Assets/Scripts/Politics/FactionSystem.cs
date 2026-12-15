using System;

namespace Guantu
{
    public static class FactionSystem
    {
        public static void Initialize(PlayerData data)
        {
            if (data == null) return;
            if (data.factionData == null)
                data.factionData = new FactionData();
            if (data.factionData.factions == null)
                data.factionData.factions =
                    new System.Collections.Generic.List<FactionRecord>();
            foreach (var f in data.factionData.factions)
                if (f != null && f.members == null)
                    f.members = new System.Collections.Generic.List<FactionMemberData>();
        }

        public static FactionRecord Find(PlayerData data, string id)
        {
            Initialize(data);
            return data.factionData.factions.Find(
                x => x != null && x.factionId == id);
        }

        public static bool Create(PlayerData data, string name, string leaderId)
        {
            Initialize(data);
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(leaderId)) return false;

            var existing = data.factionData.factions.Find(
                x => x != null && x.factionName == name);
            if (existing != null) return false;

            var faction = new FactionRecord
            {
                factionId = Guid.NewGuid().ToString("N"),
                factionName = name,
                leaderId = leaderId,
                influence = 20
            };
            faction.members.Add(new FactionMemberData
            {
                personId = leaderId,
                personName = leaderId == "PLAYER" ? data.playerName : leaderId,
                role = "派系领袖",
                loyalty = 100
            });
            data.factionData.factions.Add(faction);
            return true;
        }

        public static bool Join(PlayerData data, string factionId, string personId)
        {
            var f = Find(data, factionId);
            if (f == null || string.IsNullOrWhiteSpace(personId)) return false;
            if (f.members.Exists(x => x != null && x.personId == personId))
                return false;

            f.members.Add(new FactionMemberData
            {
                personId = personId,
                personName = personId == "PLAYER" ? data.playerName : personId
            });
            f.influence = Math.Min(100, f.influence + 2);
            return true;
        }

        public static bool Leave(PlayerData data, string factionId, string personId)
        {
            var f = Find(data, factionId);
            if (f == null || f.leaderId == personId) return false;
            int removed = f.members.RemoveAll(
                x => x != null && x.personId == personId);
            if (removed > 0)
                f.influence = Math.Max(0, f.influence - 2);
            return removed > 0;
        }

        public static void ChangeInfluence(FactionRecord faction, int amount)
        {
            if (faction == null) return;
            faction.influence = Math.Max(0, Math.Min(100,
                faction.influence + amount));
        }

        public static int GetPlayerFactionBonus(PlayerData data)
        {
            Initialize(data);
            int bonus = 0;
            foreach (var f in data.factionData.factions)
            {
                if (f == null || f.members == null) continue;
                var member = f.members.Find(
                    x => x != null && x.personId == "PLAYER");
                if (member != null)
                    bonus += (f.influence - 50) / 10 + (member.loyalty - 50) / 20;
            }
            return Math.Max(-10, Math.Min(10, bonus));
        }
    }
}
