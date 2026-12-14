using System;

namespace Guantu
{
    public static class CityEconomySystem
    {
        // 推进一个月的经济发展
        public static void AdvanceMonth(CityData city)
        {
            if (city == null) return;

            float growth = city.economicGrowth / 1200f;

            city.gdp = (long)(city.gdp * (1f + growth));

            // 经济增长带动就业变化
            if (city.economicGrowth >= 6f &&
                city.employmentRate < 98)
            {
                city.employmentRate++;
            }
            else if (city.economicGrowth < 0f &&
                     city.employmentRate > 60)
            {
                city.employmentRate--;
            }

            // 限制就业率范围
            city.employmentRate =
                Math.Max(0, Math.Min(100, city.employmentRate));
        }

        // 调整经济增长率
        public static void AdjustEconomicGrowth(
            CityData city, float amount)
        {
            if (city == null) return;

            city.economicGrowth += amount;

            if (city.economicGrowth > 15f)
                city.economicGrowth = 15f;

            if (city.economicGrowth < -10f)
                city.economicGrowth = -10f;
        }
    }
}
