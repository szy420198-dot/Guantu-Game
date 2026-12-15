using System;
using System.Collections.Generic;

namespace Quantu
{
    [Serializable]
    public class LifestyleRecord
    {
        public string description;
        public int amount;
        public string date;
    }

    [Serializable]
    public class LifestyleData
    {
        public int mood = 70;
        public int quality = 50;
        public int comfort = 50;
        public List<string> belongings = new List<string>();
        public List<LifestyleRecord> records = new List<LifestyleRecord>();
        public int totalExpense;
        public int leisureCount;
    }
}
