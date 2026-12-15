using System;
using System.Collections.Generic;

namespace Guantu
{
    [Serializable]
    public class NPCDatabase
    {
        public List<NPCData> npcs = new List<NPCData>();

        public void Initialize()
        {
            if (npcs == null)
                npcs = new List<NPCData>();

            if (npcs.Count == 0)
                npcs = NPCManager.CreateInitialNPCs();
        }

        public NPCData Find(string npcId)
        {
            return NPCManager.FindById(npcs, npcId);
        }

        public void Add(NPCData npc)
        {
            NPCManager.AddNPC(npcs, npc);
        }
    }
}
