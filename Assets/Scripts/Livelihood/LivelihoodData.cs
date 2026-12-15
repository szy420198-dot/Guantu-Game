using System;
namespace Guantu
{
    [Serializable]
    public class LivelihoodData
    {
        public long totalInvestment = 0;
        public int lowIncomeHouseholdsSupported = 0;
        public int pensionCoverage = 45;
        public int unemploymentCoverage = 30;
        public int medicalInsuranceCoverage = 55;
        public bool lowIncomeAidActive = false;
        public bool pensionProgramActive = false;
        public bool unemploymentProgramActive = false;
        public int educationProjects = 0;
        public int medicalProjects = 0;
        public int housingProjects = 0;
        public int completedActions = 0;
    }
}
