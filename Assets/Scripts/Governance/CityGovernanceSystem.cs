namespace Guantu
{
    public static class CityGovernanceSystem
    {
        // 推进一个月的城市治理
        public static void AdvanceMonth(CityData city)
        {
            if (city == null) return;

            CityEconomySystem.AdvanceMonth(city);

            // 每月更新财政健康状况
            int fiscalHealth =
                CityFinanceSystem.CalculateFiscalHealth(city);

            // 财政健康影响治理能力
            if (fiscalHealth >= 80)
            {
                city.governanceCapacity++;
            }
            else if (fiscalHealth < 40)
            {
                city.governanceCapacity--;
            }

            // 限制治理能力范围
            if (city.governanceCapacity > 100)
                city.governanceCapacity = 100;

            if (city.governanceCapacity < 0)
                city.governanceCapacity = 0;

            // 根据公共服务更新居民满意度
            CityPublicServiceSystem.UpdateSatisfaction(city);

            // 推进城市发展年份
            if (city.developmentYear < 9999)
            {
                // 年份由外部游戏时间系统统一管理
            }
        }

        // 获取城市治理综合评分
        public static int GetGovernanceScore(CityData city)
        {
            if (city == null) return 0;

            int fiscal = CityFinanceSystem.CalculateFiscalHealth(city);

            int score =
                fiscal +
                city.governanceCapacity +
                city.residentSatisfaction +
                city.employmentRate;

            return score / 4;
        }
    }
}
