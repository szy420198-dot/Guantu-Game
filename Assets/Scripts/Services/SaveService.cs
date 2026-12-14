using System.IO;
using UnityEngine;
namespace Guantu
{
    public static class SaveService
    {
        private static string SavePath => Path.Combine(Application.persistentDataPath, "guantu_save_v1.json");
        public static void Save(PlayerData data)
        {
            File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
        }
        public static PlayerData Load()
        {
            if (!File.Exists(SavePath)) return null;
            return JsonUtility.FromJson<PlayerData>(File.ReadAllText(SavePath));
        }
    }
}
