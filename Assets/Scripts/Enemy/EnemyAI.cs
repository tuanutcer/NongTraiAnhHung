using NongTraiAnhHung.Combat;
using NongTraiAnhHung.Family;
using NongTraiAnhHung.Farm;
using NongTraiAnhHung.Visual;
using UnityEngine;

namespace NongTraiAnhHung.Enemy
{
    /// <summary>
    /// AI quái vật (mục 11: Enemy/EnemyAI.cs), đi đúng luồng ở mục 4:
    /// SPAWN → MOVE_TO_FAMILY → ATTACK_FAMILY → (gia đình chết hết) → MOVE_TO_FARM → ATTACK_FARM.
    /// </summary>
    [RequireComponent(typeof(EnemyUnit))]
    public class EnemyAI : MonoBehaviour
    {
        private enum State { MoveToFamily, AttackFamily, MoveToFarm, AttackFarm }

        [SerializeField] private float moveSpeed = 2f;
        [SerializeField] private float attackRange = 1.2f;

        private State _state = State.MoveToFamily;
        private EnemyUnit _self;
        private FamilyManager _familyManager;
        private FarmHealth _farmHealth;
        private Transform _farmPoint;
        private FamilyMember _currentTargetMember;

        private void Awake() => _self = GetComponent<EnemyUnit>();
        private void OnDestroy()
        {
            if (_familyManager != null) _familyManager.ReleaseTarget(_currentTargetMember);
        }
        public void Init(FamilyManager familyManager, FarmHealth farmHealth, Transform farmPoint)
        {
            _familyManager = familyManager;
            _farmHealth = farmHealth;
            _farmPoint = farmPoint;
            _state = State.MoveToFamily;
        }

        private void Update()
        {
            if (_self.Health.IsDead) return;

            switch (_state)
            {
                case State.MoveToFamily: TickMoveToFamily(); break;
                case State.AttackFamily: TickAttackFamily(); break;
                case State.MoveToFarm: TickMoveToFarm(); break;
                case State.AttackFarm: TickAttackFarm(); break;
            }
        }

        private void TickMoveToFamily()
        {
            if (_familyManager.AllDead)
            {
                _state = State.MoveToFarm;
                return;
            }

            // Chọn mục tiêu MỘT LẦN, giữ cho đến khi người đó gục
            if (_currentTargetMember == null || _currentTargetMember.Health.IsDead)
            {
                _familyManager.ReleaseTarget(_currentTargetMember);
                _currentTargetMember = _familyManager.AcquireTarget();
            }

            if (_currentTargetMember == null) { _state = State.MoveToFarm; return; }

            float dist = Vector3.Distance(transform.position, _currentTargetMember.transform.position);
            if (dist <= attackRange) { _state = State.AttackFamily; return; }

            MoveTowards(_currentTargetMember.transform.position);
        }

        private void TickAttackFamily()
        {
            if (_familyManager.AllDead) { _state = State.MoveToFarm; return; }
            if (_currentTargetMember == null || _currentTargetMember.Health.IsDead)
            {
                _state = State.MoveToFamily;
                return;
            }

            float dist = Vector3.Distance(transform.position, _currentTargetMember.transform.position);
            if (dist > attackRange) { _state = State.MoveToFamily; return; }

            _self.AutoAttack.SetTarget(_currentTargetMember.Health);
            float before = _currentTargetMember.Health.CurrentHP;
            _self.AutoAttack.Tick(_currentTargetMember.CurrentDefense);
            if (_currentTargetMember.Health.CurrentHP < before - 0.01f)
                CombatFX.EnemyAttack(_self, _currentTargetMember.transform.position);
        }

        private void TickMoveToFarm()
        {
            if (_farmPoint == null) return;
            float dist = Vector3.Distance(transform.position, _farmPoint.position);
            if (dist <= attackRange) { _state = State.AttackFarm; return; }
            MoveTowards(_farmPoint.position);
        }

        private void TickAttackFarm()
        {
            if (_farmHealth == null || _farmHealth.IsDepleted) return;
            // Farm không có AutoAttack/Health kiểu Combat - trừ thẳng theo damage quái vật mỗi giây (đơn giản hoá).
            _farmHealth.TakeDamage(_self.AutoAttack.Damage * Time.deltaTime);
        }

        private void MoveTowards(Vector3 destination)
        {
            Vector3 dir = (destination - transform.position);
            if (dir.sqrMagnitude < 0.0001f) return;
            dir.Normalize();
            transform.position += dir * moveSpeed * Time.deltaTime;
        }
    }
}
