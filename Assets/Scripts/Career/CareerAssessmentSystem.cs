namespace Guantu
{
    // 游戏中的年度考核结果
    public enum AssessmentGrade
    {
        Excellent = 0,       // 优秀
        Competent = 1,       // 称职
        BasicallyCompetent = 2, // 基本称职
        Incompetent = 3      // 不称职
    }

    // 游戏中的晋升审核结果
    public enum PromotionDecision
    {
        Eligible = 0,        // 符合条件
        Delayed = 1,         // 暂缓晋升
        NotEligible = 2      // 不符合条件
    }

    public static class CareerAssessmentSystem
    {
        // 根据分数计算年度考核结果
        public static AssessmentGrade Evaluate(int score)
        {
            if (score >= 90)
                return AssessmentGrade.Excellent;

            if (score >= 70)
                return AssessmentGrade.Competent;

            if (score >= 60)
                return AssessmentGrade.BasicallyCompetent;

            return AssessmentGrade.Incompetent;
        }

        // 检查游戏中的晋升资格
        public static PromotionDecision CheckPromotion(
            CareerData career,
            int playerAbility)
        {
            if (career == null)
                return PromotionDecision.NotEligible;

            if (career.annualAssessmentScore < 60)
                return PromotionDecision.NotEligible;

            if (career.annualAssessmentScore < 80)
                return PromotionDecision.Delayed;

            if (playerAbility < 70)
                return PromotionDecision.Delayed;

            if (career.yearsInCurrentPosition < 1)
                return PromotionDecision.Delayed;

            return PromotionDecision.Eligible;
        }
    }
}
