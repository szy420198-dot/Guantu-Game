using System;
using System.Collections.Generic;

namespace Guantu
{
    [Serializable]
    public class CrisisRecord
    {
        public string title;
        public string description;
        public string result;
        public int response;
        public int dateYear;
        public int dateMonth;
        public int dateDay;
    }

    [Serializable]
    public class CrisisData
    {
        public CrisisRecord activeCrisis;
        public List<CrisisRecord> history = new List<CrisisRecord>();
        public int governmentCredibility = 50;
        public int totalResolved = 0;
        public int totalInvestment = 0;
    }
}
