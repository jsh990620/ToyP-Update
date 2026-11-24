using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class SaveManager
{
    private static string SavePath =>
        Path.Combine(Application.persistentDataPath, "save.json");

    public static GameData CreateNewGame()
    {
        return new GameData
        {
            lastSavedUnixSeconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        };
    }

    public static bool TryLoad(out GameData data)
    {
        data = null;
        if (!File.Exists(SavePath)) return false;

        try
        {
            var json = File.ReadAllText(SavePath);
            GameData loaded = JsonUtility.FromJson<GameData>(json);
            if (loaded == null) return false;

            if (loaded.inventory == null)
                loaded.inventory = new List<EquipmentInstance>();

            loaded.level = Math.Max(1, loaded.level);
            loaded.currentStage = Math.Max(1, loaded.currentStage);
            data = loaded;
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogError($"저장 파일 읽기 실패: {ex}");
            return false;
        }
    }

    public static bool HasValidSave() => TryLoad(out _);

    // 기존 코드와의 호환성을 위해 Load()는 유지한다.
    // 타이틀의 이어하기에서는 실패 여부를 구분하는 TryLoad()를 사용한다.
    public static GameData Load()
    {
        return TryLoad(out GameData data) ? data : CreateNewGame();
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
