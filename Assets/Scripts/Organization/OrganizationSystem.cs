using System;
using System.Collections.Generic;

namespace Quantu
{
    public static class OrganizationSystem
    {
        public static void Initialize(OrganizationData data)
        {
            if (data == null) return;

            if (data.departments == null)
                data.departments = new List<OrganizationDepartment>();

            AdministrativeHierarchySystem.Initialize(data);
            NormalizeDepartmentUnits(data);

            if (data.departments.Count == 0)
            {
                AddDepartment(data, "县政府综合办公室",
                    "青岚县人民政府", AdministrativeLevel.County, 15);
                AddDepartment(data, "县发展和改革局",
                    "青岚县人民政府", AdministrativeLevel.County, 12);
                AddDepartment(data, "县财政局",
                    "青岚县人民政府", AdministrativeLevel.County, 12);
                AddDepartment(data, "县教育局",
                    "青岚县人民政府", AdministrativeLevel.County, 12);
                AddDepartment(data, "县卫生健康局",
                    "青岚县人民政府", AdministrativeLevel.County, 12);
            }

            EnsureAdministrativeDepartments(data);
        }

        private static void NormalizeDepartmentUnits(OrganizationData data)
        {
            if (data == null || data.departments == null ||
                data.administrativeUnits == null) return;

            foreach (var department in data.departments)
            {
                if (department == null) continue;

                foreach (var unit in data.administrativeUnits)
                {
                    if (unit == null) continue;

                    if (department.unitName == unit.unitName)
                    {
                        department.unitName = unit.governmentName;
                        break;
                    }
                }
            }
        }

        public static void EnsureAdministrativeDepartments(
            OrganizationData data)
        {
            if (data == null || data.administrativeUnits == null) return;

            foreach (var unit in data.administrativeUnits)
            {
                if (unit == null || string.IsNullOrEmpty(unit.unitName))
                    continue;

                bool exists = data.departments.Exists(
                    x => x != null && x.isActive &&
                    x.unitName == unit.governmentName);

                if (exists) continue;

                string prefix = unit.unitName;

                AddDepartment(data, prefix + "综合办公室",
                    unit.governmentName, unit.level, 10);
                AddDepartment(data, prefix + "财政部门",
                    unit.governmentName, unit.level, 8);
                AddDepartment(data, prefix + "发展规划部门",
                    unit.governmentName, unit.level, 8);
                AddDepartment(data, prefix + "公共服务部门",
                    unit.governmentName, unit.level, 8);
            }
        }

        public static void AddDepartment(
            OrganizationData data,
            string name,
            string unit,
            AdministrativeLevel level,
            int positions)
        {
            AddDepartment(data, name, unit, level, positions, "", "");
        }

        public static bool AddDepartment(
            OrganizationData data,
            string name,
            string unit,
            AdministrativeLevel level,
            int positions,
            string parentDepartmentId,
            string description)
        {
            if (data == null || string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(unit) || positions < 0)
                return false;

            if (data.departments == null)
                data.departments = new List<OrganizationDepartment>();

            if (FindDepartment(data, unit, name) != null) return false;

            data.departments.Add(new OrganizationDepartment
            {
                departmentId = Guid.NewGuid().ToString("N"),
                departmentName = name,
                unitName = unit,
                level = level,
                parentDepartmentId = parentDepartmentId,
                description = description,
                isActive = true,
                authorizedPositions = positions,
                filledPositions = 0
            });

            return true;
        }

        public static OrganizationDepartment FindDepartment(
            OrganizationData data, string name)
        {
            if (data == null || data.departments == null) return null;

            return data.departments.Find(
                x => x != null && x.isActive &&
                x.departmentName == name);
        }

        public static OrganizationDepartment FindDepartment(
            OrganizationData data, string unitName, string departmentName)
        {
            if (data == null || data.departments == null) return null;

            return data.departments.Find(x =>
                x != null && x.isActive &&
                x.unitName == unitName &&
                x.departmentName == departmentName);
        }

        public static string ResolveGovernmentName(
            OrganizationData data, string unitName)
        {
            if (data == null || data.administrativeUnits == null)
                return unitName;
            foreach (var unit in data.administrativeUnits)
            {
                if (unit == null) continue;
                if (unit.unitName == unitName ||
                    unit.governmentName == unitName)
                    return unit.governmentName;
            }
            return unitName;
        }

        public static OrganizationDepartment FindById(
            OrganizationData data, string id)
        {
            if (data == null || data.departments == null) return null;

            return data.departments.Find(
                x => x != null && x.isActive &&
                x.departmentId == id);
        }

        public static bool AdjustPositions(
            OrganizationData data, string departmentName, int newTotal)
        {
            var department = FindDepartment(data, departmentName);
            if (department == null || newTotal < department.filledPositions)
                return false;

            department.authorizedPositions = newTotal;
            return true;
        }

