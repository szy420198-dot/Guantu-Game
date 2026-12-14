namespace Guantu
{
    public static class CareerPromotionSystem
    {
        // 执行晋升审核
        public static string GetPromotionResult(
            CareerData career,
            int playerAbility)
        {
            PromotionDecision decision =
                CareerAssessmentSystem.CheckPromotion(
                    career, playerAbility);

            switch (decision)
            {
                case PromotionDecision.Eligible:
                    return "符合游戏设定的晋升条件，等待组织任命。";

                case PromotionDecision.Delayed:
                    return "暂缓晋升，继续积累工作经验和考核成绩。";

                default:
                    return "暂不具备晋升条件，需要改善工作表现。";
            }
        }

        // 记录年度考核
        public static void ApplyAnnualAssessment(
            CareerData career,
            int score,
            int year)
        {
            if (career == null) return;

            if (score < 0) score = 0;
            if (score > 100) score = 100;

            career.annualAssessmentScore = score;
            career.performanceScore = score;

            AssessmentGrade grade =
                CareerAssessmentSystem.Evaluate(score);

            string gradeName = "基本称职";

            switch (grade)
            {
                case AssessmentGrade.Excellent:
                    gradeName = "优秀";
                    break;
                case AssessmentGrade.Competent:
                    gradeName = "称职";
                    break;
                case AssessmentGrade.BasicallyCompetent:
                    gradeName = "基本称职";
                    break;
                case AssessmentGrade.Incompetent:
                    gradeName = "不称职";
                    break;
            }

            career.careerHistory.Add(new CareerRecord
            {
                changeType = CareerChangeType.RankAdjustment,
                positionName = career.currentPosition.ToString(),
                departmentName = career.departmentName,
                reason = year + "年度考核：" + gradeName
                         + "，得分：" + score,
                year = year,
                month = 12
            });
        }
    }
}
