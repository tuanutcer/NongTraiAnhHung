using System;
using UnityEngine;

namespace NongTraiAnhHung.Farm
{
    /// <summary>
    /// Farm HP (mục 8, mục 11 - bổ sung theo đúng ghi chú "Cần bổ sung FarmHealth.cs
    /// và GameStateManager.cs/RunManager.cs để quản lý trạng thái Farm HP, toàn bộ gia
    /// đình chết và Rút Lui"). Không dùng chung Health.cs của Combat vì Farm không phải
    /// một đơn vị chiến đấu (không tấn công lại, không Defense).
    /// </summary>
    public class FarmHealth : MonoBehaviour
    {
        [SerializeField] private float maxFarmHP = 200f;
        private float _currentFarmHP;

        public float MaxFarmHP => maxFarmHP;
        public float CurrentFarmHP => _currentFarmHP;
        public bool IsDepleted => _currentFarmHP <= 0f;

        public event Action<float, float> OnFarmHPChanged; // current, max
        public event Action OnFarmDepleted;

        private bool _depletedFired;

        private void Awake() => _currentFarmHP = maxFarmHP;

        public void TakeDamage(float amount)
        {
            if (IsDepleted || amount <= 0f) return;
            _currentFarmHP = Mathf.Max(0f, _currentFarmHP - amount);
            OnFarmHPChanged?.Invoke(_currentFarmHP, maxFarmHP);

            if (_currentFarmHP <= 0f && !_depletedFired)
            {
                _depletedFired = true;
                OnFarmDepleted?.Invoke();
            }
        }

        public void ReviveFull()
        {
            _currentFarmHP = maxFarmHP;
            _depletedFired = false;
            OnFarmHPChanged?.Invoke(_currentFarmHP, maxFarmHP);
        }
    }
}
