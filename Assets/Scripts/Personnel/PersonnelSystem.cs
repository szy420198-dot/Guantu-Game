using System;

namespace Guantu
{
    public static class PersonnelSystem
    {
        public static void Initialize(PlayerData data)
        {
            if (data == null) return;

            if (data.organization == null)
                data.organization = new OrganizationData();

            if (data.personnel == null)
                data.personnel = new PersonnelData();

            if (data.personnel.records == null)
                data.personnel.records =
                    new System.Collections.Generic.List<PersonnelRecord>();

            if (data.personnel.history == null)
                data.personnel.history =
                    new System.Collections.Generic.List<PersonnelChangeRecord>();

            OrganizationSystem.Initialize(data.organization);

            if (data.career == null)
                data.career = CareerSystem.CreateCareer();

            var player = Find(data.personnel, "PLAYER");

            if (player == null)
            {
                player = new PersonnelRecord
                {
                    personId = "PLAYER",
                    isPlayer = true,
                    isActive = true
                };
                data.personnel.records.Add(player);
            }

            player.personName = data.playerName;
            player.positionName = data.career.currentPosition.ToString();
            player.unitName = data.career.unitName;
            player.departmentName = data.career.departmentName;

            if (data.npcDatabase != null && data.npcDatabase.npcs != null)
            {
                foreach (var npc in data.npcDatabase.npcs)
                {
                    if (npc == null) continue;

                    if (string.IsNullOrEmpty(npc.npcId))
                        npc.npcId = Guid.NewGuid().ToString("N");

                    var record = Find(data.personnel, npc.npcId);

                    if (record == null)
                    {
                        record = new PersonnelRecord
                        {
                            personId = npc.npcId,
                            isPlayer = false,
                            isActive = true
                        };
                        data.personnel.records.Add(record);
                    }

                    if (string.IsNullOrEmpty(npc.unitName))
                        npc.unitName = "青岚县人民政府";

                    record.personName = npc.npcName;
                    record.positionName = npc.position;
                    record.departmentName = npc.department;
                    record.unitName = npc.unitName;
                }
            }

            OrganizationSystem.RebuildOccupancy(
                data.organization, data.personnel);
        }

        private static PersonnelRecord Find(
            PersonnelData data, string id)
        {
            if (data == null || data.records == null) return null;
            return data.records.Find(x => x != null && x.personId == id);
        }

        private static void Record(
            PlayerData data,
            PersonnelRecord person,
            string type,
            string oldDepartment,
            string oldPosition,
            string reason)
        {
            data.personnel.history.Add(new PersonnelChangeRecord
            {
                personId = person.personId,
                personName = person.personName,
                changeType = type,
                oldDepartment = oldDepartment,
                newDepartment = person.departmentName,
                oldPosition = oldPosition,
                newPosition = person.positionName,
                reason = reason,
                year = data.year,
                month = data.month
            });

            OrganizationSystem.RebuildOccupancy(
                data.organization, data.personnel);
        }

        private static bool HasVacancy(
            PlayerData data, string unit, string department)
        {
            if (data == null || data.organization == null ||
                string.IsNullOrWhiteSpace(unit) ||
                string.IsNullOrWhiteSpace(department))
                return false;

            var target = OrganizationSystem.FindDepartment(
                data.organization, unit, department);

            if (target == null)
            {
                AdministrativeLevel level = AdministrativeLevel.County;

                var units = data.organization.administrativeUnits;
                if (units != null)
                {
                    foreach (var item in units)
                    {
                        if (item == null) continue;
                        if (item.governmentName == unit ||
                            item.unitName == unit)
                        {
                            level = item.level;
                            unit = item.governmentName;
                            break;
                        }
                    }
                }

                OrganizationSystem.AddDepartment(
                    data.organization, department, unit, level, 10);

                target = OrganizationSystem.FindDepartment(
                    data.organization, unit, department);
            }

            OrganizationSystem.RebuildOccupancy(
                data.organization, data.personnel);

            return target != null &&
                target.filledPositions < target.authorizedPositions;
        }

        public static bool AppointPlayer(
            PlayerData data,
            OfficialPosition position,
            string unit,
            string department,
            string reason)
        {
            if (data != null && data.organization != null)
                unit = OrganizationSystem.ResolveGovernmentName(data.organization, unit);

            if (data == null || data.career == null ||
                position <= data.career.currentPosition ||
                !HasVacancy(data, unit, department))
                return false;

            var person = Find(data.personnel, "PLAYER");
            if (person == null) return false;

            string oldDepartment = data.career.departmentName;
            string oldPosition = data.career.currentPosition.ToString();

            CareerSystem.Transfer(
                data.career, unit, department,
                data.year, data.month, "任命前调整工作单位");

            CareerSystem.Promote(
                data.career, position,
                data.year, data.month, reason);

            person.positionName = position.ToString();
            person.unitName = unit;
            person.departmentName = department;
            person.isActive = true;

            data.position = position.ToString();
            data.department = department;

            Record(data, person, "任命晋升",
                oldDepartment, oldPosition, reason);

            return true;
        }

