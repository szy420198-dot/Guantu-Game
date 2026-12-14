using System;

namespace Guantu
{
    public static class CareerSystem
    {
        // 初始化仕途档案
        public static CareerData CreateCareer()
        {
            CareerData data = new CareerData();

            data.careerHistory.Add(new CareerRecord
            {
                changeType = CareerChangeType.InitialAppointment,
                positionName = "基层工作人员",
                departmentName = data.departmentName,
                reason = "初入仕途",
                year = 2026,
                month = 1
            });

            return data;
        }

        // 晋升职务
        public static void Promote(
            CareerData data,
            OfficialPosition newPosition,
            int year,
            int month,
            string reason)
        {
            if (data == null) return;

            data.currentPosition = newPosition;
            data.yearsInCurrentPosition = 0;

            AddRecord(data, CareerChangeType.Promotion,
                data.unitName, data.departmentName,
                newPosition.ToString(), reason, year, month);
        }

        // 调整职级
        public static void AdjustRank(
            CareerData data,
            OfficialRank newRank,
            int year,
            int month,
            string reason)
        {
            if (data == null) return;

            data.currentRank = newRank;

            AddRecord(data, CareerChangeType.RankAdjustment,
                data.unitName, data.departmentName,
                newRank.ToString(), reason, year, month);
        }

        // 调任单位或部门
        public static void Transfer(
            CareerData data,
            string newUnit,
            string newDepartment,
            int year,
            int month,
            string reason)
        {
            if (data == null) return;

            data.unitName = newUnit;
            data.departmentName = newDepartment;
            data.yearsInCurrentPosition = 0;

            AddRecord(data, CareerChangeType.Transfer,
                newUnit, newDepartment,
                data.currentPosition.ToString(), reason, year, month);
        }

        // 统一记录履历
        private static void AddRecord(
            CareerData data,
            CareerChangeType type,
            string unit,
            string department,
            string position,
            string reason,
            int year,
            int month)
        {
            data.careerHistory.Add(new CareerRecord
            {
                changeType = type,
                positionName = position,
                departmentName = department,
                reason = reason,
                year = year,
                month = month
            });
        }
    }
}
