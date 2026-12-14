namespace Guantu
{
    public static class CityFinanceSystem
    {
        // 计算财政结余
        public static long CalculateBalance(CityData city)
        {
            if (city == null) return 0;

            return city.fiscalRevenue - city.fiscalExpenditure;
        }

        // 增加财政收入
        public static void AddRevenue(CityData city, long amount)
        {
            if (city == null || amount <= 0) return;

            city.fiscalRevenue += amount;
        }

        // 增加财政支出
        public static void AddExpenditure(CityData city, long amount)
        {
            if (city == null || amount <= 0) return;

            city.fiscalExpenditure += amount;
        }

        // 新增债务
        public static void AddDebt(CityData city, long amount)
        {
            if (city == null || amount <= 0) return;

            city.fiscalDebt += amount;
        }

        // 偿还债务
        public static void RepayDebt(CityData city, long amount)
        {
            if (city == null || amount <= 0) return;

            if (amount > city.fiscalDebt)
                amount = city.fiscalDebt;

            city.fiscalDebt -= amount;
            city.fiscalExpenditure += amount;
        }

        // 计算财政健康度（0-100）
        public static int CalculateFiscalHealth(CityData city)
        {
            if (city == null) return 0;

            long balance = CalculateBalance(city);

            if (balance < 0) return 30;
            if (city.fiscalDebt > city.fiscalRevenue * 2) return 40;
            if (balance == 0) return 60;

            return 85;
        }
    }
}
