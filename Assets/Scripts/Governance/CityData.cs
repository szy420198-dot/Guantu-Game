using System;

namespace Guantu
{
    [Serializable]
    public class CityData
    {
        // 城市基本信息
        public string cityName = "青岚市";
        public int population = 1200000;
        public int administrativeLevel = 0;

        // 经济数据
        public long gdp = 85000000000;
        public float economicGrowth = 5.0f;
        public int employmentRate = 92;

        // 财政数据（单位：万元）
        public long fiscalRevenue = 850000;
        public long fiscalExpenditure = 820000;
        public long fiscalDebt = 1200000;

        // 民生数据（0-100）
        public int residentSatisfaction = 65;
        public int educationLevel = 60;
        public int medicalLevel = 58;
        public int transportationLevel = 62;
        public int housingLevel = 60;
        public int environmentLevel = 65;

        // 治理能力
        public int governanceCapacity = 50;

        // 城市发展年份
        public int developmentYear = 2026;
    }
}
