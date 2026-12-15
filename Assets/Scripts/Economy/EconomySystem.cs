using System;

namespace Guantu
{
    public static class EconomySystem
    {
        private static readonly string[] Names = {
            "智能制造产业园",
            "新能源产业基地",
            "现代农业示范项目",
            "数字经济产业中心"
        };

        private static readonly string[] Industries = {
            "先进制造业", "新能源", "现代农业", "数字经济"
        };

        private static readonly long[] Investments = {
            5000, 8000, 5000, 10000
        };

        private static readonly long[] Subsidies = {
            500, 800, 400, 1000
        };

        private static readonly long[] Taxes = {
            40, 60, 30, 80
        };

        private static readonly int[] Durations = {
            6, 8, 4, 8
        };

        private static readonly int[] Jobs = {
            300, 450, 250, 500
        };

        public static void Initialize(PlayerData data)
        {
            if (data == null) return;
            if (data.economyData == null)
                data.economyData = new EconomyData();
            if (data.economyData.projects == null)
                data.economyData.projects =
                    new System.Collections.Generic.List<InvestmentProject>();
        }

        public static string GetName(int type)
        {
            return type >= 0 && type < Names.Length ?
                Names[type] : "未知项目";
        }

        public static bool StartProject(PlayerData data, int type)
        {
            if (data == null || type < 0 || type >= Names.Length)
                return false;

            Initialize(data);
            if (data.city == null) data.city = new CityData();

            foreach (var p in data.economyData.projects)
            {
                if (p != null && p.projectType == type &&
                    !p.completed) return false;
            }

            long balance = CityFinanceSystem.CalculateBalance(data.city);
            if (balance < Subsidies[type]) return false;

            CityFinanceSystem.AddExpenditure(data.city, Subsidies[type]);

            data.economyData.projects.Add(new InvestmentProject {
                projectType = type,
                projectName = Names[type],
                industry = Industries[type],
                privateInvestment = Investments[type],
                governmentSubsidy = Subsidies[type],
                monthlyTax = Taxes[type],
                durationMonths = Durations[type],
                jobsCreated = Jobs[type],
                status = "建设中"
            });

            return true;
        }

        public static void AdvanceMonth(PlayerData data)
        {
            if (data == null) return;
            Initialize(data);
            if (data.city == null) data.city = new CityData();

            foreach (var p in data.economyData.projects)
            {
                if (p == null) continue;

                if (!p.completed)
                {
                    p.elapsedMonths++;
                    if (p.elapsedMonths >= p.durationMonths)
                    {
                        p.completed = true;
                        p.status = "投产运营";

                        long gdpIncrease =
                            p.privateInvestment * 10000L;
                        data.city.gdp += gdpIncrease;

                        data.city.employmentRate = Clamp(
                            data.city.employmentRate +
                            Math.Max(1, p.jobsCreated / 150));

                        CityEconomySystem.AdjustEconomicGrowth(
                            data.city, 0.2f);
                    }
                }
                else
                {
                    CityFinanceSystem.AddRevenue(
                        data.city, p.monthlyTax);
                }
            }
        }

        private static int Clamp(int value)
        {
            return Math.Max(0, Math.Min(100, value));
        }
    }
}
