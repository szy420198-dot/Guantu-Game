using UnityEngine;

namespace Guantu
{
    public static class NPCLifeSystem
    {
        public static void Initialize(PlayerData data)
        {
            if (data == null) return;
            if (data.npcDatabase == null)
                data.npcDatabase = new NPCDatabase();

            data.npcDatabase.Initialize();

            foreach (var npc in data.npcDatabase.npcs)
            {
                if (npc == null) continue;
                if (npc.life == null)
                    npc.life = new NPCLifeProfile();
                if (npc.life.history == null)
                    npc.life.history = new System.Collections.Generic.List<NPCLifeEvent>();
            }
        }

        public static void AdvanceMonth(PlayerData data)
        {
            if (data == null) return;
            Initialize(data);

            foreach (var npc in data.npcDatabase.npcs)
            {
                if (npc == null) continue;

                var life = npc.life;
                life.careerExperience++;

                life.workPerformance = Mathf.Clamp(
                    life.workPerformance + Random.Range(-2, 3), 0, 100);

                if (life.workPerformance >= 65 && Random.Range(0, 100) < 25)
                    npc.ability = Mathf.Clamp(npc.ability + 1, 0, 100);

                if (life.workPerformance >= 75 && Random.Range(0, 100) < 15)
                    npc.influence = Mathf.Clamp(npc.influence + 1, 0, 100);

                if (Random.Range(0, 100) < 12)
                {
                    AddEvent(npc, "工作经历",
                        "本月参与日常工作，积累了新的工作经验。",
                        data.year, data.month);
                }
            }
        }

        public static void AdvanceYear(PlayerData data, int year)
        {
            if (data == null) return;
            Initialize(data);

            foreach (var npc in data.npcDatabase.npcs)
            {
                if (npc == null) continue;

                npc.age++;
                var life = npc.life;
                int score = npc.ability + life.workPerformance + life.ambition;

                if (score >= 225 &&
                    life.careerExperience >= 12 &&
                    year - life.lastPromotionYear >= 2)
                {
                    npc.position =
                        (npc.position ?? "普通工作人员").Replace("（晋升）", "") + "（晋升）";
                    npc.ability = Mathf.Clamp(npc.ability + 2, 0, 100);
                    npc.influence = Mathf.Clamp(npc.influence + 3, 0, 100);
                    life.lastPromotionYear = year;

                    AddEvent(npc, "职业晋升",
                        "凭借工作表现和能力积累，获得了职业发展机会。",
                        year, 1);
                }
                else
                {
                    AddEvent(npc, "年度工作评估",
                        "完成年度工作评估，职业发展情况有所更新。",
                        year, 1);
                }
            }
        }

        public static void AddEvent(
            NPCData npc, string title, string description, int year, int month)
        {
            if (npc == null) return;

            if (npc.life == null)
                npc.life = new NPCLifeProfile();

            if (npc.life.history == null)
                npc.life.history = new System.Collections.Generic.List<NPCLifeEvent>();

            npc.life.history.Add(new NPCLifeEvent
            {
                title = title,
                description = description,
                year = year,
                month = month
            });

            while (npc.life.history.Count > 50)
                npc.life.history.RemoveAt(0);
        }
    }
}
