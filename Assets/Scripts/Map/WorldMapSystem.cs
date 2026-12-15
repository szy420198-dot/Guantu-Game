using System.Collections.Generic;

namespace Quantu
{
    public static class WorldMapSystem
    {
        public static void Initialize(PlayerData data)
        {
            if (data == null) return;

            if (data.worldMapData == null)
                data.worldMapData = new WorldMapData();

            if (data.organization == null)
                data.organization = new OrganizationData();

            AdministrativeHierarchySystem.Initialize(data.organization);

            var map = data.worldMapData;
        var units = data.organization.administrativeUnits;

            if (units == null || units.Count == 0) return;

            if (FindById(data, map.currentUnitId) == null)
            {
                AdministrativeUnit start =
                    AdministrativeHierarchySystem.Find(
                        data.organization, "清河镇");

                if (start == null)
                    start = AdministrativeHierarchySystem.Find(
                        data.organization, "青岚县");

                if (start == null) start = units[0];

                if (start != null)
                {
                    map.currentUnitId = start.unitId;
                    map.currentUnitName = start.unitName;
                    map.currentUnitLevel = start.level;
                }
            }

            if (map.travelHistory == null)
                map.travelHistory = new List<WorldTravelRecord>();
        }

        public static AdministrativeUnit FindById(
            PlayerData data, string id)
        {
            if (data == null || data.organization == null ||
                data.organization.administrativeUnits == null ||
                string.IsNullOrEmpty(id))
                return null;

            foreach (var unit in data.organization.administrativeUnits)
                if (unit != null && unit.unitId == id)
                    return unit;

            return null;
        }

        public static int GetDistance(
            PlayerData data, string fromId, string toId)
        {
            if (data == null || string.IsNullOrEmpty(fromId) ||
                string.IsNullOrEmpty(toId))
                return -1;

            if (fromId == toId) return 0;

            if (data.organization == null) return -1;
        var units = data.organization.administrativeUnits;
            if (units == null) return -1;

            var queue = new Queue<string>();
            var distances = new Dictionary<string, int>();

            queue.Enqueue(fromId);
            distances[fromId] = 0;

            while (queue.Count > 0)
            {
                string current = queue.Dequeue();
                int nextDistance = distances[current] + 1;

                foreach (var unit in units)
                {
                    if (unit == null || string.IsNullOrEmpty(unit.unitId))
                        continue;

                    bool connected =
                        unit.parentUnitId == current ||
                        unit.unitId == current &&
                        !string.IsNullOrEmpty(unit.parentUnitId);

                    if (!connected) continue;

                    string next = unit.unitId == current
                        ? unit.parentUnitId : unit.unitId;

                    if (string.IsNullOrEmpty(next) ||
                        distances.ContainsKey(next))
                        continue;

                    if (next == toId) return nextDistance;

                    distances[next] = nextDistance;
                    queue.Enqueue(next);
                }
            }

            return -1;
        }

        public static int GetTravelDays(
            PlayerData data, string destinationId)
        {
            if (data == null || data.worldMapData == null) return -1;

            int distance = GetDistance(
                data, data.worldMapData.currentUnitId, destinationId);

            return distance <= 0 ? distance : distance;
        }

        public static int GetTravelCost(
            PlayerData data, string destinationId)
        {
            int days = GetTravelDays(data, destinationId);
            return days <= 0 ? 0 : days * 100;
        }

        public static bool StartTravel(
            PlayerData data, string destinationId)
        {
            if (data == null || data.worldMapData == null) return false;

            var map = data.worldMapData;

            if (map.travelDaysRemaining > 0)
            {
                map.lastTravelMessage = "当前正在旅途中";
                return false;
            }

            var destination = FindById(data, destinationId);
            if (destination == null)
            {
                map.lastTravelMessage = "目的地不存在";
                return false;
            }

            if (destinationId == map.currentUnitId)
            {
                map.lastTravelMessage = "你已经在这个行政区域";
                return false;
            }

            int days = GetTravelDays(data, destinationId);
            int cost = GetTravelCost(data, destinationId);

            if (days <= 0)
            {
                map.lastTravelMessage = "目的地与当前位置不连通";
                return false;
            }

            if (data.money < cost)
            {
                map.lastTravelMessage = "资金不足，需要路费：" + cost;
                return false;
            }

            data.money -= cost;
            map.destinationUnitId = destination.unitId;
            map.destinationUnitName = destination.unitName;
            map.travelDaysRemaining = days;
            map.travelTotalDays = days;
            map.travelCost = cost;
            map.lastTravelMessage =
                "出行开始：前往" + destination.unitName +
                "，预计" + days + "天，路费" + cost;

            return true;
        }

        public static void AdvanceDay(PlayerData data)
        {
            if (data == null || data.worldMapData == null) return;

            var map = data.worldMapData;
            if (map.travelDaysRemaining <= 0) return;

            map.travelDaysRemaining--;

            if (map.travelDaysRemaining > 0)
            {
                map.lastTravelMessage =
                    "正在前往" + map.destinationUnitName +
                    "，剩余" + map.travelDaysRemaining + "天";
                return;
            }

            var destination = FindById(data, map.destinationUnitId);
            if (destination == null)
            {
                map.lastTravelMessage = "目的地数据异常，行程终止";
                map.destinationUnitId = "";
                map.destinationUnitName = "";
                map.travelDaysRemaining = 0;
                map.travelTotalDays = 0;
                map.travelCost = 0;
                return;
            }

            string fromName = map.currentUnitName;
            map.currentUnitId = destination.unitId;
            map.currentUnitName = destination.unitName;
            map.currentUnitLevel = destination.level;

            if (destination.level == AdministrativeLevel.Prefecture)
                data.cityName = destination.unitName;

            if (map.travelHistory == null)
                map.travelHistory = new List<WorldTravelRecord>();

            map.travelHistory.Add(new WorldTravelRecord
            {
                fromUnitName = fromName,
                toUnitName = destination.unitName,
                days = map.travelTotalDays > 0 ? map.travelTotalDays : map.travelDaysRemaining + 1,
                cost = map.travelCost,
                year = data.year,
                month = data.month,
                day = data.day
            });

            if (map.travelHistory.Count > 50)
                map.travelHistory.RemoveAt(0);

            map.lastTravelMessage =
                "已抵达：" + destination.unitName;

            map.destinationUnitId = "";
            map.destinationUnitName = "";
            map.travelDaysRemaining = 0;
            map.travelTotalDays = 0;
            map.travelCost = 0;
        }
    }
}
