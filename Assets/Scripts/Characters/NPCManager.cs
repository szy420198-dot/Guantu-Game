using System.Collections.Generic;

namespace Guantu
{
    public static class NPCManager
    {
        // 创建初始人物列表
        public static List<NPCData> CreateInitialNPCs()
        {
            List<NPCData> npcs = new List<NPCData>();

            npcs.Add(new NPCData
            {
                npcId = "NPC001",
                npcName = "周建国",
                age = 48,
                personality = "严谨、稳重",
                position = "县政府办公室主任",
                department = "县政府办公室",
                ability = 85,
                influence = 80,
                relationType = NPCRelationType.Superior
            });

            npcs.Add(new NPCData
            {
                npcId = "NPC002",
                npcName = "李明远",
                age = 32,
                personality = "积极、务实",
                position = "综合科科员",
                department = "县政府办公室",
                ability = 70,
                influence = 30,
                relationType = NPCRelationType.Colleague
            });

            npcs.Add(new NPCData
            {
                npcId = "NPC003",
                npcName = "陈志强",
                age = 36,
                personality = "好胜、精明",
                position = "县发改局工作人员",
                department = "县发展改革局",
                ability = 78,
                influence = 45,
                relationType = NPCRelationType.Competitor
            });

            return npcs;
        }

        // 按ID查找人物
        public static NPCData FindById(
            List<NPCData> npcs, string npcId)
        {
            if (npcs == null || string.IsNullOrEmpty(npcId))
                return null;

            return npcs.Find(npc => npc.npcId == npcId);
        }

        // 添加新人物
        public static void AddNPC(
            List<NPCData> npcs, NPCData npc)
        {
            if (npcs == null || npc == null) return;

            if (string.IsNullOrEmpty(npc.npcId))
                return;

            if (FindById(npcs, npc.npcId) != null)
                return;

            npcs.Add(npc);
        }
    }
}
