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
        private void Awake()
        {
            // Tắt các thành viên chưa mở khóa (kể cả khi quên tắt trong scene).
            foreach (var m in allMembers)
                if (m != null && !_unlocked.Contains(m.Type))
                    m.gameObject.SetActive(false);
        }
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
        // Hàng trước chịu đòn: Bố và Con trai. Hàng sau: Mẹ và Con gái.
        private static bool IsFrontline(MemberType t) => t == MemberType.Bo || t == MemberType.ConTrai;

        private readonly List<FamilyMember> _tmp = new List<FamilyMember>();

        /// <summary>Quái chọn ngẫu nhiên giữa Bố và Con trai còn sống.
        /// Nếu cả hai gục thì mới đánh Mẹ / Con gái.</summary>
        public FamilyMember GetPriorityTarget()
        {
            _tmp.Clear();
            foreach (var m in ActiveMembers())
                if (!m.Health.IsDead && IsFrontline(m.Type)) _tmp.Add(m);

            if (_tmp.Count > 0) return _tmp[UnityEngine.Random.Range(0, _tmp.Count)];

            foreach (var m in ActiveMembers())
                if (!m.Health.IsDead) _tmp.Add(m);

            return _tmp.Count > 0 ? _tmp[UnityEngine.Random.Range(0, _tmp.Count)] : null;
        }

       
        public FamilyMember GetPriorityTarget(int seed)
        {
            _tmp.Clear();
            foreach (var m in ActiveMembers())
                if (!m.Health.IsDead && IsFrontline(m.Type)) _tmp.Add(m);
            if (_tmp.Count == 0)
                foreach (var m in ActiveMembers())
                    if (!m.Health.IsDead) _tmp.Add(m);
            if (_tmp.Count == 0) return null;
            return _tmp[Mathf.Abs(seed) % _tmp.Count];
        }

        // Đếm số quái đang đánh từng thành viên để chia đều
        private readonly Dictionary<FamilyMember, int> _attackers = new Dictionary<FamilyMember, int>();

        // Bố chịu đòn tốt hơn nên được "gánh" nhiều quái hơn (1.5 : 1)
        private static float TankWeight(MemberType t) => t == MemberType.Bo ? 1.5f : 1f;

        /// <summary>Chọn người ít bị đánh nhất (theo tỉ lệ), tính luôn quái này vào.</summary>
        public FamilyMember AcquireTarget()
        {
            _tmp.Clear();
            foreach (var m in ActiveMembers())
                if (!m.Health.IsDead && IsFrontline(m.Type)) _tmp.Add(m);
            if (_tmp.Count == 0)
                foreach (var m in ActiveMembers())
                    if (!m.Health.IsDead) _tmp.Add(m);
            if (_tmp.Count == 0) return null;

            FamilyMember best = null;
            float bestScore = float.MaxValue;
            foreach (var m in _tmp)
            {
                _attackers.TryGetValue(m, out int c);
                float score = (c + 1) / TankWeight(m.Type) + UnityEngine.Random.Range(0f, 0.2f); // nhiễu nhỏ để hoà thì chọn ngẫu nhiên
                if (score < bestScore) { bestScore = score; best = m; }
            }

            _attackers.TryGetValue(best, out int cur);
            _attackers[best] = cur + 1;
            return best;
        }

        /// <summary>Quái đổi mục tiêu hoặc chết thì trả lại 1 suất.</summary>
        public void ReleaseTarget(FamilyMember m)
        {
            if (m == null) return;
            if (_attackers.TryGetValue(m, out int c) && c > 0) _attackers[m] = c - 1;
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
