using UnityEngine;

namespace Guantu
{
    public static class CrisisSystem
    {
        private static readonly string[] titles = {
            "暴雨洪涝与城市内涝",
            "企业生产安全事故",
            "公共卫生突发事件",
            "群众集中投诉与社会纠纷"
        };

        private static readonly string[] descriptions = {
            "连续强降雨造成部分道路积水，群众出行和城市运行受到影响。",
            "辖区企业发生生产安全事故，需要立即组织救援并调查原因。",
            "辖区出现公共卫生风险，需要协调医疗资源并及时发布信息。",
            "多个社区集中反映公共服务问题，需要协调部门妥善处置。"
        };

        public static void Initialize(PlayerData data)
        {
            if (data == null) return;
            if (data.city == null) data.city = new CityData();
            if (data.crisisData == null) data.crisisData = new CrisisData();
            if (data.crisisData.history == null)
                data.crisisData.history = new System.Collections.Generic.List<CrisisRecord>();
        }

        public static void AdvanceDay(PlayerData data)
        {
            if (data == null) return;
            Initialize(data);
            if (data.daysPassed <= 0 || data.daysPassed % 30 != 0) return;
            if (data.crisisData.activeCrisis != null || data.activeEvent != null) return;

            int n = Random.Range(0, titles.Length);
            data.crisisData.activeCrisis = new CrisisRecord {
                title = titles[n],
                description = descriptions[n]
            };
        }

        public static bool Resolve(PlayerData data, int response)
        {
            if (data == null || response < 0 || response > 2) return false;
            Initialize(data);
            var d = data.crisisData;
            var c = d.activeCrisis;
            if (c == null) return false;

            long[] costs = { 500, 1500, 3000 };
            int[] satisfaction = { -2, 4, 7 };
            int[] credibility = { -3, 5, 8 };
            int[] performance = { -2, 3, 5 };
            int[] ability = { 0, 2, 3 };

            long cost = costs[response];
            if (CityFinanceSystem.CalculateBalance(data.city) < cost)
                return false;

            CityFinanceSystem.AddExpenditure(data.city, cost);
            c.response = response;
            c.result = response == 0 ? "常规处置：控制基本影响，后续仍需持续跟进。" :
                response == 1 ? "紧急响应：投入更多资源，及时控制事态。" :
                "专项救援：集中力量处置，取得较好的治理效果。";

            data.city.residentSatisfaction =
                Mathf.Clamp(data.city.residentSatisfaction + satisfaction[response], 0, 100);
            data.ability = Mathf.Clamp(data.ability + ability[response], 0, 100);
            d.governmentCredibility =
                Mathf.Clamp(d.governmentCredibility + credibility[response], 0, 100);
            d.totalInvestment += (int)cost;
            d.totalResolved++;

            if (data.career != null)
                data.career.performanceScore =
                    Mathf.Clamp(data.career.performanceScore + performance[response], 0, 100);

            if (data.careerPolitics != null)
            {
                data.careerPolitics.organizationRecognition =
                    Mathf.Clamp(data.careerPolitics.organizationRecognition + performance[response], 0, 100);
                data.careerPolitics.politicalInfluence =
                    Mathf.Clamp(data.careerPolitics.politicalInfluence + ability[response], 0, 100);
            }

            c.dateYear = data.year;
            c.dateMonth = data.month;
            c.dateDay = data.day;
            d.history.Add(c);
            d.activeCrisis = null;
            return true;
        }
    }
}
