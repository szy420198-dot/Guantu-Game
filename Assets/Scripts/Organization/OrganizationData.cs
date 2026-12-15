using System;
using System.Collections.Generic;

namespace Quantu
{
    [Serializable]
    public class OrganizationDepartment
    {
        public string departmentId;
        public string departmentName;
        public string unitName;
        public AdministrativeLevel level;
        public string parentDepartmentId;
        public string description;
        public bool isActive = true;
        public int authorizedPositions = 10;
        public int filledPositions = 0;

        public int VacantPositions
        {
            get { return Math.Max(0, authorizedPositions - filledPositions); }
        }
    }

    [Serializable]
    public class OrganizationData
    {
        public List<AdministrativeUnit> administrativeUnits =
            new List<AdministrativeUnit>();

        public List<OrganizationDepartment> departments =
            new List<OrganizationDepartment>();
    }

    [Serializable]
    public class DepartmentStatistics
    {
        public int departmentCount;
        public int authorizedPositions;
        public int filledPositions;
        public int vacantPositions;
    }
}
