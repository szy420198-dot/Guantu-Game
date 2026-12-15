using System;
using System.Collections.Generic;

namespace Quantu
{
    [Serializable]
    public class CommerceFacility
    {
        public string id;
        public string name;
        public int type;
        public int level = 1;
        public int serviceQuality = 60;
        public int monthlyRevenue;
        public int monthlyCost;
        public int visitors;
        public bool isOpen = true;
    }

    [Serializable]
    public class CommerceRecord
    {
        public string facilityName;
        public string itemName;
        public int amount;
        public int year;
        public int month;
        public int day;
    }

    [Serializable]
    public class CommerceData
    {
        public List<CommerceFacility> facilities =
            new List<CommerceFacility>();
        public List<CommerceRecord> records =
            new List<CommerceRecord>();
        public int totalVisits;
        public int totalExpense;
        public int monthlyRevenue;
        public int monthlyVisitors;
        public string lastMessage = "欢迎来到城市商业中心";
    }
}
