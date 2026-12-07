using NongTraiAnhHung.Combat;
using NongTraiAnhHung.Core;
using NongTraiAnhHung.Visual;
using UnityEngine;
namespace NongTraiAnhHung.Family
{
    /// <summary>Kỹ năng Support của Mẹ (mục 3): mỗi 'interval' giây hồi máu cho
    /// thành viên còn sống có tỉ lệ máu thấp nhất.</summary>
    [RequireComponent(typeof(FamilyMember))]
    public class SupportHealer : MonoBehaviour
    {
        [SerializeField] private FamilyManager familyManager;
        [SerializeField] private float interval = 4f;        // giây giữa 2 lần hồi
        [SerializeField, Range(0f, 1f)] private float healPercent = 0.1f; // % máu tối đa

        private FamilyMember _self;
        private float _timer;

        private void Awake()
        {
            _self = GetComponent<FamilyMember>();
            if (familyManager == null)
                familyManager = FindFirstObjectByType<FamilyManager>();
        }

        private void Update()
        {
            if (!familyManager.IsUnlocked(_self.Type)) return; // chưa mở khóa thì không hồi
            if (_self.Health.IsDead) return;
            _timer += Time.deltaTime;
            if (_timer < interval) return;
            _timer = 0f;

            Health target = null;
            float lowest = 1f;
            foreach (var m in familyManager.ActiveMembers())
            {
                if (m.Health.IsDead) continue;
                float ratio = m.Health.CurrentHP / m.Health.MaxHP;
                if (ratio < lowest) { lowest = ratio; target = m.Health; }
            }

            if (target != null)
            {
                target.Heal(target.MaxHP * healPercent);
                AudioManager.Play(Sfx.Heal);
                var anim = GetComponent<SpriteAnimator>();
                if (anim != null) anim.PlayHeal();
                CombatFX.HealCast(transform.position);
                CombatFX.Heal(target.transform.position);
            }
        }
    }
}