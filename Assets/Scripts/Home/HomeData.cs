
using System;
using System.Collections.Generic;

namespace Quantu
{
    [Serializable]
    public class HomeRoomData
    {
        public int roomType;
        public string name;
        public int quality = 1;
    }

    [Serializable]
    public class HomeFurnitureData
    {
        public string name;
        public int roomType;
        public int comfortBonus;
        public int price;
    }

    [Serializable]
    public class PropertyHomeData
    {
        public string propertyId;
        public int renovationLevel;
        public int cleanliness = 80;
        public int comfort = 50;
        public bool isPrimaryResidence;
        public List<HomeRoomData> rooms = new List<HomeRoomData>();
        public List<HomeFurnitureData> furniture = new List<HomeFurnitureData>();
    }

    [Serializable]
    public class HomePortfolioData
    {
        public List<PropertyHomeData> homes = new List<PropertyHomeData>();
        public string selectedPropertyId;
    }
}
