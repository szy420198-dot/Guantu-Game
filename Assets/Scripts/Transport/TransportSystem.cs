using System;
using System.Collections.Generic;
using UnityEngine;

namespace Quantu
{
    public static class TransportSystem
    {
        public static void Initialize(PlayerData data)
        {
            if (data == null) return;
            if (data.transportData == null)
                data.transportData = new TransportData();
            if (data.transportData.history == null)
                data.transportData.history = new List<TransportTripRecord>();
        }

        public static bool Travel(
            PlayerData data, int mode, string destination,
            int distanceKm, string vehicleId = "")
        {
            Initialize(data);
            if (data == null || data.transportData == null ||
                string.IsNullOrWhiteSpace(destination) ||
                distanceKm < 1 || distanceKm > 500)
                return false;

            string modeName;
            int cost;
            int minutes;
            var transport = data.transportData;

            int congestion = Mathf.Clamp(
                transport.trafficCongestion, 0, 100);

            float trafficFactor = 1f + congestion / 100f;

            switch (mode)
            {
                case 0:
                    modeName = "公交";
                    cost = 2 + distanceKm;
                    minutes = Mathf.CeilToInt(
                        (distanceKm * 5 + 10) * trafficFactor);
                    break;

                case 1:
                    modeName = "地铁";
                    cost = 3 + distanceKm;
                    minutes = distanceKm * 2 + 8;
                    break;

                case 2:
                    modeName = "出租车";
                    cost = 10 + distanceKm * 3;
                    minutes = Mathf.CeilToInt(
                        (distanceKm * 2 + 5) * trafficFactor);
                    break;

                case 3:
                    modeName = "私人汽车";
                    if (data.assets == null ||
                        data.assets.vehicles == null ||
                        data.assets.vehicles.Count == 0)
                    {
                        transport.lastMessage = "没有可用的私人汽车";
                        return false;
                    }

                    var vehicle = string.IsNullOrEmpty(vehicleId)
                        ? data.assets.vehicles[0]
                        : data.assets.vehicles.Find(
                            x => x != null && x.id == vehicleId);

                    if (vehicle == null)
                    {
                        transport.lastMessage = "找不到指定车辆";
                        return false;
                    }

                    modeName = "私人汽车（" + vehicle.name + "）";
                    cost = distanceKm * 2;
                    minutes = Mathf.CeilToInt(
                        (distanceKm * 2 + 5) * trafficFactor);
                    transport.privateCarTrips++;
                    break;

                default:
                    transport.lastMessage = "交通方式无效";
                    return false;
            }

            if (data.money < cost)
            {
                transport.lastMessage = "资金不足，无法支付交通费用";
                return false;
            }

            data.money -= cost;
            transport.totalTrips++;
            transport.monthlyTrips++;
            transport.totalDistanceKm += distanceKm;
            transport.totalSpent += cost;

            transport.history.Add(new TransportTripRecord
            {
                destination = destination.Trim(),
                modeName = modeName,
                distanceKm = distanceKm,
                cost = cost,
                minutes = minutes,
                year = data.year,
                month = data.month,
                day = data.day
            });

            if (transport.history.Count > 50)
                transport.history.RemoveAt(0);

            transport.lastMessage =
                "已抵达" + destination + "，方式：" + modeName +
                "，距离：" + distanceKm + "公里，费用：" +
                cost + "，耗时：" + minutes + "分钟";

            return true;
        }

        public static void AdvanceMonth(PlayerData data)
        {
            Initialize(data);
            if (data == null || data.transportData == null) return;

            var transport = data.transportData;

            if (transport.monthlyTrips > 20)
                transport.trafficCongestion = Mathf.Clamp(
                    transport.trafficCongestion + 2, 0, 100);
            else
                transport.trafficCongestion = Mathf.Clamp(
                    transport.trafficCongestion - 1, 0, 100);

            transport.convenience = Mathf.Clamp(
                100 - transport.trafficCongestion / 2, 0, 100);

            transport.monthlyTrips = 0;
        }

        public static string GetSummary(PlayerData data)
        {
            Initialize(data);
            if (data == null || data.transportData == null)
                return "交通数据不可用";

            var t = data.transportData;
            return "交通拥堵：" + t.trafficCongestion +
                "\n交通便利度：" + t.convenience +
                "\n累计出行：" + t.totalTrips +
                "\n累计里程：" + t.totalDistanceKm + "公里" +
                "\n累计交通支出：" + t.totalSpent +
                "\n私人汽车出行：" + t.privateCarTrips;
        }
    }
}
