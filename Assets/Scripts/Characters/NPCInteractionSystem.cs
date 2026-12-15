namespace Guantu
{
    public static class NPCInteractionSystem
    {
        // 与人物进行日常交谈
        public static string Talk(NPCData npc)
        {
            if (npc == null) return "人物不存在。";

            NPCRelationshipSystem.ChangeFavorability(npc, 2);

            return npc.npcName + "与你进行了交谈，双方关系有所改善。";
        }

        // 向上级汇报工作
        public static string ReportWork(NPCData npc, bool successful)
        {
            if (npc == null) return "人物不存在。";

            if (npc.relationType != NPCRelationType.Superior)
                return "此人物不是你的上级。";

            if (successful)
            {
                NPCRelationshipSystem.ChangeTrust(npc, 5);
                NPCRelationshipSystem.ChangeEvaluation(npc, 5);
                return "工作汇报顺利，上级对你的工作表示认可。";
            }

            NPCRelationshipSystem.ChangeTrust(npc, -3);
            NPCRelationshipSystem.ChangeEvaluation(npc, -3);
            return "工作汇报效果不佳，需要改进。";
        }

        // 与同事合作
        public static string Cooperate(NPCData npc, bool successful)
        {
            if (npc == null) return "人物不存在。";

            NPCRelationshipSystem.CompleteCooperation(
                npc, successful);

            return successful
                ? "合作顺利，双方建立了更好的工作关系。"
                : "合作出现问题，双方关系受到影响。";
        }
    }
}
