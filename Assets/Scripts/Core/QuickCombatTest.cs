using UnityEngine;
using NongTraiAnhHung.Family;
using NongTraiAnhHung.Enemy;

namespace NongTraiAnhHung.Core
{
    /// <summary>
    /// CHỈ DÙNG ĐỂ TEST NHANH Combat loop (mục 16 - Vòng 1), không cần dựng đủ
    /// FamilyManager/EnemySpawner/AreaManager. Gắn vào 1 GameObject rỗng, kéo
    /// FamilyMember và EnemyUnit của scene test vào 2 ô bên dưới, nhấn Play.
    /// XÓA GameObject này trước khi dựng scene Battle thật.
    /// </summary>
    public class QuickCombatTest : MonoBehaviour
    {
        [SerializeField] private FamilyMember family;
        [SerializeField] private EnemyUnit enemy;
        [SerializeField] private float logInterval = 1f;

        private float _logTimer;
        private bool _resultLogged;

        private void Start()
        {
            family.ApplyStats(0, 0, 0, 0);
            enemy.ApplyAreaMultiplier(1f, 1f);
        }

        private void Update()
        {
            if (_resultLogged) return;

            float dist = Vector3.Distance(family.transform.position, enemy.transform.position);

            if (!enemy.Health.IsDead && dist <= family.AttackRange)
            {
                family.AutoAttack.SetTarget(enemy.Health);
                family.AutoAttack.Tick(enemy.Defense);
            }

            if (!family.Health.IsDead && dist <= 1.2f)
            {
                enemy.AutoAttack.SetTarget(family.Health);
                enemy.AutoAttack.Tick(family.CurrentDefense);
            }

            _logTimer -= Time.deltaTime;
            if (_logTimer <= 0f)
            {
                _logTimer = logInterval;
                Debug.Log($"[QuickCombatTest] Bo HP: {family.Health.CurrentHP:F0}/{family.Health.MaxHP:F0}   |   Slime HP: {enemy.Health.CurrentHP:F0}/{enemy.Health.MaxHP:F0}");
            }

            if (enemy.Health.IsDead)
            {
                _resultLogged = true;
                Debug.Log("[QuickCombatTest] KET QUA: Slime da chet -> Combat loop hoat dong DUNG.");
            }
            else if (family.Health.IsDead)
            {
                _resultLogged = true;
                Debug.Log("[QuickCombatTest] KET QUA: Bo da chet -> Combat loop van chay, chi la Slime test dang manh hon Bo o test nay.");
            }
        }
    }
}