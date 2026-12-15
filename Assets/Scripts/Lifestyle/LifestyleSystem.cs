using System;

namespace Quantu
{
    public static class LifestyleSystem
    {
        public static void Initialize(PlayerData data)
        {
            if (data == null) return;
            if (data.lifestyle == null)
                data.lifestyle = new LifestyleData();
            if (data.lifestyle.belongings == null)
                data.lifestyle.belongings =
                    new System.Collections.Generic.List<string>();
            if (data.lifestyle.records == null)
                data.lifestyle.records =
                    new System.Collections.Generic.List<LifestyleRecord>();
        }

        public static bool Spend(PlayerData data, int type)
        {
            Initialize(data);
            if (data == null) return false;

            string[] names = { "日常餐饮", "日用品购物", "交通出行" };
            int[] costs = { 80, 200, 100 };
            if (type < 0 || type >= costs.Length) return false;
            if (data.money < costs[type]) return false;

            data.money -= costs[type];
            data.lifestyle.totalExpense += costs[type];
            data.lifestyle.mood = Clamp(data.lifestyle.mood + 2);
            AddRecord(data, names[type], costs[type]);
            return true;
        }

        public static bool BuyItem(PlayerData data, int type)
        {
            Initialize(data);
            if (data == null) return false;

            string[] names = { "时尚服装", "智能手机", "家居用品" };
            int[] costs = { 1200, 3500, 1800 };
            if (type < 0 || type >= costs.Length) return false;
            if (data.money < costs[type]) return false;

            data.money -= costs[type];
            data.lifestyle.totalExpense += costs[type];
            if (!data.lifestyle.belongings.Contains(names[type]))
                data.lifestyle.belongings.Add(names[type]);

            data.lifestyle.quality = Clamp(data.lifestyle.quality + 5);
            data.lifestyle.comfort = Clamp(data.lifestyle.comfort + 3);
            AddRecord(data, "购买" + names[type], costs[type]);
            return true;
        }

        public static bool Leisure(PlayerData data, int type)
        {
            Initialize(data);
            if (data == null) return false;

            string[] names = { "看电影", "健身休闲", "周末旅游" };
            int[] costs = { 150, 200, 800 };
            if (type < 0 || type >= costs.Length) return false;
            if (data.money < costs[type] || data.energy < 10)
                return false;

            data.money -= costs[type];
            data.energy = Clamp(data.energy + 15);
            data.health = Clamp(data.health + 2);
            data.lifestyle.mood = Clamp(data.lifestyle.mood + 12);
            data.lifestyle.totalExpense += costs[type];
            data.lifestyle.leisureCount++;
            AddRecord(data, names[type], costs[type]);
            return true;
        }

        private static void AddRecord(
            PlayerData data, string name, int amount)
        {
            data.lifestyle.records.Add(new LifestyleRecord
            {
                description = name,
                amount = amount,
                date = data.year + "-" + data.month + "-" + data.day
            });

            if (data.lifestyle.records.Count > 100)
                data.lifestyle.records.RemoveAt(0);
        }

        private static int Clamp(int value)
        {
            return Math.Max(0, Math.Min(100, value));
        }
    }
}
