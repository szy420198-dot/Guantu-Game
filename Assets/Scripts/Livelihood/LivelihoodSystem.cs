using UnityEngine;
namespace Guantu
{
    public static class LivelihoodSystem
    {
        public static void Initialize(PlayerData data)
        {
            if (data == null) return;
            if (data.city == null) data.city = new CityData();
            if (data.livelihoodData == null)
                data.livelihoodData = new LivelihoodData();
        }

        public static bool Apply(PlayerData data, int type)
        {
            if (data == null || type < 0 || type > 5) return false;
            Initialize(data);
            var c = data.city;
            var d = data.livelihoodData;
            long[] costs = { 3000, 3500, 4000, 2500, 3000, 2500 };
            long balance = CityFinanceSystem.CalculateBalance(c);
            if (balance < costs[type]) return false;

            if (type == 3 && d.lowIncomeAidActive) return false;
            if (type == 4 && d.pensionProgramActive) return false;
            if (type == 5 && d.unemploymentProgramActive) return false;

            CityFinanceSystem.AddExpenditure(c, costs[type]);
            d.totalInvestment += costs[type];
            d.completedActions++;

            switch (type)
            {
                case 0:
                    CityPublicServiceSystem.ImproveEducation(c, 5);
                    d.educationProjects++;
                    break;
                case 1:
                    CityPublicServiceSystem.ImproveMedical(c, 5);
                    d.medicalProjects++;
                    d.medicalInsuranceCoverage = Clamp(d.medicalInsuranceCoverage + 5);
                    break;
                case 2:
                    CityPublicServiceSystem.ImproveHousing(c, 5);
                    d.housingProjects++;
                    break;
                case 3:
                    d.lowIncomeAidActive = true;
                    d.lowIncomeHouseholdsSupported += 500;
                    break;
                case 4:
                    d.pensionProgramActive = true;
                    break;
                case 5:
                    d.unemploymentProgramActive = true;
                    break;
            }
            CityPublicServiceSystem.UpdateSatisfaction(c);
            return true;
        }

        public static void AdvanceMonth(PlayerData data)
        {
            if (data == null) return;
            Initialize(data);
            var d = data.livelihoodData;
            if (d.pensionProgramActive)
                d.pensionCoverage = Clamp(d.pensionCoverage + 1);
            if (d.unemploymentProgramActive)
                d.unemploymentCoverage = Clamp(d.unemploymentCoverage + 1);
            if (d.lowIncomeAidActive)
                d.lowIncomeHouseholdsSupported += 10;
        }

        private static int Clamp(int v)
        {
            return Mathf.Clamp(v, 0, 100);
        }
    }
}
