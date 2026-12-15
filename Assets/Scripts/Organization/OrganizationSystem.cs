using System.Collections.Generic;

namespace Guantu
{
    public static class OrganizationSystem
    {
        public static void Initialize(OrganizationData data)
        {
            if (data == null) return;
            if (data.departments == null)
                data.departments = new List<OrganizationDepartment>();

            if (data.departments.Count > 0) return;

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

        public static void AddDepartment(
            OrganizationData data,
            string name,
            string unit,
            AdministrativeLevel level,
            int positions)
        {
            if (data == null || string.IsNullOrWhiteSpace(name)) return;
            if (data.departments == null)
                data.departments = new List<OrganizationDepartment>();

            if (FindDepartment(data, name) != null) return;

            data.departments.Add(new OrganizationDepartment
            {
                departmentId = System.Guid.NewGuid().ToString("N"),
                departmentName = name,
                unitName = unit,
                level = level,
                authorizedPositions = positions,
                filledPositions = 0
            });
        }

        public static OrganizationDepartment FindDepartment(
            OrganizationData data, string name)
        {
            if (data == null || data.departments == null) return null;

            return data.departments.Find(
                x => x != null && x.departmentName == name);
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

                var department = FindDepartment(
                    organization, person.departmentName);

                if (department != null)
                    department.filledPositions++;
            }
        }
    }
}
