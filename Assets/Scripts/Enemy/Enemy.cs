using NongTraiAnhHung.Combat;
using NongTraiAnhHung.Core;
using UnityEngine;

namespace NongTraiAnhHung.Enemy
{
    /// <summary>
    /// Dữ liệu 1 quái vật (mục 11: Enemy/Enemy.cs). Lớp được đặt tên EnemyUnit thay vì
    /// Enemy để tránh trùng tên với namespace NongTraiAnhHung.Enemy - vẫn đúng file
    /// Enemy.cs theo kiến trúc script trong GDD.
    /// </summary>
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(AutoAttack))]
    public class EnemyUnit : MonoBehaviour
    {
        [Header("Định danh (mục 7)")]
        [SerializeField] private string enemyName = "Slime";
        [SerializeField] private bool isBoss = false;

        [Header("Chỉ số gốc (trước khi nhân hệ số khu vực)")]
        [SerializeField] private float baseHP = 30f;
        [SerializeField] private float baseDamage = 5f;
        [SerializeField] private float baseDefense = 0f;
        [SerializeField] private float baseAttackSpeed = 0.8f;

        [Header("Phần thưởng gốc (mục 7 - nhân theo hệ số khu vực)")]
        [SerializeField] private int baseExpReward = 5;
        [SerializeField] private int baseGoldReward = 5;

        public string EnemyName => enemyName;
        public bool IsBoss => isBoss;
        public float Defense { get; private set; }
        public int ExpReward { get; private set; }
        public int GoldReward { get; private set; }

        public Health Health { get; private set; }
        public AutoAttack AutoAttack { get; private set; }

        private void Awake()
        {
            Health = GetComponent<Health>();
            AutoAttack = GetComponent<AutoAttack>();
            Health.OnDeath += _ => AudioManager.Play(Sfx.EnemyDie);
        }

        /// <summary>Gọi bởi EnemySpawner ngay sau khi Instantiate, theo hệ số khu vực (mục 7 - bảng Area).</summary>
        public void ApplyAreaMultiplier(float hpMult, float damageMult)
        {
            Health.SetMaxHP(baseHP * hpMult, refill: true);
            AutoAttack.Damage = baseDamage * damageMult;
            AutoAttack.AttackSpeed = baseAttackSpeed;
            Defense = baseDefense;
            ExpReward = Mathf.RoundToInt(baseExpReward * hpMult);
            GoldReward = Mathf.RoundToInt(baseGoldReward * hpMult);
        }
    }
}
