using System;
using UnityEngine;

namespace Quantu
{
    public static class CommerceSystem
    {
        private static readonly string[] facilityNames =
        {
            "青岚购物中心", "民生生活超市", "城市美食广场",
            "星光娱乐中心", "数码生活广场"
        };

        private static readonly string[] itemNames =
        {
            "餐饮消费", "日用品购物", "服饰购物",
            "娱乐休闲", "数码商品"
        };

        private static readonly int[] prices =
        {
            80, 120, 300, 180, 800
        };

        public static void Initialize(PlayerData data)
        {
            if (data == null) return;
            if (data.commerceData == null)
                data.commerceData = new CommerceData();

            var commerce = data.commerceData;
            if (commerce.facilities == null)
                commerce.facilities =
                    new System.Collections.Generic.List<CommerceFacility>();
            if (commerce.records == null)
                commerce.records =
                    new System.Collections.Generic.List<CommerceRecord>();

            commerce.facilities.RemoveAll(x => x == null);
            for (int i = 0; i < facilityNames.Length; i++)
            {
                if (commerce.facilities.Find(x => x.type == i) == null)
                {
                    commerce.facilities.Add(new CommerceFacility
                    {
                        id = "commerce_" + i,
                        name = facilityNames[i],
                        type = i,
                        level = 1,
                        serviceQuality = 60 + i * 2
                    });
                }
            }
        }

        public static bool Shop(PlayerData data, int type)
        {
            if (data == null || type < 0 || type >= prices.Length)
                return false;

            Initialize(data);
            LifestyleSystem.Initialize(data);

            var commerce = data.commerceData;
            var facility = commerce.facilities.Find(x => x != null && x.type == type);
            if (facility == null || !facility.isOpen || data.money < prices[type])
                return false;

            data.money -= prices[type];
            commerce.totalExpense += prices[type];
            commerce.totalVisits++;
            commerce.monthlyVisitors++;

            data.lifestyle.quality =
                Mathf.Clamp(data.lifestyle.quality + 1, 0, 100);
            data.lifestyle.mood =
                Mathf.Clamp(data.lifestyle.mood + 2, 0, 100);
            data.lifestyle.totalExpense += prices[type];

            commerce.records.Add(new CommerceRecord
            {
                facilityName = facility.name,
                itemName = itemNames[type],
                amount = prices[type],
                year = data.year,
                month = data.month,
                day = data.day
            });

            if (commerce.records.Count > 100)
                commerce.records.RemoveAt(0);

            commerce.lastMessage =
                "在" + facility.name + "完成" + itemNames[type] +
                "，消费" + prices[type] + "元";
            return true;
        }

        public static bool UpgradeFacility(PlayerData data, int index)
        {
            Initialize(data);
            if (data == null ||
                index < 0 ||
                index >= data.commerceData.facilities.Count)
                return false;

            var facility = data.commerceData.facilities[index];
            int cost = facility.level * 3000;
            if (data.money < cost || facility.level >= 10)
                return false;

            data.money -= cost;
            facility.level++;
            facility.serviceQuality =
                Mathf.Clamp(facility.serviceQuality + 5, 0, 100);
            data.commerceData.lastMessage =
                facility.name + "升级成功，当前等级" + facility.level;
            return true;
        }

        public static void AdvanceMonth(PlayerData data)
        {
            Initialize(data);
            if (data == null) return;

            var commerce = data.commerceData;
            commerce.monthlyRevenue = 0;
            int activeCount = commerce.facilities.FindAll(
                x => x != null && x.isOpen).Count;
            int extraVisitors = activeCount > 0
                ? commerce.monthlyVisitors / activeCount : 0;

            foreach (var facility in commerce.facilities)
            {
                if (facility == null || !facility.isOpen) continue;

                facility.monthlyRevenue =
                    facility.level * 12000 +
                    facility.serviceQuality * 80;
                facility.monthlyCost = facility.level * 6500;
                facility.visitors =
                    facility.level * 300 + extraVisitors;

                commerce.monthlyRevenue +=
                    facility.monthlyRevenue - facility.monthlyCost;
            }

            if (data.city != null)
            {
                int active = commerce.facilities.FindAll(
                    x => x != null && x.isOpen).Count;

                data.city.employmentRate =
                    Mathf.Clamp(data.city.employmentRate +
                    (active >= 4 ? 1 : 0), 0, 100);

                data.city.economicGrowth = Mathf.Clamp(
                    data.city.economicGrowth +
                    (commerce.monthlyRevenue > 0 ? 0.03f : -0.01f),
                    -10f, 30f);

                data.city.residentSatisfaction = Mathf.Clamp(
                    data.city.residentSatisfaction +
                    (active >= 4 ? 1 : 0), 0, 100);
            }

            commerce.monthlyVisitors = 0;
        }

        public static string GetSummary(PlayerData data)
        {
            Initialize(data);
            if (data == null) return "商业数据不可用";

            var c = data.commerceData;
            string result = "城市商业中心\n";
            result += "商业设施：" + c.facilities.Count + "\n";
            result += "累计到店：" + c.totalVisits + "\n";
            result += "累计消费：" + c.totalExpense + "元\n";
            result += "本月商业经营结余：" + c.monthlyRevenue + "元\n";
            result += c.lastMessage + "\n";

            foreach (var f in c.facilities)
            {
                if (f == null) continue;
                result += "\n" + f.name + " Lv." + f.level +
                    " 服务质量 " + f.serviceQuality;
            }

            return result;
        }
    }
}
