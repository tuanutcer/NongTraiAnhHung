using System;
using UnityEngine;

namespace NongTraiAnhHung.Progression
{
    /// <summary>
    /// Chỉ giữ giá trị Level hiện tại + bắn sự kiện khi đổi (mục 11: Progression/LevelManager.cs).
    /// EXPManager.cs là nơi duy nhất gọi LevelUp() (tách trách nhiệm: EXP tính toán,
    /// Level chỉ lưu trạng thái + thông báo cho UnlockManager/UI).
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        [SerializeField] private int currentLevel = 1;
        public int CurrentLevel => currentLevel;

        public event Action<int> OnLevelChanged;

        public void SetLevel(int level)
        {
            currentLevel = level;
            OnLevelChanged?.Invoke(currentLevel);
        }

        public void LevelUp()
        {
            currentLevel++;
            OnLevelChanged?.Invoke(currentLevel);
        }
    }
}
