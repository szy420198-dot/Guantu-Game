using System;
using System.Collections.Generic;

namespace Guantu
{
    [Serializable]
    public class PolicyRecord
    {
        public int policyType;
        public string policyName;
        public string department;
        public long budget;
        public int durationMonths = 3;
        public int elapsedMonths;
        public bool completed;
        public string result = "执行中";
    }

    [Serializable]
    public class PolicyData
    {
        public List<PolicyRecord> activePolicies = new List<PolicyRecord>();
        public List<PolicyRecord> history = new List<PolicyRecord>();
    }
}
