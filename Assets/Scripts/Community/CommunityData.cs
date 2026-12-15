using System;
using System.Collections.Generic;

namespace Quantu
{
    [Serializable]
    public class CommunityTenant
    {
        public string name;
        public int satisfaction = 70;
        public int contractMonths = 12;
    }

    [Serializable]
    public class CommunityNeighbor
    {
        public string name;
        public int relationship = 50;
        public int visits;
    }

    [Serializable]
    public class PropertyCommunityData
    {
        public string propertyId;
        public CommunityTenant tenant;
        public int security = 60;
        public int greenery = 60;
        public int facilities = 50;
        public int cleanliness = 70;
        public int maintenanceLevel = 80;
        public int propertyFee = 100;
        public List<CommunityNeighbor> neighbors = new List<CommunityNeighbor>();
    }

    [Serializable]
    public class CommunityPortfolioData
    {
        public List<PropertyCommunityData> communities = new List<PropertyCommunityData>();
        public int totalPropertyFees;
        public int totalRepairCosts;
        public int communityEvents;
        public string lastEvent = "";
    }
}
