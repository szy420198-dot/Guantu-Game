using System;
using System.IO;
using UnityEngine;

namespace Quantu
{
    public static class SaveService
    {
        private static string SavePath =>
            Path.Combine(Application.persistentDataPath, "quantu_save_v1.json");

        private static string BackupPath => SavePath + ".bak";
        private static string TempPath => SavePath + ".tmp";

        public static void Save(PlayerData data)
        {
            if (data == null)
            {
                Debug.LogError("存档失败：玩家数据为空");
                return;
            }

            try
            {
                Directory.CreateDirectory(Application.persistentDataPath);
                File.WriteAllText(TempPath, JsonUtility.ToJson(data, true));

                if (File.Exists(SavePath))
                    File.Copy(SavePath, BackupPath, true);

                File.Copy(TempPath, SavePath, true);
                File.Delete(TempPath);
            }
            catch (Exception e)
            {
                Debug.LogError("存档失败：" + e.Message);
            }
        }

        public static PlayerData Load()
        {
            if (File.Exists(SavePath))
            {
                try
                {
                    var data = JsonUtility.FromJson<PlayerData>(
                        File.ReadAllText(SavePath));
                    if (data != null) return data;
                }
                catch (Exception e)
                {
                    Debug.LogWarning("主存档读取失败：" + e.Message);
                }
            }

            if (File.Exists(BackupPath))
            {
                try
                {
                    var data = JsonUtility.FromJson<PlayerData>(
                        File.ReadAllText(BackupPath));
                    if (data != null)
                    {
                        File.Copy(BackupPath, SavePath, true);
                        Debug.LogWarning("已从备份存档恢复");
                        return data;
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError("备份存档读取失败：" + e.Message);
                }
            }

            return null;
        }
    }
}
