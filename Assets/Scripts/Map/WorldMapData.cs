using System;
using System.Collections.Generic;

namespace Quantu
{
    [Serializable]
    public class WorldMapData
    {
        public string currentUnitId = "";
        public string currentUnitName = "";
        public AdministrativeLevel currentUnitLevel = AdministrativeLevel.Township;

        public string destinationUnitId = "";
        public string destinationUnitName = "";
        public int travelDaysRemaining;
        public int travelTotalDays;
        public int travelCost;
        public string lastTravelMessage = "尚未出行";

        public List<WorldTravelRecord> travelHistory =
            new List<WorldTravelRecord>();
    }

    [Serializable]
    public class WorldTravelRecord
    {
        public string fromUnitName;
        public string toUnitName;
        public int days;
        public int cost;
        public int year;
        public int month;
        public int day;
    }
}
