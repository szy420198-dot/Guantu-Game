using System;
using System.Collections.Generic;

namespace Guantu
{
    [Serializable]
    public class CareerRecord
    {
        public CareerChangeType changeType;
        public string positionName;
        public string departmentName;
        public string reason;
        public int year;
        public int month;
    }

    [Serializable]
    public class CareerData
    {
        public AdministrativeLevel administrativeLevel = AdministrativeLevel.County;

        public OfficialPosition currentPosition = OfficialPosition.Clerk;

        public OfficialRank currentRank = OfficialRank.FirstLevelClerk;

        public string departmentName = "县政府综合办公室";

        public string unitName = "青岚县人民政府";

        public int yearsInCurrentPosition = 0;
        public int monthsInCurrentPosition = 0;

        public int performanceScore = 60;

        public int annualAssessmentScore = 60;

        public List<CareerRecord> careerHistory = new List<CareerRecord>();
    }
}
