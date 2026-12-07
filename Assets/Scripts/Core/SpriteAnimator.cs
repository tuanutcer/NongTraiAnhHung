using UnityEngine;
using NongTraiAnhHung.Combat;
using NongTraiAnhHung.Family;
using NongTraiAnhHung.Enemy;

namespace NongTraiAnhHung.Visual
{
    [DisallowMultipleComponent]
    public class SpriteAnimator : MonoBehaviour
    {
        [Header("Khung hình hoạt ảnh (tự gán bằng menu Tools)")]
        [SerializeField] private Sprite[] attackFrames;
        [SerializeField] private Sprite[] healFrames;
        [SerializeField] private int hitFrame = 2;        // khung "trúng đòn" (tính từ 0)
        [SerializeField] private float frameTime = 0.12f; // thời gian mỗi khung
        [SerializeField] private Sprite idleOverride;     // ảnh đứng yên thay thế (ví dụ Goblin Archer đã lật)
        [Header("Thở khi đứng yên")]
        [SerializeField] private float breatheSpeed = 2.5f;
        [SerializeField] private float breatheAmount = 0.03f;

        [Header("Đi")]
        [SerializeField] private float walkSpeed = 12f;
        [SerializeField] private float walkSway = 6f;
        [SerializeField] private float walkHop = 0.07f;

        [Header("Hiệu ứng")]
        [SerializeField] private float hitFlashTime = 0.15f;
        [SerializeField] private float spawnPopTime = 0.3f;
        [SerializeField] private float deathTime = 0.35f;
        [SerializeField] private float attackTime = 0.2f;

        private SpriteRenderer _sr;
        private Health _health;
        private bool _isMember;
        private float _big = 1f;

        private Vector3 _baseScale;
        private Color _baseColor = Color.white;
        private Vector3 _lastPos;
        private float _lastHp;
        private float _flash, _moveBlend, _phase, _spawnT, _deadT;
        private float _attackT, _attackSign = 1f;
        private bool _dead, _ready;

        // --- phát khung hình ---
        private Sprite _idleSprite;
        private Sprite[] _seq;
        private int _seqIdx, _seqHitIdx;
        private float _seqT, _seqHold;
        private bool _hitFired;
        private System.Action _onHit;

        private void Awake()
        {
            _sr = GetComponentInChildren<SpriteRenderer>();
            _health = GetComponent<Health>();
            _isMember = GetComponent<FamilyMember>() != null;
            var eu = GetComponent<EnemyUnit>();
            if (eu != null && eu.IsBoss) _big = 1.7f;
            _phase = Random.value * 6.2831f;
        }

        private void Start()
        {
            _baseScale = transform.localScale;
            if (_sr != null)
            {
                if (idleOverride != null) _sr.sprite = idleOverride;
                _baseColor = _sr.color;
                _idleSprite = _sr.sprite;
            }
            _lastPos = transform.position;
            _lastHp = _health != null ? _health.CurrentHP : 0f;
            _spawnT = _isMember ? spawnPopTime : 0f;
            _ready = true;
        }

        // ================= API =================

        /// <summary>Ra đòn. Có khung hình thì phát hoạt ảnh và gọi onHit đúng khung trúng đòn.</summary>
        public void PlayAttack(Vector3 targetPos, System.Action onHit = null)
        {
            _attackSign = targetPos.x >= transform.position.x ? 1f : -1f;
            if (attackFrames != null && attackFrames.Length > 0 && _seq == null && _sr != null)
                StartSeq(attackFrames, hitFrame, frameTime, onHit);
            else
            {
                _attackT = attackTime;   // không có khung hình: nghiêng người như trước
                onHit?.Invoke();
            }
        }

        /// <summary>Mẹ tung phép chữa: hai tay nâng quả cầu lên cao.</summary>
        public void PlayHeal()
        {
            if (healFrames != null && healFrames.Length > 0 && _seq == null && _sr != null)
                StartSeq(healFrames, 0, 0.4f, null);
        }

        private void StartSeq(Sprite[] frames, int hitIdx, float lastHold, System.Action onHit)
        {
            _seq = frames; _seqIdx = 0; _seqT = 0f; _seqHold = lastHold;
            _seqHitIdx = Mathf.Clamp(hitIdx, 0, frames.Length - 1);
            _onHit = onHit; _hitFired = false;
            _sr.sprite = frames[0];
            TryFireHit();
        }

