using System;
using System.Collections.Generic;

namespace Quantu
{
    [Serializable]
    public class SocialContact
    {
        public string npcId;
        public string source = "职场结识";
        public int interactionCount;
        public int lastInteractionDay;
        public string lastInteraction = "";
    }

    [Serializable]
    public class SocialData
    {
        public List<SocialContact> contacts = new List<SocialContact>();
        public List<string> history = new List<string>();
        public int totalInteractions;
        public int networkInfluence;
    }
}
