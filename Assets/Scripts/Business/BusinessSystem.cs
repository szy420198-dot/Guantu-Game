using System;

namespace Quantu
{
    public static class BusinessSystem
    {
        private static readonly string[] Names =
        {
            "商贸公司", "餐饮门店", "科技企业"
        };

        private static readonly long[] StartupCosts =
        {
            5000, 8000, 15000
        };

        private static readonly long[] Revenues =
        {
            2200, 3500, 6000
        };

        private static readonly long[] Expenses =
        {
            1000, 2200, 3500
        };

        public static void Initialize(PlayerData data)
        {
            if (data == null) return;
            if (data.businessData == null)
                data.businessData = new BusinessData();
            if (data.businessData.companies == null)
                data.businessData.companies =
                    new System.Collections.Generic.List<BusinessCompany>();
        }

        public static bool StartBusiness(
            PlayerData data, int type, string name)
        {
            Initialize(data);
            if (data == null || type < 0 || type >= Names.Length)
                return false;
            if (data.money < StartupCosts[type]) return false;

            data.money -= StartupCosts[type];

            data.businessData.companies.Add(new BusinessCompany
            {
                companyName = string.IsNullOrEmpty(name)
                    ? Names[type] : name,
                businessType = Names[type],
                companyFunds = StartupCosts[type] / 2,
                monthlyRevenue = Revenues[type],
                monthlyExpense = Expenses[type],
                status = "正常经营"
            });

            data.businessData.totalCompanies =
                data.businessData.companies.Count;
            return true;
        }

        public static bool HireEmployee(PlayerData data, int index)
        {
            Initialize(data);
            if (data == null ||
                index < 0 ||
                index >= data.businessData.companies.Count)
                return false;

            var company = data.businessData.companies[index];
            if (company == null || company.employees >= 100)
                return false;

            if (data.money < 500) return false;
            data.money -= 500;
            company.employees++;
            company.monthlyExpense += 500;
            return true;
        }

        public static bool ExpandBusiness(PlayerData data, int index)
        {
            Initialize(data);
            if (data == null ||
                index < 0 ||
                index >= data.businessData.companies.Count)
                return false;

            var company = data.businessData.companies[index];
            if (company == null || company.level >= 10)
                return false;

            long cost = company.level * 3000L;
            if (data.money < cost) return false;

            data.money -= cost;
            company.level++;
            company.monthlyRevenue += 800;
            company.monthlyExpense += 300;
            company.riskLevel = Math.Min(100, company.riskLevel + 3);
            return true;
        }

        public static void AdvanceMonth(PlayerData data)
        {
            if (data == null) return;
            Initialize(data);

            foreach (var company in data.businessData.companies)
            {
                if (company == null) continue;

                long revenue = company.monthlyRevenue *
                    Math.Max(1, company.level);
                long expense = company.monthlyExpense;

                long profit = revenue - expense;
                company.companyFunds += profit;
                company.operatingMonths++;

                data.businessData.totalRevenue += revenue;
                data.businessData.totalProfit += profit;
                company.totalProfit += profit;

                if (company.companyFunds > 0 && profit > 0)
                {
                    long dividend = profit / 3;
                    company.companyFunds -= dividend;
                    data.money += dividend;
                }

                if (company.companyFunds < -5000)
                    company.status = "资金紧张";
                else
                    company.status = "正常经营";
            }

            data.businessData.totalCompanies =
                data.businessData.companies.Count;
        }
    }
}
