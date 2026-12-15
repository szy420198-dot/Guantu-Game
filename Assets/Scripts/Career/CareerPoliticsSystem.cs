
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Guantu
{
    [Serializable]
    public class CareerPoliticsData
    {
        public int organizationRecognition = 50;
        public int politicalInfluence = 20;
        public int promotionApplications = 0;
        public int successfulPromotions = 0;
        public int lastAssessmentYear = 2025;
        public string latestAssessment = "尚无年度考核";
        public string latestPromotionResult = "尚未申请晋升";
        public string latestRankResult = "尚未申请职级晋升";
        public List<string> investigationHistory = new List<string>();
    }

    public static class CareerPoliticsSystem
    {
        public static int CalculateNPCSupport(PlayerData data)
        {
            if (data == null || data.npcDatabase == null ||
                data.npcDatabase.npcs == null)
                return 0;

            int total = 0;
            int count = 0;

            foreach (NPCData npc in data.npcDatabase.npcs)
            {
                if (npc == null) continue;

                int weight = npc.relationType == NPCRelationType.Superior ? 2 : 1;
                total += npc.evaluation * weight;
                count += weight;
            }

            return count == 0 ? 0 : total / count;
        }

        public static void RunAnnualReview(PlayerData data, int year)
        {
            if (data == null || data.career == null) return;

            if (data.careerPolitics == null)
                data.careerPolitics = new CareerPoliticsData();

            CareerPoliticsData politics = data.careerPolitics;

            if (politics.lastAssessmentYear >= year) return;

            int support = PowerNetworkSystem.CalculateSupport(data);
            int score = data.career.performanceScore
                + (data.ability - 50) / 5
                + (support - 50) / 10;

            score = Mathf.Clamp(score, 0, 100);

            CareerPromotionSystem.ApplyAnnualAssessment(
                data.career, score, year);

            politics.organizationRecognition =
                Mathf.Clamp((politics.organizationRecognition + score) / 2, 0, 100);

            politics.politicalInfluence =
                Mathf.Clamp(politics.politicalInfluence + (score >= 80 ? 3 : -1), 0, 100);

            politics.lastAssessmentYear = year;
            politics.latestAssessment =
                year + "年度考核：" +
                AssessmentName(CareerAssessmentSystem.Evaluate(score)) +
                "，得分：" + score;

            politics.investigationHistory.Add(politics.latestAssessment);
        }

        public static bool CanApplyPromotion(PlayerData data, out string reason)
        {
            reason = "暂不符合晋升条件";

            if (data == null || data.career == null)
            {
                reason = "仕途档案不存在";
                return false;
            }

            if (data.careerPolitics == null)
                data.careerPolitics = new CareerPoliticsData();

            CareerData career = data.career;
            CareerPoliticsData politics = data.careerPolitics;

            if (career.currentPosition >= OfficialPosition.Governor)
            {
                reason = "已达到当前游戏设定的最高职务";
                return false;
            }

            if (career.annualAssessmentScore < 80)
            {
                reason = "年度考核成绩需要达到80分";
                return false;
            }

            if (data.ability < 70)
            {
                reason = "个人能力需要达到70";
                return false;
            }

            if (career.yearsInCurrentPosition < 1)
            {
                reason = "当前岗位任职时间不足一年";
                return false;
            }

            if (politics.organizationRecognition < 60)
            {
                reason = "组织认可度需要达到60";
                return false;
            }

            if (PowerNetworkSystem.CalculateSupport(data) < 50)
            {
                reason = "人物评价尚未达到考察要求";
                return false;
            }

            reason = "通过游戏内晋升资格初审，等待正式任命";
            return true;
        }

        public static bool ApplyPromotion(PlayerData data)
        {
            if (data == null) return false;

            if (data.careerPolitics == null)
                data.careerPolitics = new CareerPoliticsData();

            CareerPoliticsData politics = data.careerPolitics;
            politics.promotionApplications++;

            string reason;
            if (!CanApplyPromotion(data, out reason))
            {
                politics.latestPromotionResult = reason;
                return false;
            }

            OfficialPosition next =
                (OfficialPosition)((int)data.career.currentPosition + 1);

            CareerSystem.Promote(
                data.career, next,
                data.year, data.month,
                "组织考察通过，晋升任命");

            politics.successfulPromotions++;
            politics.politicalInfluence =
                Mathf.Clamp(politics.politicalInfluence + 5, 0, 100);
            politics.organizationRecognition =
                Mathf.Clamp(politics.organizationRecognition + 5, 0, 100);

            politics.latestPromotionResult =
                "晋升成功，现任职务：" + next;

            politics.investigationHistory.Add(
                data.year + "年" + data.month + "月：" +
                politics.latestPromotionResult);

            return true;
        }


        public static bool CanAdjustRank(PlayerData data, out string reason)
        {
            reason = "暂不符合职级晋升条件";

            if (data == null || data.career == null)
            {
                reason = "仕途档案不存在";
                return false;
            }

            if (data.careerPolitics == null)
                data.careerPolitics = new CareerPoliticsData();

            CareerData career = data.career;
            CareerPoliticsData politics = data.careerPolitics;

            if (career.currentRank >= OfficialRank.FirstLevelResearcher)
            {
                reason = "已达到当前游戏设定的最高职级";
                return false;
            }

            if (career.annualAssessmentScore < 80)
            {
                reason = "年度考核成绩需要达到80分";
                return false;
            }

            if (data.ability < 65)
            {
                reason = "个人能力需要达到65";
                return false;
            }

            if (career.yearsInCurrentPosition < 1)
            {
                reason = "当前岗位任职时间不足一年";
                return false;
            }

            if (politics.organizationRecognition < 55)
            {
                reason = "组织认可度需要达到55";
                return false;
            }

            if (PowerNetworkSystem.CalculateSupport(data) < 45)
            {
                reason = "人物评价尚未达到考察要求";
                return false;
            }

            reason = "符合职级晋升条件";
            return true;
        }

        public static bool ApplyRankAdjustment(PlayerData data)
        {
            if (data == null || data.career == null) return false;

            if (data.careerPolitics == null)
                data.careerPolitics = new CareerPoliticsData();

            string reason;
            if (!CanAdjustRank(data, out reason))
            {
                data.careerPolitics.latestRankResult = reason;
                return false;
            }

            OfficialRank next =
                (OfficialRank)((int)data.career.currentRank + 1);

            CareerSystem.AdjustRank(
                data.career, next, data.year, data.month,
                "职级晋升考察通过");

            data.careerPolitics.latestRankResult =
                "职级晋升成功，现任职级: " + next;

            data.careerPolitics.investigationHistory.Add(
                data.year + "年" + data.month + "月: " +
                data.careerPolitics.latestRankResult);

            data.careerPolitics.politicalInfluence =
                Mathf.Clamp(data.careerPolitics.politicalInfluence + 2, 0, 100);

            return true;
        }

        public static void AdjustOrganizationRecognition(
            PlayerData data, int amount)
        {
            if (data == null) return;
            if (data.careerPolitics == null)
                data.careerPolitics = new CareerPoliticsData();

            data.careerPolitics.organizationRecognition =
                Mathf.Clamp(
                    data.careerPolitics.organizationRecognition + amount,
                    0, 100);
        }

        private static string AssessmentName(AssessmentGrade grade)
        {
            switch (grade)
            {
                case AssessmentGrade.Excellent: return "优秀";
                case AssessmentGrade.Competent: return "称职";
                case AssessmentGrade.BasicallyCompetent: return "基本称职";
                default: return "不称职";
            }
        }
    }
}
