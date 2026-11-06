using UnityEngine;
using NongTraiAnhHung.Combat;
using NongTraiAnhHung.Enemy;

namespace NongTraiAnhHung.Family
{
    /// <summary>
    /// AI của 1 thành viên (mục 11: Family/FamilyAI.cs). Gia đình đứng yên, chỉ chọn
    /// quái vật gần nhất còn sống trong tầm đánh và tự động tấn công (mục 4, mục 12).
    /// FamilyManager gọi Tick() cho từng thành viên mỗi frame trong lúc Battle diễn ra.
    /// </summary>
    [RequireComponent(typeof(FamilyMember))]
    public class FamilyAI : MonoBehaviour
    {
        private FamilyMember _member;

        private void Awake()
        {
            _member = GetComponent<FamilyMember>();
        }

        /// <summary>currentEnemies: danh sách quái còn sống đang trong trận, do EnemySpawner/WaveManager cung cấp.</summary>
        public void Tick(System.Collections.Generic.IReadOnlyList<EnemyUnit> currentEnemies)
        {
            if (_member.Health.IsDead) return;

            EnemyUnit target = FindNearestInRange(currentEnemies);
            if (target == null)
            {
                _member.AutoAttack.ClearTarget();
                return;
            }

            _member.AutoAttack.SetTarget(target.Health);
            _member.AutoAttack.Tick(target.Defense);
        }

        private EnemyUnit FindNearestInRange(System.Collections.Generic.IReadOnlyList<EnemyUnit> enemies)
        {
            EnemyUnit best = null;
            float bestDist = float.MaxValue;
            foreach (var e in enemies)
            {
                if (e == null || e.Health.IsDead) continue;
                float d = Vector3.Distance(transform.position, e.transform.position);
                if (d <= _member.AttackRange && d < bestDist)
                {
                    bestDist = d;
                    best = e;
                }
            }
            return best;
        }
    }
}
