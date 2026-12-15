using System;
using System.Collections.Generic;

namespace Quantu
{
    [Serializable]
    public class TransportTripRecord
    {
        public string destination;
        public string modeName;
        public int distanceKm;
        public int cost;
        public int minutes;
        public int year;
        public int month;
        public int day;
    }

    [Serializable]
    public class TransportData
    {
        public int trafficCongestion = 35;
        public int convenience = 60;
        public int totalTrips;
        public int monthlyTrips;
        public int totalDistanceKm;
        public int totalSpent;
        public int privateCarTrips;
        public string lastMessage = "尚未出行";
        public List<TransportTripRecord> history =
            new List<TransportTripRecord>();
    }
}
