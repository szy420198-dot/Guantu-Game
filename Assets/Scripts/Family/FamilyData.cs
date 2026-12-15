using System;
using System.Collections.Generic;

namespace Quantu
{
    [Serializable]
    public class FamilyMember
    {
        public string name;
        public int age;
        public string role;
        public string occupation;
        public int affection = 70;
        public int ability = 30;
        public List<string> history = new List<string>();
    }

    [Serializable]
    public class FamilyData
    {
        public FamilyMember spouse;
        public List<FamilyMember> children = new List<FamilyMember>();
        public int familyFunds;
        public int monthlyLivingCost = 500;
        public int monthlyEducationCost = 300;
        public int lastMonthlyExpense;
        public int familyHappiness = 70;
        public int familyEvents;
    }
}
