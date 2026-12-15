using System;
using System.Collections.Generic;

namespace Guantu
{
    [Serializable]
    public class OrganizationDepartment
    {
        public string departmentId;
        public string departmentName;
        public string unitName;
        public AdministrativeLevel level;
        public int authorizedPositions = 10;
        public int filledPositions = 0;
    }

    [Serializable]
    public class OrganizationData
    {
        public List<AdministrativeUnit> administrativeUnits = new List<AdministrativeUnit>();

        public List<OrganizationDepartment> departments =
            new List<OrganizationDepartment>();
    }
}