        public static bool RemoveDepartment(
            OrganizationData data, PersonnelData personnel,
            string departmentName)
        {
            var department = FindDepartment(data, departmentName);
            if (department == null) return false;

            RebuildOccupancy(data, personnel);
            if (department.filledPositions > 0) return false;

            department.isActive = false;
            return true;
        }

        public static bool MergeDepartments(
            OrganizationData data, PersonnelData personnel,
            string sourceName, string targetName)
        {
            var source = FindDepartment(data, sourceName);
            var target = FindDepartment(data, targetName);

            if (source == null || target == null ||
                source == target || personnel == null ||
                personnel.records == null)
                return false;

            if (source.level != target.level) return false;

            if (source.unitName != target.unitName) return false;

            target.authorizedPositions += source.authorizedPositions;

            foreach (var person in personnel.records)
            {
                if (person == null || !person.isActive) continue;
                if (person.departmentName != source.departmentName) continue;

                person.departmentName = target.departmentName;
                person.unitName = target.unitName;
            }

            source.isActive = false;
            RebuildOccupancy(data, personnel);
            return true;
        }

        public static bool AdjustPositions(
            OrganizationData data, string unitName,
            string departmentName, int newTotal)
        {
            unitName = ResolveGovernmentName(data, unitName);
            var d = FindDepartment(data, unitName, departmentName);
            if (d == null || newTotal < d.filledPositions) return false;
            d.authorizedPositions = newTotal;
            return true;
        }

        public static bool RemoveDepartment(
            OrganizationData data, PersonnelData personnel,
            string unitName, string departmentName)
        {
            unitName = ResolveGovernmentName(data, unitName);
            var d = FindDepartment(data, unitName, departmentName);
            if (d == null) return false;
            RebuildOccupancy(data, personnel);
            if (d.filledPositions > 0) return false;

            if (data.departments.Exists(x =>
                x != null && x.isActive &&
                x.parentDepartmentId == d.departmentId))
                return false;

            d.isActive = false;
            return true;
        }

        public static bool MergeDepartments(
            OrganizationData data, PersonnelData personnel,
            string sourceUnit, string sourceName,
            string targetUnit, string targetName)
        {
            sourceUnit = ResolveGovernmentName(data, sourceUnit);
            targetUnit = ResolveGovernmentName(data, targetUnit);
            var source = FindDepartment(data, sourceUnit, sourceName);
            var target = FindDepartment(data, targetUnit, targetName);
            if (source == null || target == null || source == target ||
                personnel == null || personnel.records == null ||
                source.level != target.level ||
                source.unitName != target.unitName) return false;

            foreach (var person in personnel.records)
            {
                if (person == null || !person.isActive) continue;
                if (person.unitName != source.unitName ||
                    person.departmentName != source.departmentName) continue;
                person.departmentName = target.departmentName;
            }
            target.authorizedPositions += source.authorizedPositions;

            foreach (var child in data.departments)
            {
                if (child != null && child.isActive &&
                    child.parentDepartmentId == source.departmentId)
                    child.parentDepartmentId = target.departmentId;
            }

            source.isActive = false;
            RebuildOccupancy(data, personnel);
            return true;
        }

        public static DepartmentStatistics GetStatistics(
            OrganizationData data, string unitName)
        {
            var result = new DepartmentStatistics();
            if (data == null || data.departments == null) return result;

            foreach (var department in data.departments)
            {
                if (department == null || !department.isActive) continue;
                if (!string.IsNullOrEmpty(unitName) &&
                    department.unitName != unitName) continue;

                result.departmentCount++;
                result.authorizedPositions += department.authorizedPositions;
                result.filledPositions += department.filledPositions;
            }

            result.vacantPositions = Math.Max(
                0, result.authorizedPositions - result.filledPositions);

            return result;
        }

        public static void RebuildOccupancy(
            OrganizationData organization,
            PersonnelData personnel)
        {
            if (organization == null || organization.departments == null)
                return;

            foreach (var department in organization.departments)
                if (department != null) department.filledPositions = 0;

            if (personnel == null || personnel.records == null) return;

            foreach (var person in personnel.records)
            {
                if (person == null || !person.isActive) continue;

                person.unitName = ResolveGovernmentName(

                    organization, person.unitName);


                if (string.IsNullOrEmpty(person.unitName))
                {
                    OrganizationDepartment onlyMatch = null;
                    int matchCount = 0;

                    foreach (var item in organization.departments)
                    {
                        if (item == null || !item.isActive ||
                            item.departmentName != person.departmentName)
                            continue;

                        onlyMatch = item;
                        matchCount++;
                    }

                    if (matchCount == 1)
                        person.unitName = onlyMatch.unitName;
                }

                var department = FindDepartment(
                    organization, person.unitName, person.departmentName);

                if (department != null)
                    department.filledPositions++;
            }
        }
    }
}
