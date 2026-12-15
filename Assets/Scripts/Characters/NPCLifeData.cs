using System;
using System.Collections.Generic;

namespace Guantu
{
    [Serializable]
    public class NPCLifeEvent
    {
        public string title;
        public string description;
        public int year;
        public int month;
    }

    [Serializable]
    public class NPCLifeProfile
    {
        public int careerExperience;
        public int workPerformance = 50;
        public int ambition = 50;
        public int stability = 50;
        public int lastPromotionYear;
        public List<NPCLifeEvent> history = new List<NPCLifeEvent>();
    }
}
