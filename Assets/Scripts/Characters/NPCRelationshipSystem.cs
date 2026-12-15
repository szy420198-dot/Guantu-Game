namespace Guantu
{
    public static class NPCRelationshipSystem
    {
        // 调整信任度
        public static void ChangeTrust(NPCData npc, int amount)
        {
            if (npc == null) return;
            npc.trust = Clamp(npc.trust + amount);
        }

        // 调整好感度
        public static void ChangeFavorability(NPCData npc, int amount)
        {
            if (npc == null) return;
            npc.favorability = Clamp(npc.favorability + amount);
        }

        // 调整对玩家的评价
        public static void ChangeEvaluation(NPCData npc, int amount)
        {
            if (npc == null) return;
            npc.evaluation = Clamp(npc.evaluation + amount);
        }

        // 根据一次工作合作改变关系
        public static void CompleteCooperation(
            NPCData npc, bool successful)
        {
            if (npc == null) return;

            if (successful)
            {
                ChangeTrust(npc, 5);
                ChangeFavorability(npc, 3);
                ChangeEvaluation(npc, 5);
            }
            else
            {
                ChangeTrust(npc, -5);
                ChangeFavorability(npc, -2);
                ChangeEvaluation(npc, -5);
            }
        }

        private static int Clamp(int value)
        {
            if (value < 0) return 0;
            if (value > 100) return 100;
            return value;
        }
    }
}
