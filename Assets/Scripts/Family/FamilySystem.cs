using System;

namespace Quantu
{
    public static class FamilySystem
    {
        public static void Initialize(PlayerData data)
        {
            if (data == null) return;
            if (data.family == null) data.family = new FamilyData();
            if (data.family.children == null)
                data.family.children = new System.Collections.Generic.List<FamilyMember>();
            if (data.family.monthlyLivingCost <= 0)
                data.family.monthlyLivingCost = 500;
            if (data.family.monthlyEducationCost < 0)
                data.family.monthlyEducationCost = 300;
        }

        public static bool Marry(PlayerData data, string name)
        {
            Initialize(data);
            if (data == null || data.family.spouse != null ||
                data.money < 2000 || string.IsNullOrWhiteSpace(name))
                return false;

            data.money -= 2000;
            data.family.spouse = new FamilyMember {
                name = name, age = Math.Max(18, data.age - 1),
                role = "配偶", occupation = "普通职员",
                affection = 75
            };
            data.family.familyHappiness = Math.Min(100,
                data.family.familyHappiness + 10);
            data.family.familyEvents++;
            return true;
        }

        public static bool HaveChild(PlayerData data, string name)
        {
            Initialize(data);
            if (data == null || data.family.spouse == null ||
                data.family.children.Count >= 5 ||
                data.money < 1000 || string.IsNullOrWhiteSpace(name))
                return false;

            data.money -= 1000;
            data.family.children.Add(new FamilyMember {
                name = name, age = 0, role = "子女",
                occupation = "学龄前", affection = 80,
                ability = 10
            });
            data.family.familyHappiness = Math.Min(100,
                data.family.familyHappiness + 8);
            data.family.familyEvents++;
            return true;
        }

        public static void ImproveRelationship(PlayerData data)
        {
            Initialize(data);
            if (data == null || data.family.spouse == null ||
                data.money < 100) return;

            data.money -= 100;
            data.family.spouse.affection =
                Math.Min(100, data.family.spouse.affection + 5);
            data.family.familyHappiness =
                Math.Min(100, data.family.familyHappiness + 3);
        }

        public static void AdvanceMonth(PlayerData data)
        {
            Initialize(data);
            if (data == null) return;

            int expense = data.family.monthlyLivingCost;
            expense += data.family.children.Count *
                data.family.monthlyEducationCost;

            if (data.family.spouse != null)
                expense += 200;

            data.money -= expense;
            data.family.familyFunds -= expense;
            data.family.lastMonthlyExpense = expense;

            if (data.family.spouse != null &&
                data.family.spouse.affection > 0)
                data.family.spouse.affection =
                    Math.Max(0, data.family.spouse.affection - 1);
        }

        public static void AdvanceYear(PlayerData data)
        {
            Initialize(data);
            if (data == null) return;

            foreach (var child in data.family.children)
            {
                if (child == null) continue;
                child.age++;
                child.ability = Math.Min(100, child.ability + 2);
                if (child.age < 3) child.occupation = "幼儿";
                else if (child.age < 6) child.occupation = "学龄前";
                else if (child.age < 18) child.occupation = "学生";
                else child.occupation = "成年子女";

                child.history.Add(data.year + "年：年龄增长，能力提升。");
            }
        }
    }
}
