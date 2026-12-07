using NongTraiAnhHung.Combat;
using NongTraiAnhHung.Enemy;
using NongTraiAnhHung.Visual;
using System.Collections.Generic;
using UnityEngine;


namespace NongTraiAnhHung.Family
{
    /// <summary>
    /// AI của 1 thành viên. Gia đình đứng yên; cả đội cùng nhắm 1 mục tiêu chung
    /// (quái còn sống gần tâm đội hình nhất). Nếu mục tiêu chung ngoài tầm của
    /// thành viên này thì đánh tạm con gần nhất trong tầm của mình.
    /// </summary>
    [RequireComponent(typeof(FamilyMember))]
    public class FamilyAI : MonoBehaviour
    {
        private static readonly List<FamilyAI> All = new List<FamilyAI>();
        private static EnemyUnit _shared;
        private static int _sharedFrame = -1;

        private FamilyMember _member;

        private void Awake() { _member = GetComponent<FamilyMember>(); }
        private void OnEnable() { if (!All.Contains(this)) All.Add(this); }
        private void OnDisable() { All.Remove(this); }

        public void Tick(IReadOnlyList<EnemyUnit> currentEnemies)
        {
            if (_member.Health.IsDead) return;

            EnemyUnit target = GetSharedTarget(currentEnemies);
            if (target == null || !InRange(target))
                target = FindNearestInRange(currentEnemies);   // dự phòng

            if (target == null)
            {
                _member.AutoAttack.ClearTarget();
                return;
            }

            _member.AutoAttack.SetTarget(target.Health);
            float before = target.Health.CurrentHP;
            _member.AutoAttack.Tick(target.Defense);
            if (target.Health.CurrentHP < before - 0.01f)
                CombatFX.MemberAttack(_member, target.transform.position);
        }

        private bool InRange(EnemyUnit e)
        {
            return Vector3.Distance(transform.position, e.transform.position) <= _member.AttackRange;
        }

        // Mục tiêu chung: quái sống gần tâm đội hình nhất, tính 1 lần mỗi frame
        private static EnemyUnit GetSharedTarget(IReadOnlyList<EnemyUnit> enemies)
        {
            if (_sharedFrame == Time.frameCount) return _shared;
            _sharedFrame = Time.frameCount;

            Vector3 center = Vector3.zero; int n = 0;
            foreach (var f in All)
            {
                if (f == null || f._member.Health.IsDead) continue;
                center += f.transform.position; n++;
            }
            if (n == 0) { _shared = null; return null; }
            center /= n;

            EnemyUnit best = null; float bestDist = float.MaxValue;
            foreach (var e in enemies)
            {
                if (e == null || e.Health.IsDead) continue;
                float d = Vector3.Distance(center, e.transform.position);
                if (d < bestDist) { bestDist = d; best = e; }
            }
            _shared = best;
            return best;
        }

        private EnemyUnit FindNearestInRange(IReadOnlyList<EnemyUnit> enemies)
        {
            EnemyUnit best = null; float bestDist = float.MaxValue;
            foreach (var e in enemies)
            {
                if (e == null || e.Health.IsDead) continue;
                float d = Vector3.Distance(transform.position, e.transform.position);
                if (d <= _member.AttackRange && d < bestDist) { bestDist = d; best = e; }
            }
            return best;
        }
    }
}