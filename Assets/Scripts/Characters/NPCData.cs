using System;

namespace Guantu
{
    public enum NPCRelationType
    {
        Superior = 0,       // 上级
        Colleague = 1,      // 同事
        Subordinate = 2,    // 下属
        Competitor = 3,     // 竞争者
        Friend = 4,         // 朋友
        Family = 5          // 家人
    }

    [Serializable]
    public class NPCData
    {
        public string npcId;
        public string npcName = "未命名人物";
        public int age = 35;
        public string personality = "稳重";
        public string position = "普通工作人员";
        public string department = "综合办公室";
        public string unitName = "青岚县人民政府";

        // 人物能力
        public int ability = 50;
        public int influence = 30;

        // 与玩家的关系，范围0-100
        public int trust = 50;
        public int favorability = 50;
        public int evaluation = 50;

        public NPCRelationType relationType =
            NPCRelationType.Colleague;

        public string background = "";
        public NPCLifeProfile life = new NPCLifeProfile();
    }
}
