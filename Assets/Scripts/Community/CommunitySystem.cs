using System;
using System.Collections.Generic;
using UnityEngine;

namespace Quantu
{
    public static class CommunitySystem
    {
        public static void Initialize(PlayerData data)
        {
            if (data == null) return;
            if (data.communityData == null)
                data.communityData = new CommunityPortfolioData();
            if (data.communityData.communities == null)
                data.communityData.communities = new List<PropertyCommunityData>();
            if (data.assets == null || data.assets.properties == null) return;

            foreach (var p in data.assets.properties)
            {
                if (p == null || string.IsNullOrEmpty(p.id)) continue;
                if (Find(data, p.id) == null)
                    data.communityData.communities.Add(
                        new PropertyCommunityData { propertyId = p.id });
            }
            data.communityData.communities.RemoveAll(x =>
                x == null || !data.assets.properties.Exists(p =>
                    p != null && p.id == x.propertyId));
        }

        private static PropertyCommunityData Find(PlayerData data, string id)
        {
            if (data == null || data.communityData == null ||
                data.communityData.communities == null) return null;
            return data.communityData.communities.Find(x =>
                x != null && x.propertyId == id);
        }

        private static PropertyAsset Property(PlayerData data, string id)
        {
            if (data == null || data.assets == null ||
                data.assets.properties == null) return null;
            return data.assets.properties.Find(x => x != null && x.id == id);
        }

        public static bool SetTenant(PlayerData data, string id, string name)
        {
            Initialize(data);
            var p = Property(data, id);
            var c = Find(data, id);
            if (p == null || c == null || p.status != 2 ||
                string.IsNullOrWhiteSpace(name)) return false;
            c.tenant = new CommunityTenant { name = name.Trim() };
            return true;
        }

        public static bool RemoveTenant(PlayerData data, string id)
        {
            Initialize(data);
            var p = Property(data, id);
            var c = Find(data, id);
            if (p == null || c == null || c.tenant == null) return false;

            c.tenant = null;
            p.status = 0;

            if (data.homeData != null)
            {
                var home = data.homeData.homes.Find(
                    x => x != null && x.propertyId == id);
                if (home != null) home.isPrimaryResidence = false;
                if (data.homeData.selectedPropertyId == id)
                    data.homeData.selectedPropertyId = "";
            }
            return true;
        }

        public static bool Upgrade(PlayerData data, string id, int type)
        {
            var c = Find(data, id);
            if (c == null || type < 0 || type > 2) return false;
            int cost = type == 0 ? 1200 : type == 1 ? 1500 : 1800;
            if (data.money < cost) return false;
            data.money -= cost;
            if (type == 0) c.greenery = Mathf.Clamp(c.greenery + 15, 0, 100);
            if (type == 1) c.security = Mathf.Clamp(c.security + 15, 0, 100);
            if (type == 2) c.facilities = Mathf.Clamp(c.facilities + 15, 0, 100);
            return true;
        }

        public static bool Repair(PlayerData data, string id)
        {
            var c = Find(data, id);
            if (c == null || c.maintenanceLevel >= 100 || data.money < 800)
                return false;
            data.money -= 800;
            c.maintenanceLevel = Mathf.Clamp(c.maintenanceLevel + 25, 0, 100);
            c.cleanliness = Mathf.Clamp(c.cleanliness + 10, 0, 100);
            data.communityData.totalRepairCosts += 800;
            return true;
        }

        public static bool AddNeighbor(PlayerData data,string id,string name)
  {
   Initialize(data);
   var c=Find(data,id);
   if(c==null||string.IsNullOrWhiteSpace(name)||c.neighbors.Count>=10) return false;
   name=name.Trim();
   if(c.neighbors.Exists(x=>x!=null&&x.name==name)) return false;
   c.neighbors.Add(new CommunityNeighbor{name=name});
   return true;
  }

  public static bool VisitNeighbor(PlayerData data, string id, int index)
        {
            var c = Find(data, id);
            if (c == null || index < 0 || index >= c.neighbors.Count ||
                data.energy < 3) return false;
            data.energy -= 3;
            var n = c.neighbors[index];
            n.relationship = Mathf.Clamp(n.relationship + 8, 0, 100);
            n.visits++;
            return true;
        }

        public static void AdvanceMonth(PlayerData data)
        {
            Initialize(data);
            if (data == null || data.communityData == null) return;
            int fees = 0;
            foreach (var c in data.communityData.communities)
            {
                if (c == null) continue;
                fees += Math.Max(0, c.propertyFee);
                c.cleanliness = Mathf.Max(0, c.cleanliness - 2);
                c.maintenanceLevel = Mathf.Max(0, c.maintenanceLevel - 1);
                if (c.tenant != null)
                {
                    c.tenant.contractMonths = Math.Max(0,
                        c.tenant.contractMonths - 1);
                    c.tenant.satisfaction = Mathf.Clamp(
                        c.tenant.satisfaction +
                        (c.security + c.cleanliness - 100) / 30, 0, 100);
                }
            }
            data.communityData.totalPropertyFees = fees;
            data.money -= fees;

            var home = data.homeData == null ? null :
                data.homeData.homes.Find(x => x != null && x.isPrimaryResidence);
            if (home != null)
            {
                var c = Find(data, home.propertyId);
                if (c != null)
                {
                    int score = (c.security + c.greenery +
                        c.facilities + c.cleanliness) / 4;
                    home.comfort = Mathf.Clamp(home.comfort +
                        (score - 50) / 15, 0, 100);
                    if (data.family != null)
                        data.family.familyHappiness = Mathf.Clamp(
                            data.family.familyHappiness + (score - 50) / 20,
                            0, 100);
                }
            }

            if (data.daysPassed % 90 == 0 &&
                data.communityData.communities.Count > 0)
            {
                data.communityData.communityEvents++;
                data.communityData.lastEvent = "社区开展环境与安全联合整治";
                foreach (var c in data.communityData.communities)
                    if (c != null)
                    {
                        c.security = Mathf.Clamp(c.security + 2, 0, 100);
                        c.cleanliness = Mathf.Clamp(c.cleanliness + 3, 0, 100);
                    }
            }
        }
    }
}
