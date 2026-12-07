using System;
using UnityEngine;
using NongTraiAnhHung.Core;

namespace NongTraiAnhHung.Combat
{
    /// <summary>
    /// Component HP dùng chung cho cả Family và Enemy (mục 11: Combat/Health.cs).
    /// Không tự biết mình thuộc phe nào - DamageDealer/CombatManager điều phối.
    /// </summary>
    public class Health : MonoBehaviour
    {
        [SerializeField] private float maxHP = 100f;
        private float _currentHP;

        public float MaxHP => maxHP;
        public float CurrentHP => _currentHP;
        public bool IsDead => _currentHP <= 0f;

        /// <summary>Bắn ra khi HP về 0 (lần đầu tiên). Người nghe: CombatManager, FamilyManager.</summary>
        public event Action<Health> OnDeath;
        /// <summary>Bắn ra mỗi khi HP thay đổi (để UI cập nhật thanh máu).</summary>
        public event Action<Health, float, float> OnHPChanged; // (self, current, max)

        private bool _deathFired;

        private void Awake()
        {
            _currentHP = maxHP;
        }

        public void SetMaxHP(float newMax, bool refill = true)
        {
            maxHP = newMax;
            if (refill) _currentHP = maxHP;
            OnHPChanged?.Invoke(this, _currentHP, maxHP);
        }

        public void TakeDamage(float amount)
        {
            if (IsDead || amount <= 0f) return;
            _currentHP = Mathf.Max(0f, _currentHP - amount);
            OnHPChanged?.Invoke(this, _currentHP, maxHP);

            if (_currentHP <= 0f && !_deathFired)
            {
                _deathFired = true;
                OnDeath?.Invoke(this);
            }
        }

        public void Heal(float amount)
        {
            if (amount <= 0f) return;
            _currentHP = Mathf.Min(maxHP, _currentHP + amount);
            OnHPChanged?.Invoke(this, _currentHP, maxHP);
        }

        /// <summary>Hồi đầy máu và cho phép chết lại (dùng khi Rút Lui / bắt đầu wave mới).</summary>
        public void ReviveFull()
        {
            _currentHP = maxHP;
            _deathFired = false;
            OnHPChanged?.Invoke(this, _currentHP, maxHP);
        }
    }
}
