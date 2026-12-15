using System;
using System.Collections.Generic;

namespace Quantu
{
    [Serializable]
    public class PropertyAsset
    {
        public string id;
        public string name;
        public int value;
        public int monthlyRent;
        public int status;
    }

    [Serializable]
    public class VehicleAsset
    {
        public string id;
        public string name;
        public int value;
        public int monthlyMaintenance;
    }

    [Serializable]
    public class AssetPortfolioData
    {
        public List<PropertyAsset> properties = new List<PropertyAsset>();
        public List<VehicleAsset> vehicles = new List<VehicleAsset>();
        public int totalRentIncome;
        public int totalMaintenance;
        public int lastMonthlyNet;
    }
}
