using System;

namespace Quantu
{
    public static class AssetSystem
    {
        public static void Initialize(PlayerData data)
        {
            if (data == null) return;
            if (data.assets == null) data.assets = new AssetPortfolioData();
            if (data.assets.properties == null)
                data.assets.properties = new System.Collections.Generic.List<PropertyAsset>();
            if (data.assets.vehicles == null)
                data.assets.vehicles = new System.Collections.Generic.List<VehicleAsset>();
        }

        public static bool BuyProperty(PlayerData data, string name, int price, int rent)
        {
            Initialize(data);
            if (data == null || string.IsNullOrWhiteSpace(name) ||
                price <= 0 || rent < 0 || data.money < price) return false;

            data.money -= price;
            data.assets.properties.Add(new PropertyAsset {
                id = Guid.NewGuid().ToString("N"),
                name = name, value = price, monthlyRent = rent, status = 0
            });
            return true;
        }

        public static bool SetPropertyStatus(PlayerData data, string id, int status)
        {
            Initialize(data);
            if (status < 0 || status > 2) return false;
            var item = data.assets.properties.Find(x => x.id == id);
            if (item == null) return false;
            item.status = status;
            return true;
        }

        public static bool SellProperty(PlayerData data, string id)
        {
            Initialize(data);
            var item = data.assets.properties.Find(x => x.id == id);
            if (item == null) return false;
            data.money += Math.Max(1, item.value);
            data.assets.properties.Remove(item);
            return true;
        }

        public static bool BuyVehicle(PlayerData data, string name, int price, int maintenance)
        {
            Initialize(data);
            if (data == null || string.IsNullOrWhiteSpace(name) ||
                price <= 0 || maintenance < 0 || data.money < price) return false;

            data.money -= price;
            data.assets.vehicles.Add(new VehicleAsset {
                id = Guid.NewGuid().ToString("N"),
                name = name, value = price, monthlyMaintenance = maintenance
            });
            return true;
        }

        public static bool SellVehicle(PlayerData data, string id)
        {
            Initialize(data);
            var item = data.assets.vehicles.Find(x => x.id == id);
            if (item == null) return false;
            data.money += Math.Max(1, item.value);
            data.assets.vehicles.Remove(item);
            return true;
        }

        public static void AdvanceMonth(PlayerData data)
        {
            Initialize(data);
            if (data == null) return;

            int rent = 0;
            int maintenance = 0;

            foreach (var p in data.assets.properties)
            {
                if (p == null) continue;
                if (p.status == 2) rent += Math.Max(0, p.monthlyRent);
                maintenance += Math.Max(1, p.value / 2000);
                p.value = Math.Max(1, p.value + p.value / 1000);
            }

            foreach (var v in data.assets.vehicles)
            {
                if (v == null) continue;
                maintenance += Math.Max(0, v.monthlyMaintenance);
                v.value = Math.Max(1, v.value - Math.Max(1, v.value / 120));
            }

            data.assets.totalRentIncome = rent;
            data.assets.totalMaintenance = maintenance;
            data.assets.lastMonthlyNet = rent - maintenance;
            data.money += data.assets.lastMonthlyNet;
        }
    }
}
