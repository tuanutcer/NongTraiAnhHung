using UnityEngine;
using NongTraiAnhHung.Combat;
using NongTraiAnhHung.Core;

namespace NongTraiAnhHung.Family
{
    /// <summary>
    /// Dữ liệu + trạng thái 1 thành viên gia đình (mục 11: Family/FamilyMember.cs).
    /// Gia đình ĐỨNG CỐ ĐỊNH (mục 4: "Không có điều khiển di chuyển nhân vật"),
    /// nên script này KHÔNG di chuyển - chỉ giữ stat và Health, việc chọn mục tiêu +
    /// tấn công do FamilyAI.cs điều khiển.
    /// Bản Buổi 8 (test di chuyển) đã được thay thế bằng bản chính thức này ở Buổi 9.
    /// </summary>
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(AutoAttack))]
    public class FamilyMember : MonoBehaviour
    {
        [Header("Danh tính (mục 3)")]
        [SerializeField] private MemberType memberType = MemberType.Bo;

        [Header("Chỉ số gốc tại UpgradeLevel = 0 (mục 18.2)")]
        [SerializeField] private float baseHP = 120f;
        [SerializeField] private float baseDamage = 12f;
        [SerializeField] private float baseDefense = 8f;
        [SerializeField] private float baseAttackSpeed = 0.9f;
        [SerializeField] private float attackRange = 1.2f; // Con gái sẽ set cao hơn (tầm xa)

        public MemberType Type => memberType;
        public float AttackRange => attackRange;
        public float CurrentDefense { get; private set; }

        private Health _health;
        private AutoAttack _autoAttack;

        private void Awake()
        {
            _health = GetComponent<Health>();
            _autoAttack = GetComponent<AutoAttack>();
        }

        /// <summary>Gọi bởi FamilyManager sau khi đọc UpgradeManager để áp chỉ số đã nâng cấp.</summary>
        public void ApplyStats(float hpBonus, float damageBonus, float defenseBonus, float attackSpeedBonus)
        {
            _health.SetMaxHP(baseHP + hpBonus, refill: true);
            _autoAttack.Damage = baseDamage + damageBonus;
            CurrentDefense = baseDefense + defenseBonus;
            _autoAttack.AttackSpeed = baseAttackSpeed + attackSpeedBonus;
        }

        public Health Health => _health;
        public AutoAttack AutoAttack => _autoAttack;
    }
}
