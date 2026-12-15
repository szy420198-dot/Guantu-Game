
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Guantu
{
    [Serializable]
    public class GameEventData
    {
        public string title;
        public string description;
        public string optionA;
        public string optionB;

        public int moneyA, abilityA, satisfactionA, performanceA;
        public int moneyB, abilityB, satisfactionB, performanceB;
    }

    [Serializable]
    public class GameTaskData
    {
        public string title;
        public string description;
        public int progress;
        public int target = 7;
        public int rewardMoney = 2000;
        public int rewardAbility = 2;
        public bool completed;
    }

    public static class GameEventSystem
    {
        public static GameEventData CreateRandomEvent()
        {
            int n = UnityEngine.Random.Range(0, 3);
            if (n == 0)
                return new GameEventData {
                    title = "上级工作检查",
                    description = "上级部门即将检查近期工作，请决定如何应对。",
                    optionA = "如实汇报，主动整改",
                    optionB = "隐瞒问题，争取过关",
                    abilityA = 3, satisfactionA = 2, performanceA = 3,
                    moneyB = 1000, abilityB = -2, satisfactionB = -3, performanceB = -3
                };
            if (n == 1)
                return new GameEventData {
                    title = "群众投诉",
                    description = "有群众反映公共服务存在问题，需要作出处理。",
                    optionA = "立即走访，解决问题",
                    optionB = "暂缓处理，等待汇报",
                    abilityA = 2, satisfactionA = 4, performanceA = 2,
                    moneyB = 500, satisfactionB = -4, performanceB = -2
                };
            return new GameEventData {
                title = "招商引资机会",
                description = "一家企业有意到本地投资，需要决定接洽方式。",
                optionA = "深入调研，稳妥推进",
                optionB = "快速承诺，争取项目",
                abilityA = 2, satisfactionA = 1, performanceA = 3,
                moneyB = 1500, abilityB = -1, performanceB = 1
            };
        }

        public static void ApplyChoice(PlayerData data, int choice)
        {
            if (data == null || data.activeEvent == null) return;
            GameEventData e = data.activeEvent;

            if (choice == 0)
            {
                data.money += e.moneyA;
                data.ability = Mathf.Clamp(data.ability + e.abilityA, 0, 100);
                data.city.residentSatisfaction = Mathf.Clamp(data.city.residentSatisfaction + e.satisfactionA, 0, 100);
                if (data.career != null)
                    if (data.career != null)
                    data.career.performanceScore = Mathf.Clamp(data.career.performanceScore + e.performanceA, 0, 100);
            }
            else
            {
                data.money += e.moneyB;
                data.ability = Mathf.Clamp(data.ability + e.abilityB, 0, 100);
                data.city.residentSatisfaction = Mathf.Clamp(data.city.residentSatisfaction + e.satisfactionB, 0, 100);
                if (data.career != null)
                    if (data.career != null)
                    data.career.performanceScore = Mathf.Clamp(data.career.performanceScore + e.performanceB, 0, 100);
            }

            if (data.eventHistory == null)
                data.eventHistory = new List<GameEventData>();
            data.eventHistory.Add(e);
            data.activeEvent = null;
        }
    }

    public static class GameTaskSystem
    {
        public static GameTaskData CreateTask()
        {
            return new GameTaskData {
                title = "阶段性履职任务",
                description = "持续推进日常工作，完成七天履职。",
                target = 7,
                rewardMoney = 2000,
                rewardAbility = 2
            };
        }

        public static void Advance(PlayerData data)
        {
            if (data == null) return;
            if (data.activeTask == null || data.activeTask.completed)
                data.activeTask = CreateTask();

            GameTaskData task = data.activeTask;
            task.progress++;

            if (task.progress >= task.target)
            {
                task.progress = task.target;
                task.completed = true;
                data.money += task.rewardMoney;
                data.ability = Mathf.Clamp(data.ability + task.rewardAbility, 0, 100);
                if (data.career != null)
                    data.career.performanceScore =
                    Mathf.Clamp(data.career.performanceScore + 2, 0, 100);
            }
        }
    }
}
