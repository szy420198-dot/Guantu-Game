using System;
using System.Collections.Generic;

namespace Quantu
{
    [Serializable]
    public class TourismAttraction
    {
        public string id;
        public string name;
        public int type;
        public int level = 1;
        public int entryFee = 100;
        public int serviceQuality = 60;
        public int monthlyVisitors;
        public int monthlyRevenue;
        public int monthlyCost;
        public bool isOpen = true;
    }

    [Serializable]
    public class TourismRecord
    {
        public string attractionName;
        public int amount;
        public int year;
        public int month;
        public int day;
    }

    [Serializable]
    public class TourismData
    {
        public List<TourismAttraction> attractions =
            new List<TourismAttraction>();
        public List<TourismRecord> records =
            new List<TourismRecord>();
        public int totalVisits;
        public int totalExpense;
        public int monthlyVisitors;
        public int monthlyRevenue;
        public string lastMessage = "欢迎探索青岚市旅游景点";
    }
}
