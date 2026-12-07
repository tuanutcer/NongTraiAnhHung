using NongTraiAnhHung.Core;
using UnityEngine;

namespace NongTraiAnhHung.Combat
{
    /// <summary>
    /// Nhịp tấn công tự động (mục 11: Combat/AutoAttack.cs). Gắn vào cả Family member
    /// và Enemy. FamilyAI.cs / EnemyAI.cs gán Target và Damage rồi gọi Tick() mỗi frame
    /// khi đang trong tầm đánh - tự lo cooldown theo AttackSpeed (đòn/giây).
    /// </summary>
    public class AutoAttack : MonoBehaviour
    {
        [SerializeField] private float attackSpeed = 1f; // đòn / giây
        [SerializeField] private float damage = 10f;
        [SerializeField] private float defense = 0f; // của chính mình, không dùng ở đây nhưng để tiện đọc

        private float _cooldown;
        private Health _targetHealth;

        public float AttackSpeed { get => attackSpeed; set => attackSpeed = Mathf.Max(0.01f, value); }
        public float Damage { get => damage; set => damage = value; }

        public void SetTarget(Health targetHealth) => _targetHealth = targetHealth;
        public void ClearTarget() => _targetHealth = null;
        public bool HasTarget => _targetHealth != null && !_targetHealth.IsDead;

        /// <summary>Gọi mỗi frame khi đang trong tầm đánh mục tiêu hiện tại.</summary>
        public void Tick(float defenderDefense)
        {
            if (_targetHealth == null || _targetHealth.IsDead) return;

            _cooldown -= Time.deltaTime;
            if (_cooldown > 0f) return;

            _cooldown = 1f / attackSpeed;
            DamageDealer.ApplyAttack(damage, defenderDefense, _targetHealth);
            AudioManager.Play(NongTraiAnhHung.Core.Sfx.Hit);
        }
    }
}
