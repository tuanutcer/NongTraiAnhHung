using System;
using System.Collections.Generic;
using UnityEngine;

namespace NongTraiAnhHung.Area
{
    [Serializable]
    public class AreaDefinition
    {
        public string areaName;              // vd "Area 1 - Dong Co"
        public List<GameObject> enemyPrefabs; // quái thường của khu vực
        public GameObject bossPrefab;
        public float hpMultiplier = 1f;
        public float damageMultiplier = 1f;
    }

    /// <summary>
    /// Danh sách 5 khu vực + hệ số độ khó (mục 7, mục 11: Area/AreaManager.cs).
    /// Đúng bảng độ khó: Area1 x1/x1, Area2 x2/x1.5, Area3 x4/x2, Area4 x7/x3, Area5 x12/x4.
    /// </summary>
    public class AreaManager : MonoBehaviour
    {
        [SerializeField] private List<AreaDefinition> areas = new List<AreaDefinition>(); // gán 5 phần tử trong Inspector

        private int _currentAreaIndex = 0;   // 0-based, Area 1 = index 0
        private int _highestUnlockedIndex = 0;

        public event Action<int> OnAreaChanged;      // area index (0-based)
        public event Action<int> OnNewAreaUnlocked;  // area index vừa mở

        public AreaDefinition CurrentArea => areas[_currentAreaIndex];
        public int CurrentAreaNumber => _currentAreaIndex + 1;
        public int HighestUnlockedNumber => _highestUnlockedIndex + 1;
        public int TotalAreas => areas.Count;

        public void LoadFrom(int currentArea1Based, int highestUnlocked1Based)
        {
            _currentAreaIndex = Mathf.Clamp(currentArea1Based - 1, 0, areas.Count - 1);
            _highestUnlockedIndex = Mathf.Clamp(highestUnlocked1Based - 1, 0, areas.Count - 1);
            OnAreaChanged?.Invoke(_currentAreaIndex);
        }

        public bool SelectArea(int areaNumber1Based)
        {
            int idx = areaNumber1Based - 1;
            if (idx < 0 || idx > _highestUnlockedIndex || idx >= areas.Count) return false;
            _currentAreaIndex = idx;
            OnAreaChanged?.Invoke(_currentAreaIndex);
            return true;
        }

        /// <summary>Gọi bởi WaveManager khi hạ Boss - mở khu vực tiếp theo VĨNH VIỄN (mục 7).</summary>
        public void UnlockNextArea()
        {
            if (_currentAreaIndex < _highestUnlockedIndex) return; // đang chơi lại khu cũ
            if (_highestUnlockedIndex >= areas.Count - 1) return;  // đã ở khu cuối
            _highestUnlockedIndex++;
            OnNewAreaUnlocked?.Invoke(_highestUnlockedIndex);
        }
        public bool SelectPrevious() => SelectArea(CurrentAreaNumber - 1);
        public bool SelectNext() => SelectArea(CurrentAreaNumber + 1);
    }
}
