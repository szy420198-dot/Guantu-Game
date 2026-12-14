namespace Guantu
{
    public static class CityPublicServiceSystem
    {
        // 改善公共服务，数值范围为0-100
        public static void ImproveEducation(CityData city, int amount)
        {
            if (city == null) return;
            city.educationLevel = Clamp(city.educationLevel + amount);
            UpdateSatisfaction(city);
        }

        public static void ImproveMedical(CityData city, int amount)
        {
            if (city == null) return;
            city.medicalLevel = Clamp(city.medicalLevel + amount);
            UpdateSatisfaction(city);
        }

        public static void ImproveTransportation(CityData city, int amount)
        {
            if (city == null) return;
            city.transportationLevel = Clamp(city.transportationLevel + amount);
            UpdateSatisfaction(city);
        }

        public static void ImproveHousing(CityData city, int amount)
        {
            if (city == null) return;
            city.housingLevel = Clamp(city.housingLevel + amount);
            UpdateSatisfaction(city);
        }

        public static void ImproveEnvironment(CityData city, int amount)
        {
            if (city == null) return;
            city.environmentLevel = Clamp(city.environmentLevel + amount);
            UpdateSatisfaction(city);
        }

        // 根据公共服务水平计算居民满意度
        public static void UpdateSatisfaction(CityData city)
        {
            if (city == null) return;

            int average =
                (city.educationLevel +
                 city.medicalLevel +
                 city.transportationLevel +
                 city.housingLevel +
                 city.environmentLevel) / 5;

            city.residentSatisfaction = Clamp(average);
        }

        private static int Clamp(int value)
        {
            if (value < 0) return 0;
            if (value > 100) return 100;
            return value;
        }
    }
}
