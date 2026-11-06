using System;
using System.Collections.Generic;
using UnityEngine;
using NongTraiAnhHung.Core;
using NongTraiAnhHung.Family;

namespace NongTraiAnhHung.Upgrade
{
    public class UpgradeManager : MonoBehaviour
    {
        [SerializeField] private FamilyManager familyManager;

        private int _gold;
        private readonly Dictionary<string, int> _upgradeLevels = new Dictionary<string, int>();

        public int Gold => _gold;
        public event Action<int> OnGoldChanged;
        public event Action<MemberType, StatType, int> OnUpgradeChanged; // member, stat, newLevel

        public void LoadFrom(int gold, Dictionary<string, int> savedUpgrades)
        {
            _gold = gold;
            _upgradeLevels.Clear();
            foreach (var kv in savedUpgrades) _upgradeLevels[kv.Key] = kv.Value;
            OnGoldChanged?.Invoke(_gold);
            RecalculateAllMembers();
        }

        public void AddGold(int amount)
        {
            if (amount <= 0) return;
            _gold += amount;
            OnGoldChanged?.Invoke(_gold);
        }

        /// <summary>Trừ thẳng Gold không qua nâng cấp - dùng cho hình phạt Rút Lui (mục 8, Farm/RunManager.cs).</summary>
        public void SpendGoldDirect(int amount)
        {
            if (amount <= 0) return;
            _gold = Mathf.Max(0, _gold - amount);
            OnGoldChanged?.Invoke(_gold);
        }

        public int GetUpgradeLevel(MemberType member, StatType stat)
        {
            string key = GameData.Key(member, stat);
            return _upgradeLevels.TryGetValue(key, out var lvl) ? lvl : 0;
        }

        public int GetUpgradeCost(MemberType member, StatType stat)
        {
            int currentLevel = GetUpgradeLevel(member, stat);

            return 50 * (currentLevel + 1);
        }

        /// <summary>Trả về false nếu không đủ Gold. Đúng "hệ thống nâng cấp bằng tài nguyên tích lũy" (mục 13).</summary>
        public bool TryUpgrade(MemberType member, StatType stat)
        {
            int cost = GetUpgradeCost(member, stat);
            if (_gold < cost) return false;

            _gold -= cost;
            string key = GameData.Key(member, stat);
            _upgradeLevels[key] = GetUpgradeLevel(member, stat) + 1;

            OnGoldChanged?.Invoke(_gold);
            OnUpgradeChanged?.Invoke(member, stat, _upgradeLevels[key]);
            RecalculateMember(member);
            return true;
        }

        public Dictionary<string, int> ExportForSave() => new Dictionary<string, int>(_upgradeLevels);

        private void RecalculateAllMembers()
        {
            foreach (MemberType m in Enum.GetValues(typeof(MemberType)))
                RecalculateMember(m);
        }

        /// <summary>Gọi bởi UnlockManager ngay sau khi 1 thành viên mới được mở khóa, để
        /// áp lại đúng các cấp nâng đã lưu (nếu người chơi từng nâng trước khi Tái Sinh/đổi máy).</summary>
        public void RecalculateMember(MemberType member)
        {
            var target = FindMember(member);
            if (target == null) return;

            // Mỗi cấp nâng = +10% base cho stat tương ứng (đơn giản hoá cho quy mô đồ án).
            float hpBonus = 0f, dmgBonus = 0f, defBonus = 0f, atkSpeedBonus = 0f;
            hpBonus = 12f * GetUpgradeLevel(member, StatType.HP);
            dmgBonus = 1.5f * GetUpgradeLevel(member, StatType.Damage);
            defBonus = 1f * GetUpgradeLevel(member, StatType.Defense);
            atkSpeedBonus = 0.05f * GetUpgradeLevel(member, StatType.AttackSpeed);

            target.ApplyStats(hpBonus, dmgBonus, defBonus, atkSpeedBonus);
        }

        private FamilyMember FindMember(MemberType type)
        {
            foreach (var m in familyManager.ActiveMembers())
                if (m.Type == type) return m;
            return null;
        }
    }
}
