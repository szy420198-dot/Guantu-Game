
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Quantu
{
    public static class HomeSystem
    {
        public static void Initialize(PlayerData data)
        {
            if (data == null) return;
            if (data.homeData == null) data.homeData = new HomePortfolioData();
            if (data.homeData.homes == null)
                data.homeData.homes = new List<PropertyHomeData>();
            if (data.assets == null) data.assets = new AssetPortfolioData();
            if (data.assets.properties == null) return;

            foreach (var property in data.assets.properties)
            {
                if (property == null || string.IsNullOrEmpty(property.id)) continue;
                if (Find(data, property.id) == null)
                    data.homeData.homes.Add(new PropertyHomeData {
                        propertyId = property.id
                    });
            }
        }

        private static PropertyHomeData Find(PlayerData data, string id)
        {
            if (data == null || data.homeData == null ||
                data.homeData.homes == null) return null;
            return data.homeData.homes.Find(x =>
                x != null && x.propertyId == id);
        }

        private static PropertyAsset Property(PlayerData data, string id)
        {
            if (data == null || data.assets == null ||
                data.assets.properties == null) return null;
            return data.assets.properties.Find(x =>
                x != null && x.id == id);
        }

        public static bool UpgradeRenovation(PlayerData data, string id)
        {
            var p = Property(data, id);
            var h = Find(data, id);
            if (p == null || h == null || p.status == 2 ||
                h.renovationLevel >= 3) return false;
            int cost = 1500 + h.renovationLevel * 2000;
            if (data.money < cost) return false;
            data.money -= cost;
            h.renovationLevel++;
            h.comfort = Mathf.Clamp(h.comfort + 12, 0, 100);
            p.value += cost / 2;
            return true;
        }

        public static bool AddRoom(PlayerData data, string id, int type)
        {
            var h = Find(data, id);
            var p = Property(data, id);
            string[] names = { "卧室", "客厅", "厨房", "卫生间" };
            int[] costs = { 1200, 1500, 1300, 800 };
            if (h == null || p == null || p.status == 2 ||
                type < 0 || type >= names.Length) return false;
            if (h.rooms.Exists(x => x != null && x.roomType == type))
                return false;
            if (data.money < costs[type]) return false;
            data.money -= costs[type];
            h.rooms.Add(new HomeRoomData {
                roomType = type, name = names[type]
            });
            h.comfort = Mathf.Clamp(h.comfort + 8, 0, 100);
            return true;
        }

        public static bool BuyFurniture(PlayerData data, string id,
            int roomType, int furnitureType)
        {
            var h = Find(data, id);
            var p = Property(data, id);
            string[] names = { "舒适沙发", "实木床", "厨房套装", "收纳家具" };
            int[] costs = { 900, 1100, 1000, 600 };
            int[] bonuses = { 8, 7, 6, 4 };
            if (h == null || p == null || p.status == 2 ||
                furnitureType < 0 || furnitureType >= names.Length)
                return false;
            if (!h.rooms.Exists(x => x != null && x.roomType == roomType))
                return false;
            if (h.furniture.Exists(x => x != null &&
                x.roomType == roomType && x.name == names[furnitureType]))
                return false;
            if (data.money < costs[furnitureType]) return false;
            data.money -= costs[furnitureType];
            h.furniture.Add(new HomeFurnitureData {
                name = names[furnitureType],
                roomType = roomType,
                price = costs[furnitureType],
                comfortBonus = bonuses[furnitureType]
            });
            h.comfort = Mathf.Clamp(h.comfort + bonuses[furnitureType], 0, 100);
            return true;
        }

        public static bool SetPrimaryResidence(PlayerData data, string id)
        {
            var p = Property(data, id);
            var h = Find(data, id);
            if (p == null || h == null || p.status == 2) return false;
            foreach (var item in data.homeData.homes)
                if (item != null) item.isPrimaryResidence = false;
            h.isPrimaryResidence = true;
            data.homeData.selectedPropertyId = id;
            return true;
        }

        public static void AdvanceMonth(PlayerData data)
        {
            Initialize(data);
            if (data == null || data.homeData == null) return;
            var h = Find(data, data.homeData.selectedPropertyId);
            if (h == null || !h.isPrimaryResidence) return;

            h.cleanliness = Mathf.Max(0, h.cleanliness - 2);
            int furnitureBonus = 0;
            foreach (var f in h.furniture)
                if (f != null) furnitureBonus += f.comfortBonus;
            int roomBonus = h.rooms.Count * 2;
            h.comfort = Mathf.Clamp(
                45 + h.renovationLevel * 8 + roomBonus +
                furnitureBonus + h.cleanliness / 10, 0, 100);

            if (data.lifestyle != null)
                data.lifestyle.comfort = Mathf.Clamp(
                    data.lifestyle.comfort + (h.comfort - 50) / 10, 0, 100);
            if (data.lifestyle != null)
                data.lifestyle.mood = Mathf.Clamp(
                    data.lifestyle.mood + (h.comfort - 50) / 15, 0, 100);
            if (data.family != null)
                data.family.familyHappiness = Mathf.Clamp(
                    data.family.familyHappiness + (h.comfort - 50) / 12,
                    0, 100);
        }
    }
}
