using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class SaveManager
{
    private static string SavePath =>
        Path.Combine(Application.persistentDataPath, "save.json");

    public static GameData Load()
    {
        if (File.Exists(SavePath))
        {
            try
            {
                var json = File.ReadAllText(SavePath);
                GameData data = JsonUtility.FromJson<GameData>(json);
                if (data != null)
                {
                    if (data.inventory == null)
                        data.inventory = new List<EquipmentInstance>();
                    data.level = Math.Max(1, data.level);
                    data.currentStage = Math.Max(1, data.currentStage);
                    return data;
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"저장 파일 읽기 실패: {ex}");
            }
        }

        return new GameData
        {
            lastSavedUnixSeconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        };
    }

    public static void Save(GameData data)
    {
        try
        {
            data.lastSavedUnixSeconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
        }
        catch (Exception ex)
        {
            Debug.LogError($"저장 실패: {ex}");
        }
    }
}
