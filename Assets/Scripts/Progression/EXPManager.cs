using System;
using UnityEngine;

namespace NongTraiAnhHung.Progression
{
    /// <summary>
    /// Quản lý EXP hiện tại và mốc lên Level (mục 5, mục 11: Progression/EXPManager.cs).
    /// Công thức đúng GDD: EXP cần cho Level tiếp theo = 100 × 1.2^(Level - 1).
    /// </summary>
    [RequireComponent(typeof(LevelManager))]
    public class EXPManager : MonoBehaviour
    {
        private LevelManager _levelManager;
        private float _currentExp;

        public float CurrentExp => _currentExp;
        public event Action<float, float> OnExpChanged; // current, needed-for-next-level

        private void Awake() => _levelManager = GetComponent<LevelManager>();

        public static float ExpRequiredForLevel(int level) => 40f * Mathf.Pow(1.2f, level - 1);

        /// <summary>Khởi tạo lại từ dữ liệu đã lưu (SaveManager).</summary>
        public void LoadFrom(int level, float exp)
        {
            _levelManager.SetLevel(level);
            _currentExp = exp;
            OnExpChanged?.Invoke(_currentExp, ExpRequiredForLevel(_levelManager.CurrentLevel));
        }

        /// <summary>Cộng EXP khi tiêu diệt quái (mục 5), tự động cộng dồn nhiều Level nếu dư nhiều EXP.</summary>
        public void AddExp(float amount)
        {
            if (amount <= 0f) return;
            _currentExp += amount;

            float needed = ExpRequiredForLevel(_levelManager.CurrentLevel);
            while (_currentExp >= needed)
            {
                _currentExp -= needed;
                _levelManager.LevelUp();
                needed = ExpRequiredForLevel(_levelManager.CurrentLevel);
            }

            OnExpChanged?.Invoke(_currentExp, needed);
        }
    }
}