        public static bool TransferPlayer(
            PlayerData data,
            string unit,
            string department,
            string reason)
        {
            if (data != null && data.organization != null)
                unit = OrganizationSystem.ResolveGovernmentName(data.organization, unit);

            if (data == null || data.career == null ||
                !HasVacancy(data, unit, department))
                return false;

            var person = Find(data.personnel, "PLAYER");
            if (person == null) return false;

            string oldDepartment = person.departmentName;
            string oldPosition = person.positionName;

            CareerSystem.Transfer(
                data.career, unit, department,
                data.year, data.month, reason);

            person.unitName = unit;
            person.departmentName = department;

            data.department = department;

            Record(data, person, "工作调动",
                oldDepartment, oldPosition, reason);

            return true;
        }

        public static bool RemovePlayer(PlayerData data, string reason)
        {
            if (data == null || data.career == null) return false;

            var person = Find(data.personnel, "PLAYER");
            if (person == null || !person.isActive) return false;

            string oldDepartment = person.departmentName;
            string oldPosition = person.positionName;

            person.isActive = false;
            person.positionName = "免职";

            data.career.currentPosition = OfficialPosition.None;
            data.position = "免职";

            data.career.careerHistory.Add(new CareerRecord
            {
                changeType = CareerChangeType.Removal,
                positionName = "免职",
                departmentName = oldDepartment,
                reason = reason,
                year = data.year,
                month = data.month
            });

            Record(data, person, "免职",
                oldDepartment, oldPosition, reason);

            return true;
        }

        public static bool AppointNPC(
            PlayerData data,
            string npcId,
            string position,
            string department,
            string reason)
        {
            var person = data == null ? null : Find(data.personnel, npcId);
            if (person == null) return false;

            return AppointNPC(data, npcId, position,
                person.unitName, department, reason);
        }

        public static bool AppointNPC(
            PlayerData data,
            string npcId,
            string position,
            string unit,
            string department,
            string reason)
        {
            if (data != null && data.organization != null)
                unit = OrganizationSystem.ResolveGovernmentName(data.organization, unit);

            if (data == null || data.npcDatabase == null ||
                !HasVacancy(data, unit, department))
                return false;

            var npc = data.npcDatabase.Find(npcId);
            var person = Find(data.personnel, npcId);

            if (npc == null || person == null) return false;

            string oldDepartment = person.departmentName;
            string oldPosition = person.positionName;

            npc.department = department;
            npc.unitName = unit;
            npc.position = position;

            person.unitName = unit;
            person.departmentName = department;
            person.positionName = position;
            person.isActive = true;

            Record(data, person, "干部任命",
                oldDepartment, oldPosition, reason);

            return true;
        }

        public static bool TransferNPC(
            PlayerData data,
            string npcId,
            string department,
            string reason)
        {
            var person = data == null ? null : Find(data.personnel, npcId);
            if (person == null) return false;

            return TransferNPC(data, npcId,
                person.unitName, department, reason);
        }

        public static bool TransferNPC(
            PlayerData data,
            string npcId,
            string unit,
            string department,
            string reason)
        {
            if (data != null && data.organization != null)
                unit = OrganizationSystem.ResolveGovernmentName(data.organization, unit);

            if (data == null || data.npcDatabase == null ||
                !HasVacancy(data, unit, department))
                return false;

            var npc = data.npcDatabase.Find(npcId);
            var person = Find(data.personnel, npcId);

            if (npc == null || person == null) return false;

            string oldDepartment = person.departmentName;
            string oldPosition = person.positionName;

            npc.department = department;
            npc.unitName = unit;
            person.unitName = unit;
            person.departmentName = department;

            Record(data, person, "干部调动",
                oldDepartment, oldPosition, reason);

            return true;
        }

        public static bool RemoveNPC(
            PlayerData data, string npcId, string reason)
        {
            if (data == null || data.npcDatabase == null) return false;

            var person = Find(data.personnel, npcId);
            if (person == null || !person.isActive) return false;

            string oldDepartment = person.departmentName;
            string oldPosition = person.positionName;

            person.isActive = false;
            person.positionName = "免职";

            Record(data, person, "干部免职",
                oldDepartment, oldPosition, reason);

            return true;
        }
    }
}
