using System;
using System.Collections.Generic;

namespace Guantu
{
    [Serializable]
    public class PersonnelRecord
    {
        public string personId;
        public string personName;
        public string positionName;
        public string unitName;
        public string departmentName;
        public bool isPlayer;
        public bool isActive = true;
        public int appointmentYear;
        public int appointmentMonth;
    }

    [Serializable]
    public class PersonnelChangeRecord
    {
        public string personId;
        public string personName;
        public string changeType;
        public string oldDepartment;
        public string newDepartment;
        public string oldPosition;
        public string newPosition;
        public string reason;
        public int year;
        public int month;
    }

    [Serializable]
    public class PersonnelData
    {
        public List<PersonnelRecord> records =
            new List<PersonnelRecord>();

        public List<PersonnelChangeRecord> history =
            new List<PersonnelChangeRecord>();
    }
}
