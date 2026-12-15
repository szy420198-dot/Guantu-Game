using System;
using System.Collections.Generic;

namespace Quantu
{
    [Serializable]
    public class BusinessCompany
    {
        public string companyName;
        public string businessType;
        public int level = 1;
        public int employees;
        public long companyFunds;
        public long monthlyRevenue;
        public long monthlyExpense;
        public long totalProfit;
        public int riskLevel = 10;
        public string status = "正常经营";
        public int operatingMonths;
    }

    [Serializable]
    public class BusinessData
    {
        public List<BusinessCompany> companies =
            new List<BusinessCompany>();
        public int totalCompanies;
        public long totalProfit;
        public long totalRevenue;
    }
}