        private void TryFireHit()
        {
            if (_hitFired || _seq == null || _seqIdx < _seqHitIdx) return;
            _hitFired = true;
            _onHit?.Invoke();
        }

        private void EndSeq(bool fireHit)
        {
            if (fireHit && !_hitFired) { _hitFired = true; _onHit?.Invoke(); }
            _seq = null; _onHit = null;
            if (_sr != null && _idleSprite != null) _sr.sprite = _idleSprite;
        }

        // ================= Update =================

        private void Update()
        {
            if (!_ready) return;
            float dt = Time.deltaTime;

            // ---- Chết / hy sinh ----
            if (_health != null && _health.IsDead)
            {
                if (_seq != null) EndSeq(false);
                if (!_dead)
                {
                    _dead = true; _deadT = 0f;
                    CombatFX.Death(transform.position, _isMember, _big);
                }
                _deadT += dt;
                float k = Mathf.Clamp01(_deadT / deathTime);
                float endY = _isMember ? 0.55f : 0.05f;
                float endA = _isMember ? 0.5f : 0f;
                transform.localScale = Vector3.Scale(_baseScale, new Vector3(1f + 0.15f * k, Mathf.Lerp(1f, endY, k), 1f));
                transform.rotation = Quaternion.identity;
                if (_sr != null) { var c = _baseColor; c.a = Mathf.Lerp(1f, endA, k); _sr.color = c; }
                return;
            }
            if (_dead)
            {
                _dead = false; _deadT = 0f;
                if (_sr != null) _sr.color = _baseColor;
                _lastHp = _health != null ? _health.CurrentHP : 0f;
            }

            // ---- Phát khung hình ----
            if (_seq != null)
            {
                _seqT += dt;
                float dur = _seqIdx == _seq.Length - 1 ? _seqHold : frameTime;
                if (_seqT >= dur)
                {
                    _seqT = 0f; _seqIdx++;
                    if (_seqIdx >= _seq.Length) EndSeq(true);
                    else { _sr.sprite = _seq[_seqIdx]; TryFireHit(); }
                }
            }

            // ---- Chớp khi mất máu ----
            if (_health != null)
            {
                float hp = _health.CurrentHP;
                if (hp < _lastHp - 0.01f) _flash = hitFlashTime;
                _lastHp = hp;
            }
            _flash -= dt;
            if (_sr != null)
                _sr.color = _flash > 0f
                    ? Color.Lerp(_baseColor, new Color(1f, 0.35f, 0.35f, _baseColor.a), _flash / hitFlashTime)
                    : _baseColor;

            // ---- Đi hay đứng ----
            float speed = (transform.position - _lastPos).magnitude / Mathf.Max(dt, 0.0001f);
            _lastPos = transform.position;
            _moveBlend = Mathf.MoveTowards(_moveBlend, speed > 0.3f ? 1f : 0f, dt * 8f);

            float t = Time.time + _phase;
            float breathe = Mathf.Sin(t * breatheSpeed) * breatheAmount;
            float sy = 1f + breathe;
            float sx = 1f - breathe * 0.5f;

            float hop = Mathf.Abs(Mathf.Sin(t * walkSpeed)) * walkHop * _moveBlend;
            sy += hop; sx -= hop * 0.5f;
            float rotZ = Mathf.Sin(t * walkSpeed) * walkSway * _moveBlend;

            // ---- Nghiêng người khi ra đòn (chỉ dùng khi không có khung hình) ----
            if (_attackT > 0f)
            {
                float a = Mathf.Sin(Mathf.PI * (1f - _attackT / attackTime));
                sx += a * 0.22f;
                sy -= a * 0.12f;
                rotZ += -_attackSign * a * 14f;
                _attackT -= dt;
            }

            // ---- Hiện ra ----
            _spawnT += dt;
            float pop = EaseOutBack(Mathf.Clamp01(_spawnT / spawnPopTime));

            transform.localScale = Vector3.Scale(_baseScale, new Vector3(sx, sy, 1f)) * pop;
            transform.rotation = Quaternion.Euler(0f, 0f, rotZ);
        }

        private static float EaseOutBack(float x)
        {
            const float c1 = 1.70158f, c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
        }
    }
}