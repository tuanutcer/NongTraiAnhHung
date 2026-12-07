using System;
using System.Collections.Generic;
using UnityEngine;
using NongTraiAnhHung.Core;
using NongTraiAnhHung.Family;
using NongTraiAnhHung.Upgrade;

namespace NongTraiAnhHung.Progression
{
    /// <summary>
    /// Mở khóa thành viên theo ngưỡng Level (mục 3): Mẹ >= 5, Con trai >= 10, Con gái >= 15.
    /// Dùng "lớn hơn hoặc bằng" để load save ở Level cao vẫn mở đủ thành viên.
    /// </summary>
    public class UnlockManager : MonoBehaviour
    {
        [SerializeField] private LevelManager levelManager;
        [SerializeField] private FamilyManager familyManager;
        [SerializeField] private UpgradeManager upgradeManager;

        private static readonly (int level, MemberType member)[] UnlockTable =
        {
            (5, MemberType.Me),
            (10, MemberType.ConTrai),
            (15, MemberType.ConGai),
        };

        public event Action<MemberType> OnMemberUnlocked;
        public bool Suppress { get; set; }
        private void OnEnable() => levelManager.OnLevelChanged += HandleLevelChanged;
        private void OnDisable() => levelManager.OnLevelChanged -= HandleLevelChanged;

        private void HandleLevelChanged(int newLevel)
        {
            foreach (var (level, member) in UnlockTable)
            {
                if (newLevel >= level && !familyManager.IsUnlocked(member))
                {
                    familyManager.SetUnlocked(member);
                    upgradeManager.RecalculateMember(member);
                    if (!Suppress) OnMemberUnlocked?.Invoke(member);
                }
            }
        }

        /// <summary>Gọi lúc load save: mở lại thành viên đã lưu, rồi bù thêm theo Level hiện tại.</summary>
        public void ApplyUnlockedFromSave(IEnumerable<MemberType> unlockedMembers)
        {
            int lv = levelManager.CurrentLevel;
            foreach (var m in unlockedMembers)
            {
                if (!MeetsLevel(m, lv)) continue;   // save sai/cũ thì bỏ qua
                familyManager.SetUnlocked(m);
                upgradeManager.RecalculateMember(m);
            }
            HandleLevelChanged(lv);
        }

        private static bool MeetsLevel(MemberType m, int level)
        {
            foreach (var (req, member) in UnlockTable)
                if (member == m) return level >= req;
            return true; // Bố luôn được mở
        }
    }
}