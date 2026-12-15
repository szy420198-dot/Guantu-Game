using UnityEngine;

namespace Quantu
{
    public static class TourismSystem
    {
        private static readonly string[] names =
        {
            "青岚城市公园", "青岚历史博物馆", "古城历史街区",
            "云雾山自然风景区", "欢乐主题乐园"
        };

        private static readonly int[] fees = { 20, 40, 60, 100, 150 };

        public static void Initialize(PlayerData data)
        {
            if (data == null) return;
            if (data.tourismData == null)
                data.tourismData = new TourismData();

            var tourism = data.tourismData;
            if (tourism.attractions == null)
                tourism.attractions =
                    new System.Collections.Generic.List<TourismAttraction>();
            if (tourism.records == null)
                tourism.records =
                    new System.Collections.Generic.List<TourismRecord>();

            tourism.attractions.RemoveAll(x => x == null);
            for (int i = 0; i < names.Length; i++)
            {
                if (tourism.attractions.Find(x => x.type == i) == null)
                {
                    tourism.attractions.Add(new TourismAttraction
                    {
                        id = "tourism_" + i,
                        name = names[i],
                        type = i,
                        level = 1,
                        entryFee = fees[i],
                        serviceQuality = 60 + i * 3
                    });
                }
            }
        }

        public static bool Visit(PlayerData data, int type)
        {
            if (data == null || type < 0 || type >= names.Length)
                return false;

            Initialize(data);
            LifestyleSystem.Initialize(data);

            var tourism = data.tourismData;
            var place = tourism.attractions.Find(
                x => x != null && x.type == type);

            if (place == null || !place.isOpen ||
                data.money < place.entryFee || data.energy < 5)
                return false;

            data.money -= place.entryFee;
            data.energy = Mathf.Clamp(data.energy - 5, 0, 100);
            data.lifestyle.totalExpense += place.entryFee;
            data.lifestyle.quality =
                Mathf.Clamp(data.lifestyle.quality + 1, 0, 100);
            data.lifestyle.mood =
                Mathf.Clamp(data.lifestyle.mood + 5, 0, 100);

            tourism.totalVisits++;
            tourism.totalExpense += place.entryFee;
            tourism.monthlyVisitors++;

            tourism.records.Add(new TourismRecord
            {
                attractionName = place.name,
                amount = place.entryFee,
                year = data.year,
                month = data.month,
                day = data.day
            });

            if (tourism.records.Count > 100)
                tourism.records.RemoveAt(0);

            tourism.lastMessage =
                "游览了" + place.name + "，花费" +
                place.entryFee + "元，心情有所改善";
            return true;
        }

        public static bool Upgrade(PlayerData data, int type)
        {
            if (data == null) return false;
            Initialize(data);

            var tourism = data.tourismData;
            var place = tourism.attractions.Find(
                x => x != null && x.type == type);

            if (place == null || place.level >= 10)
                return false;

            int cost = place.level * 2500;
            if (data.money < cost) return false;

            data.money -= cost;
            place.level++;
            place.serviceQuality =
                Mathf.Clamp(place.serviceQuality + 3, 0, 100);
            tourism.lastMessage =
                place.name + "升级成功，当前等级 Lv." + place.level;
            return true;
        }

        public static void AdvanceMonth(PlayerData data)
        {
            if (data == null) return;
            Initialize(data);

            var tourism = data.tourismData;
            tourism.monthlyRevenue = 0;

            int active = tourism.attractions.FindAll(
                x => x != null && x.isOpen).Count;
            int extraVisitors = active > 0
                ? tourism.monthlyVisitors / active : 0;

            foreach (var place in tourism.attractions)
            {
                if (place == null || !place.isOpen) continue;

                place.monthlyVisitors =
                    place.level * 180 + extraVisitors;
                place.monthlyRevenue =
                    place.monthlyVisitors * place.entryFee;
                place.monthlyCost = place.level * 5000;

                tourism.monthlyRevenue +=
                    place.monthlyRevenue - place.monthlyCost;
            }

            if (data.city != null && active > 0)
            {
                data.city.economicGrowth = Mathf.Clamp(
                    data.city.economicGrowth +
                    (tourism.monthlyRevenue > 0 ? 0.02f : -0.01f),
                    -10f, 30f);

                if (active >= 3)
                {
                    data.city.employmentRate =
                        Mathf.Clamp(data.city.employmentRate + 1, 0, 100);
                    data.city.residentSatisfaction =
                        Mathf.Clamp(data.city.residentSatisfaction + 1, 0, 100);
                }
            }

            tourism.monthlyVisitors = 0;
        }

        public static string GetSummary(PlayerData data)
        {
            if (data == null) return "旅游数据不可用";
            Initialize(data);

            var tourism = data.tourismData;
            string result = "城市旅游与景点管理\n";
            result += "累计游览: " + tourism.totalVisits + "\n";
            result += "个人旅游消费: " + tourism.totalExpense + "元\n";
            result += "本月旅游经营结余: " +
                tourism.monthlyRevenue + "元\n";
            result += tourism.lastMessage + "\n";

            foreach (var place in tourism.attractions)
            {
                if (place == null) continue;
                result += "\n" + place.name + " Lv." + place.level +
                    " 门票 " + place.entryFee + "元" +
                    " 服务 " + place.serviceQuality;
            }

            return result;
        }
    }
}
