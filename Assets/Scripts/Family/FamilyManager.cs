using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using NongTraiAnhHung.Core;
using NongTraiAnhHung.Enemy;

namespace NongTraiAnhHung.Family
{
    /// <summary>
    /// Quản lý cả 4 thành viên (mục 11: Family/FamilyManager.cs). Theo dõi ai còn sống,
    /// ai đã mở khóa, bắn sự kiện AllDead cho GameStateManager (mục 4 - luồng quái vật).
    /// </summary>
    public class FamilyManager : MonoBehaviour
    {
        [SerializeField] private List<FamilyMember> allMembers = new List<FamilyMember>(); // kéo cả 4 vào, kể cả chưa mở khóa (Set inactive)
        public IReadOnlyList<FamilyMember> AllMembers => allMembers;
        private readonly HashSet<MemberType> _unlocked = new HashSet<MemberType> { MemberType.Bo };

        public event Action OnAllDead;
        private bool _allDeadFired;

        public bool AllDead
        {
            get
            {
                foreach (var m in ActiveMembers())
                    if (!m.Health.IsDead) return false;
                return true;
            }
        }

        public IEnumerable<FamilyMember> ActiveMembers()
        {
            foreach (var m in allMembers)
                if (m != null && m.gameObject.activeInHierarchy && _unlocked.Contains(m.Type))
                    yield return m;
        }

        public void SetUnlocked(MemberType type)
        {
            _unlocked.Add(type);
            var member = allMembers.FirstOrDefault(m => m.Type == type);
            if (member != null) member.gameObject.SetActive(true);
        }

        public bool IsUnlocked(MemberType type) => _unlocked.Contains(type);
        
        private static readonly MemberType[] ThreatPriority =
            { MemberType.Bo, MemberType.ConTrai, MemberType.Me, MemberType.ConGai };

        public FamilyMember GetPriorityTarget()
        {
            foreach (var type in ThreatPriority)
            {
                foreach (var m in ActiveMembers())
                    if (m.Type == type && !m.Health.IsDead) return m;
            }
            return null;
        }

        public FamilyMember GetNearestAlive(Vector3 fromPosition)
        {
            FamilyMember best = null;
            float bestDist = float.MaxValue;
            foreach (var m in ActiveMembers())
            {
                if (m.Health.IsDead) continue;
                float d = Vector3.Distance(fromPosition, m.transform.position);
                if (d < bestDist) { bestDist = d; best = m; }
            }
            return best;
        }

        /// <summary>Gọi mỗi frame trong Battle bởi CombatManager, kèm danh sách quái còn sống.</summary>
        public void TickAll(IReadOnlyList<EnemyUnit> currentEnemies)
        {
            foreach (var m in ActiveMembers())
            {
                var ai = m.GetComponent<FamilyAI>();
                if (ai != null) ai.Tick(currentEnemies);
            }

            if (AllDead)
            {
                if (!_allDeadFired) { _allDeadFired = true; OnAllDead?.Invoke(); }
            }
            else
            {
                _allDeadFired = false;
            }
        }

        /// <summary>Hồi đầy máu cả đội khi Rút Lui (mục 8) hoặc bắt đầu wave mới.</summary>
        public void ReviveAllFull()
        {
            _allDeadFired = false;
            foreach (var m in allMembers)
                if (m != null && m.gameObject.activeInHierarchy) m.Health.ReviveFull();
        }
    }
}
