using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using NongTraiAnhHung.Core;

namespace NongTraiAnhHung.Persistence
{
    /// <summary>
    /// Lưu/tải tiến trình bằng file JSON local (mục 11: "SaveManager.cs là bắt buộc...
    /// có thể triển khai đơn giản bằng PlayerPrefs hoặc file JSON local, không cần server").
    /// Đây là file JSON, không cần server, phù hợp quy mô đồ án sinh viên.
    /// </summary>
    public class SaveManager : MonoBehaviour
    {
        private static string SavePath => Path.Combine(Application.persistentDataPath, "save.json");

        public bool HasSaveFile() => File.Exists(SavePath);
        public void DeleteSave()
        {
            if (File.Exists(SavePath)) File.Delete(SavePath);
        }
        public GameData Load()
        {
            if (!HasSaveFile()) return new GameData(); // lần đầu chơi: Level 1, EXP 0 (mục 5)

            try
            {
                string json = File.ReadAllText(SavePath);
                var wrapper = JsonUtility.FromJson<SerializableWrapper>(json);
                return wrapper.ToGameData();
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveManager] Lỗi khi đọc save.json, dùng dữ liệu mặc định: {e.Message}");
                return new GameData();
            }
        }

        public void Save(GameData data)
        {
            try
            {
                var wrapper = SerializableWrapper.FromGameData(data);
                string json = JsonUtility.ToJson(wrapper, prettyPrint: true);
                File.WriteAllText(SavePath, json);
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveManager] Lỗi khi ghi save.json: {e.Message}");
            }
        }

        // JsonUtility không serialize Dictionary trực tiếp -> chuyển sang 2 list song song.
        [Serializable]
        private class SerializableWrapper
        {
            public int level;
            public float currentExp;
            public int gold;
            public List<string> unlockedMembers;
            public List<string> upgradeKeys;
            public List<int> upgradeValues;
            public int highestAreaUnlocked;
            public int currentArea;

            public static SerializableWrapper FromGameData(GameData d)
            {
                var w = new SerializableWrapper
                {
                    level = d.level,
                    currentExp = d.currentExp,
                    gold = d.gold,
                    unlockedMembers = new List<string>(d.unlockedMembers),
                    upgradeKeys = new List<string>(),
                    upgradeValues = new List<int>(),
                    highestAreaUnlocked = d.highestAreaUnlocked,
                    currentArea = d.currentArea,
                };
                foreach (var kv in d.upgradeLevels)
                {
                    w.upgradeKeys.Add(kv.Key);
                    w.upgradeValues.Add(kv.Value);
                }
                return w;
            }

            public GameData ToGameData()
            {
                var d = new GameData
                {
                    level = level,
                    currentExp = currentExp,
                    gold = gold,
                    unlockedMembers = unlockedMembers ?? new List<string> { MemberType.Bo.ToString() },
                    highestAreaUnlocked = highestAreaUnlocked <= 0 ? 1 : highestAreaUnlocked,
                    currentArea = currentArea <= 0 ? 1 : currentArea,
                };
                d.upgradeLevels = new Dictionary<string, int>();
                if (upgradeKeys != null)
                    for (int i = 0; i < upgradeKeys.Count; i++)
                        d.upgradeLevels[upgradeKeys[i]] = upgradeValues[i];
                return d;
            }
        }
    }
}
