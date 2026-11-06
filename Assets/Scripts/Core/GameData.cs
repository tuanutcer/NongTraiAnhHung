using System;
using System.Collections.Generic;

namespace NongTraiAnhHung.Core
{
    public enum MemberType { Bo, Me, ConTrai, ConGai }

    public enum StatType { HP, Damage, Defense, AttackSpeed, Healing, SkillCooldown, AttackRange }

    /// <summary>
    /// Toàn bộ dữ liệu cần lưu giữa các lần chơi (mục 5,6,7,13 - "tài nguyên và tiến trình
    /// được lưu giữa các lần chơi"). SaveManager.cs serialize/deserialize class này ra JSON.
    /// </summary>
    [Serializable]
    public class GameData
    {
        public int level = 1;
        public float currentExp = 0f;
        public int gold = 0;

        // Level cao nhất từng mở khóa cho từng thành viên (Bố luôn có ngay từ đầu)
        public List<string> unlockedMembers = new List<string> { MemberType.Bo.ToString() };

        // key: "MemberType_StatType" -> upgrade level hiện tại (0 = chưa nâng cấp)
        public Dictionary<string, int> upgradeLevels = new Dictionary<string, int>();

        public int highestAreaUnlocked = 1;
        public int currentArea = 1;

        public static string Key(MemberType m, StatType s) => $"{m}_{s}";
    }
}
