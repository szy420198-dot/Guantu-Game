using System;
using System.Collections.Generic;

namespace Guantu
{
    [Serializable]
    public class InvestmentProject
    {
        public int projectType;
        public string projectName;
        public string industry;
        public string status = "建设中";
        public long privateInvestment;
        public long governmentSubsidy;
        public long monthlyTax;
        public int durationMonths;
        public int elapsedMonths;
        public int jobsCreated;
        public bool completed;
    }

    [Serializable]
    public class EconomyData
    {
        public List<InvestmentProject> projects =
            new List<InvestmentProject>();
    }
}
