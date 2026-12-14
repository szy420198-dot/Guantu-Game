namespace Guantu
{
    public static class CareerTimeSystem
    {
        // 游戏每经过一个月，累计任职时间
        public static void AdvanceMonth(CareerData career)
        {
            if (career == null) return;

            career.monthsInCurrentPosition++;

            if (career.monthsInCurrentPosition >= 12)
            {
                career.monthsInCurrentPosition -= 12;
                career.yearsInCurrentPosition++;
            }
        }

        // 年度考核后，生成晋升审核结果
        public static string GetAnnualPromotionResult(
            CareerData career,
            int playerAbility)
        {
            return CareerPromotionSystem.GetPromotionResult(
                career, playerAbility);
        }
    }
}
