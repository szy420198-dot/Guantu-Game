using System;

namespace Guantu
{
    public static class PolicySystem
    {
        private static readonly string[] Names = {
            "重点产业扶持", "招商引资行动", "教育质量提升",
            "基层医疗改善", "城市交通优化", "生态环境治理"
        };

        private static readonly string[] Departments = {
            "县发展和改革局", "县发展和改革局", "县教育局",
            "县卫生健康局", "县政府综合办公室", "县政府综合办公室"
        };

        private static readonly long[] Budgets = {
            8000, 10000, 6000, 6000, 7000, 5000
        };

        public static void Initialize(PlayerData data)
        {
            if (data == null) return;
            if (data.policyData == null)
                data.policyData = new PolicyData();
            if (data.policyData.activePolicies == null)
                data.policyData.activePolicies = new System.Collections.Generic.List<PolicyRecord>();
            if (data.policyData.history == null)
                data.policyData.history = new System.Collections.Generic.List<PolicyRecord>();
        }

        public static string GetName(int type)
        {
            return type >= 0 && type < Names.Length ? Names[type] : "未知政策";
        }

        public static long GetBudget(int type)
        {
            return type >= 0 && type < Budgets.Length ? Budgets[type] : 0;
        }

        public static bool Start(PlayerData data, int type)
        {
            if (data == null || type < 0 || type >= Names.Length) return false;
            Initialize(data);
            if (data.city == null) data.city = new CityData();

            foreach (var p in data.policyData.activePolicies)
                if (p != null && p.policyType == type) return false;

            long budget = Budgets[type];
            long surplus = data.city.fiscalRevenue - data.city.fiscalExpenditure;
            if (surplus < budget) return false;

            data.city.fiscalExpenditure += budget;
            data.policyData.activePolicies.Add(new PolicyRecord {
                policyType = type,
                policyName = Names[type],
                department = Departments[type],
                budget = budget,
                durationMonths = 3,
                elapsedMonths = 0
            });
            return true;
        }

        public static void AdvanceMonth(PlayerData data)
        {
            if (data == null) return;
            Initialize(data);
            if (data.city == null) data.city = new CityData();

            for (int i = data.policyData.activePolicies.Count - 1; i >= 0; i--)
            {
                PolicyRecord p = data.policyData.activePolicies[i];
                if (p == null) {
                    data.policyData.activePolicies.RemoveAt(i);
                    continue;
                }

                p.elapsedMonths++;
                if (p.elapsedMonths < p.durationMonths) continue;

                ApplyEffect(data.city, p.policyType);
                p.completed = true;
                p.result = "已完成，政策效果已落实";
                data.policyData.history.Add(p);
                data.policyData.activePolicies.RemoveAt(i);
            }
        }

        private static void ApplyEffect(CityData c, int type)
        {
            switch (type)
            {
                case 0:
                    c.gdp += 80000000;
                    c.economicGrowth += 0.5f;
                    c.employmentRate = Clamp(c.employmentRate + 2);
                    break;
                case 1:
                    c.gdp += 120000000;
                    c.economicGrowth += 0.7f;
                    c.employmentRate = Clamp(c.employmentRate + 3);
                    break;
                case 2:
                    c.educationLevel = Clamp(c.educationLevel + 5);
                    c.residentSatisfaction = Clamp(c.residentSatisfaction + 2);
                    break;
                case 3:
                    c.medicalLevel = Clamp(c.medicalLevel + 5);
                    c.residentSatisfaction = Clamp(c.residentSatisfaction + 3);
                    break;
                case 4:
                    c.transportationLevel = Clamp(c.transportationLevel + 5);
                    c.residentSatisfaction = Clamp(c.residentSatisfaction + 2);
                    break;
                case 5:
                    c.environmentLevel = Clamp(c.environmentLevel + 6);
                    c.residentSatisfaction = Clamp(c.residentSatisfaction + 2);
                    break;
            }
            c.governanceCapacity = Clamp(c.governanceCapacity + 1);
        }

        private static int Clamp(int value)
        {
            return Math.Max(0, Math.Min(100, value));
        }
    }
}
