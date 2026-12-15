using System;
using System.Collections.Generic;

namespace Quantu
{
    [Serializable]
    public class AdministrativeUnit
    {
        public string unitId;
        public string unitName;
        public string governmentName;
        public AdministrativeLevel level;
        public string parentUnitId;
        public string description;
    }

    public static class AdministrativeHierarchySystem
    {
        public static void Initialize(OrganizationData data)
        {
            if (data == null) return;
            if (data.administrativeUnits == null)
                data.administrativeUnits = new List<AdministrativeUnit>();

            if (data.administrativeUnits.Count > 0) return;

            Add(data, "中央", "中央人民政府", AdministrativeLevel.Central, "", "国家最高行政管理层级");
            Add(data, "东澜省", "东澜省人民政府", AdministrativeLevel.Province, "中央", "省级行政区域");
            Add(data, "青岚市", "青岚市人民政府", AdministrativeLevel.Prefecture, "东澜省", "地市级行政区域");
            Add(data, "青岚县", "青岚县人民政府", AdministrativeLevel.County, "青岚市", "县级行政区域");
            Add(data, "清河镇", "清河镇人民政府", AdministrativeLevel.Township, "青岚县", "基层乡镇行政区域");
        }

        public static void Add(
            OrganizationData data, string name, string government,
            AdministrativeLevel level, string parentName, string description)
        {
            if (data == null || string.IsNullOrWhiteSpace(name)) return;
            if (data.administrativeUnits == null)
                data.administrativeUnits = new List<AdministrativeUnit>();
            if (Find(data, name) != null) return;

            var parent = Find(data, parentName);
            data.administrativeUnits.Add(new AdministrativeUnit
            {
                unitId = Guid.NewGuid().ToString("N"),
                unitName = name,
                governmentName = government,
                level = level,
                parentUnitId = parent == null ? "" : parent.unitId,
                description = description
            });
        }

        public static AdministrativeUnit Find(OrganizationData data, string name)
        {
            if (data == null || data.administrativeUnits == null) return null;
            return data.administrativeUnits.Find(
                x => x != null && x.unitName == name);
        }

        public static string GetLevelName(AdministrativeLevel level)
        {
            switch (level)
            {
                case AdministrativeLevel.Township: return "乡镇";
                case AdministrativeLevel.County: return "县区";
                case AdministrativeLevel.Prefecture: return "地市";
                case AdministrativeLevel.Province: return "省级";
                case AdministrativeLevel.Central: return "中央";
                default: return "未知";
            }
        }

        public static int CountSubordinates(OrganizationData data, string parentId)
        {
            if (data == null || data.administrativeUnits == null) return 0;
            int count = 0;
            foreach (var unit in data.administrativeUnits)
                if (unit != null && unit.parentUnitId == parentId) count++;
            return count;
        }
    }
}
