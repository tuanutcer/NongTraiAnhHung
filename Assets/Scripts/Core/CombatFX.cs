using UnityEngine;
using NongTraiAnhHung.Core;
using NongTraiAnhHung.Family;
using NongTraiAnhHung.Enemy;

namespace NongTraiAnhHung.Visual
{
    /// <summary>Một mảnh hiệu ứng: co giãn, đổi màu, bay, rồi tự huỷ.</summary>
    public class FxPiece : MonoBehaviour
    {
        public float duration = 0.4f;
        public Vector3 scale0 = Vector3.one, scale1 = Vector3.one;
        public Color color0 = Color.white, color1 = new Color(1, 1, 1, 0);
        public Vector3 velocity;
        public float gravity;
        private float _t;
        private SpriteRenderer _sr;

        private void Awake() { _sr = GetComponent<SpriteRenderer>(); }

        private void Update()
        {
            _t += Time.deltaTime;
            float k = Mathf.Clamp01(_t / duration);
            velocity.y -= gravity * Time.deltaTime;
            transform.position += velocity * Time.deltaTime;
            transform.localScale = Vector3.Lerp(scale0, scale1, k);
            if (_sr != null) _sr.color = Color.Lerp(color0, color1, k);
            if (_t >= duration) Destroy(gameObject);
        }
    }

    /// <summary>Đạn / mũi tên bay từ người đánh tới mục tiêu (chỉ là hình ảnh).</summary>
    public class FxProjectile : MonoBehaviour
    {
        public Vector3 from, to;
        public float duration = 0.15f;
        public float arc = 0.25f;
        public Color trail = Color.white;
        public System.Action onHit;
        private float _t, _trailT;

        private void Update()
        {
            _t += Time.deltaTime;
            float k = Mathf.Clamp01(_t / duration);
            Vector3 p = Vector3.Lerp(from, to, k);
            p.y += Mathf.Sin(k * Mathf.PI) * arc;
            transform.position = p;

            _trailT += Time.deltaTime;
            if (_trailT > 0.025f) { _trailT = 0f; CombatFX.Trail(p, trail, transform.localScale.y); }

            if (k >= 1f) { onHit?.Invoke(); Destroy(gameObject); }
        }
    }
    /// <summary>Vũ khí vung gắn vào tay nhân vật: giơ lên, dồn lực, đập xuống, rồi mờ dần.</summary>
    public class FxWeapon : MonoBehaviour
    {
        public Transform owner;
        public Vector3 handOffset;
        public float sign = 1f;
        public float duration = 0.3f, startAngle = 70f, endAngle = -110f;
        public System.Action onHit;
        private float _t;
        private bool _hit;
        private SpriteRenderer _sr;

        private void Awake() { _sr = GetComponent<SpriteRenderer>(); }

        private void Update()
        {
            if (owner == null) { Destroy(gameObject); return; }
            _t += Time.deltaTime;
            float k = Mathf.Clamp01(_t / duration);

            float ang;
            if (k < 0.35f)            // giơ lên, dồn lực
            {
                float u = k / 0.35f;
                ang = Mathf.Lerp(startAngle, startAngle + 25f, 1f - (1f - u) * (1f - u));
            }
            else if (k < 0.7f)        // đập xuống (nhanh dần)
            {
                float u = (k - 0.35f) / 0.35f;
                ang = Mathf.Lerp(startAngle + 25f, endAngle, u * u);
            }
            else ang = endAngle;      // giữ tư thế rồi mờ

            if (!_hit && k >= 0.7f) { _hit = true; onHit?.Invoke(); }

            transform.position = owner.position + new Vector3(handOffset.x * sign, handOffset.y, 0f);
            transform.rotation = Quaternion.Euler(0f, 0f, ang * sign);

            var c = _sr.color;
            c.a = k > 0.8f ? 1f - (k - 0.8f) / 0.2f : 1f;
            _sr.color = c;

            if (_t >= duration) Destroy(gameObject);
        }
    }
    public static class CombatFX
    {
        private const int N = 32;
        private static Sprite _circle, _ring, _plus, _crescent, _square;

        // ---------- Sprite tạo bằng code ----------
        private static float Dist(float u, float v, float cx, float cy)
            => Mathf.Sqrt((u - cx) * (u - cx) + (v - cy) * (v - cy));

        private static Sprite Make(System.Func<float, float, float> f)
        {
            var tex = new Texture2D(N, N, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            var px = new Color[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                    px[y * N + x] = new Color(1, 1, 1, Mathf.Clamp01(f((x + 0.5f) / N, (y + 0.5f) / N)));
            tex.SetPixels(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f), N);
        }

        private static Sprite Circle => _circle != null ? _circle
            : (_circle = Make((u, v) => (0.5f - Dist(u, v, .5f, .5f)) * N * 0.6f));

        private static Sprite Ring => _ring != null ? _ring
            : (_ring = Make((u, v) =>
            {
                float d = Dist(u, v, .5f, .5f), k = N * 0.6f;
                return Mathf.Clamp01((0.5f - d) * k) * Mathf.Clamp01((d - 0.34f) * k);
            }));

        private static Sprite Plus => _plus != null ? _plus
            : (_plus = Make((u, v) =>
            {
                bool h = Mathf.Abs(v - .5f) < .13f && u > .08f && u < .92f;
                bool w = Mathf.Abs(u - .5f) < .13f && v > .08f && v < .92f;
                return (h || w) ? 1f : 0f;
            }));

        // Lưỡi liềm: phình về phía +X
        private static Sprite Crescent => _crescent != null ? _crescent
            : (_crescent = Make((u, v) =>
            {
                float k = N * 0.6f;
                float a1 = Mathf.Clamp01((0.5f - Dist(u, v, .5f, .5f)) * k);
                float a2 = Mathf.Clamp01((0.5f - Dist(u, v, .26f, .5f)) * k);
                return a1 * (1f - a2);
            }));

        private static Sprite Square => _square != null ? _square : (_square = Make((u, v) => 1f));

        // ---------- Tiện ích ----------
        private static Color A(Color c, float a) { c.a = a; return c; }
        private static Vector3 V(float s) => new Vector3(s, s, 1f);
        private static float Rnd(float a, float b) => UnityEngine.Random.Range(a, b);

        private static FxPiece Spawn(Sprite s, Vector3 pos, Color c0, Color c1, Vector3 s0, Vector3 s1,
                                     float dur, float rotZ = 0f, int order = 60)
        {
            var go = new GameObject("FX");
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(0, 0, rotZ);
            go.transform.localScale = s0;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = s; sr.color = c0; sr.sortingOrder = order;
            var p = go.AddComponent<FxPiece>();
            p.duration = dur; p.scale0 = s0; p.scale1 = s1; p.color0 = c0; p.color1 = c1;
            return p;
        }

        private static Vector3 Dir(Vector3 from, Vector3 to)
        {
            Vector3 d = to - from; d.z = 0f;
            return d.sqrMagnitude < 0.0001f ? Vector3.right : d.normalized;
        }

        private static float Angle(Vector3 d) => Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;

        public static void Trail(Vector3 p, Color c, float size)
            => Spawn(Circle, p, A(c, 0.6f), A(c, 0f), V(Mathf.Max(0.05f, size * 0.8f)), V(0.02f), 0.2f);
        // ---------- Vũ khí vẽ bằng code ----------
        private const int WP = 64;
        private static Sprite _hammer, _sickle;

        private static Sprite MakeWeapon(System.Func<float, float, int> shape)
        {
            var tex = new Texture2D(WP, WP, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            var s = new int[WP, WP];
            for (int y = 0; y < WP; y++)
                for (int x = 0; x < WP; x++)
                    s[x, y] = shape((x + 0.5f) / WP, (y + 0.5f) / WP);

            int S(int x, int y) => (x < 0 || y < 0 || x >= WP || y >= WP) ? 0 : s[x, y];

            Color wood = new Color(0.62f, 0.40f, 0.20f);
            Color metal = new Color(0.72f, 0.75f, 0.80f);
            Color light = new Color(0.90f, 0.92f, 0.96f);
            Color line = new Color(0.20f, 0.14f, 0.10f);

            var px = new Color[WP * WP];
            for (int y = 0; y < WP; y++)
                for (int x = 0; x < WP; x++)
                {
                    int v = s[x, y];
                    if (v == 0) { px[y * WP + x] = Color.clear; continue; }
                    bool edge = S(x - 1, y) == 0 || S(x + 1, y) == 0 || S(x, y - 1) == 0 || S(x, y + 1) == 0;
                    px[y * WP + x] = edge ? line : (v == 1 ? wood : (v == 2 ? metal : light));
                }

            tex.SetPixels(px);
            tex.Apply();
            // Tâm xoay nằm ở chân cán (chỗ cầm tay)
            return Sprite.Create(tex, new Rect(0, 0, WP, WP), new Vector2(0.5f, 0.06f), WP);
        }

        private static Sprite Hammer => _hammer != null ? _hammer
            : (_hammer = MakeWeapon((u, v) =>
            {
                if (u > .18f && u < .82f && v > .58f && v < .9f) return v > .8f ? 3 : 2; // đầu búa
                if (Mathf.Abs(u - .5f) < .05f && v > .03f && v < .7f) return 1;          // cán
                return 0;
            }));

        private static Sprite Sickle => _sickle != null ? _sickle
            : (_sickle = MakeWeapon((u, v) =>
            {
                if (Dist(u, v, .58f, .6f) < .32f && Dist(u, v, .5f, .47f) > .28f && u > .40f && v > .5f)
                    return v > .8f ? 3 : 2;                                               // lưỡi liềm
                if (Mathf.Abs(u - .5f) < .045f && v > .03f && v < .74f) return 1;        // cán
                return 0;
            }));

        private static void Swing(Transform owner, Vector3 targetPos, Sprite spr, float size,
                                  float dur, float a0, float a1, System.Action onHit)
        {
            float sign = targetPos.x >= owner.position.x ? 1f : -1f;
            var go = new GameObject("FXWeapon");
            go.transform.localScale = new Vector3(sign * size, size, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = spr; sr.sortingOrder = 62;
            var w = go.AddComponent<FxWeapon>();
            w.owner = owner;
            w.handOffset = new Vector3(0.25f, 0.05f, 0f);
            w.sign = sign; w.duration = dur; w.startAngle = a0; w.endAngle = a1; w.onHit = onHit;
        }

        // ---------- Hiệu ứng cơ bản ----------
        private static void Slash(Vector3 target, Vector3 dir, Color c, float size)
        {
            Spawn(Crescent, target - dir * 0.15f * size, c, A(c, 0f),
                  new Vector3(0.5f * size, 0.8f * size, 1f), new Vector3(1.2f * size, 1.4f * size, 1f),
                  0.18f, Angle(dir));
        }

        private static void Claw(Vector3 target, Vector3 dir, Color c, float size)
        {
            Vector3 perp = new Vector3(-dir.y, dir.x, 0f);
            for (int i = -1; i <= 1; i++)
                Spawn(Square, target + perp * i * 0.22f * size, c, A(c, 0f),
                      new Vector3(0.1f, 0.06f, 1f), new Vector3(0.9f * size, 0.07f, 1f),
                      0.22f, Angle(dir) + 55f);
        }

        private static void Impact(Vector3 pos, Color c, int count, float speed, float size)
        {
            for (int i = 0; i < count; i++)
            {
                float ang = Rnd(0f, Mathf.PI * 2f);
                var p = Spawn(Circle, pos, c, A(c, 0f), V(size * Rnd(0.6f, 1f)), V(0.02f), 0.3f);
                p.velocity = new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f) * Rnd(speed * 0.5f, speed);
                p.gravity = 4f;
            }
        }

        private static void Flame(Vector3 pos, Color c, float big, int count = 7)
        {
            Color end = A(new Color(1f, 0.2f, 0.1f), 0f);
            for (int i = 0; i < count; i++)
            {
                var p = Spawn(Circle, pos + new Vector3(Rnd(-0.2f, 0.2f), Rnd(-0.1f, 0.1f), 0f),
                              c, end, V(0.22f * big), V(0.05f), Rnd(0.35f, 0.6f));
                p.velocity = new Vector3(Rnd(-0.6f, 0.6f), Rnd(0.8f, 1.8f), 0f);
            }
        }

        private static void Projectile(Vector3 from, Vector3 to, Color c, Vector3 size, float dur, System.Action onHit)
        {
            var go = new GameObject("FXProj");
            go.transform.position = from;
            go.transform.rotation = Quaternion.Euler(0, 0, Angle(Dir(from, to)));
            go.transform.localScale = size;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = Circle; sr.color = c; sr.sortingOrder = 61;
            var fp = go.AddComponent<FxProjectile>();
            fp.from = from; fp.to = to; fp.duration = dur; fp.trail = c; fp.onHit = onHit;
        }

        // ---------- Thành viên ra đòn ----------
        public static void MemberAttack(FamilyMember m, Vector3 targetPos)
        {
            Vector3 from = m.transform.position;
            Vector3 dir = Dir(from, targetPos);
            var anim = m.GetComponent<SpriteAnimator>();
            System.Action fx = null;

            switch (m.Type)
            {
                case MemberType.Bo:
                    {
                        Color c = new Color(1f, 0.85f, 0.4f);
                        fx = () =>
                        {
                            Slash(targetPos, dir, c, 1.3f);
                            Impact(targetPos, c, 8, 4f, 0.15f);
                            Spawn(Ring, targetPos + Vector3.down * 0.35f, A(c, 0.9f), A(c, 0f),
                                  new Vector3(0.3f, 0.12f, 1f), new Vector3(1.5f, 0.6f, 1f), 0.3f);
                        };
                        break;
                    }
                case MemberType.ConTrai:
                    {
                        Color c = new Color(0.85f, 1f, 0.85f);
                        fx = () =>
                        {
                            Slash(targetPos, dir, c, 1.1f);
                            Impact(targetPos, new Color(0.6f, 1f, 0.6f), 5, 3.5f, 0.1f);
                        };
                        break;
                    }
                case MemberType.Me:
                    {
                        Color c = new Color(0.6f, 1f, 0.6f);
                        fx = () => Projectile(from + dir * 0.5f + Vector3.up * 0.1f, targetPos, c, V(0.24f), 0.14f,
                                              () => Impact(targetPos, c, 5, 3f, 0.12f));
                        break;
                    }
                default: // Con gái - ná cao su
                    {
                        Color c = new Color(0.85f, 0.7f, 0.45f);
                        fx = () => Projectile(from + dir * 0.7f + Vector3.up * 0.1f, targetPos, c, V(0.17f), 0.12f,
                                              () => Impact(targetPos, c, 5, 3f, 0.11f));
                        break;
                    }
            }

            if (anim != null) anim.PlayAttack(targetPos, fx);
            else fx?.Invoke();
        }


        // ---------- Quái ra đòn (mỗi loại một kiểu) ----------
        public static void EnemyAttack(EnemyUnit e, Vector3 targetPos)
        {
            var anim = e.GetComponent<SpriteAnimator>();
            if (anim != null) anim.PlayAttack(targetPos, () => { if (e != null) EnemyFx(e, targetPos); });
            else EnemyFx(e, targetPos);
        }

        private static void EnemyFx(EnemyUnit e, Vector3 targetPos)
        {
            Vector3 from = e.transform.position;
            Vector3 dir = Dir(from, targetPos);
            float big = e.IsBoss ? 1.7f : 1f;
            string n = (e.EnemyName + " " + e.name).ToLowerInvariant();

            if (n.Contains("archer"))
            {
                Color c = new Color(0.9f, 0.75f, 0.4f);
                Projectile(from, targetPos, c, new Vector3(0.45f * big, 0.1f * big, 1f), 0.16f,
                           () => Impact(targetPos, c, 4, 2.5f, 0.1f));
            }
            else if (n.Contains("fire") || n.Contains("lava"))
            {
                Color c = new Color(1f, 0.6f, 0.15f);
                Flame(targetPos, c, big);
                Slash(targetPos, dir, c, 0.9f * big);
            }
            else if (n.Contains("demon"))
            {
                Color c = new Color(1f, 0.35f, 0.5f);
                Flame(targetPos, c, big, 9);
                Slash(targetPos, dir, new Color(0.7f, 0.3f, 0.9f), 1.1f * big);
            }
            else if (n.Contains("dark"))
            {
                Color c = new Color(0.55f, 0.35f, 0.85f);
                Slash(targetPos, dir, c, 1.3f * big);
                Impact(targetPos, c, 6, 3.5f, 0.14f * big);
            }
            else if (n.Contains("wolf"))
            {
                Claw(targetPos, dir, new Color(0.95f, 0.95f, 1f), 1.0f * big);
            }
            else if (n.Contains("slime"))
            {
                Color c = new Color(0.45f, 0.9f, 0.4f);
                Impact(targetPos, c, 9, 3.2f, 0.2f * big);
            }
            else if (n.Contains("skeleton"))
            {
                Color c = new Color(0.95f, 0.95f, 0.85f);
                Slash(targetPos, dir, c, 1.1f * big);
                Impact(targetPos, c, 4, 3f, 0.1f * big);
            }
            else if (n.Contains("orc"))
            {
                Color c = new Color(0.9f, 0.3f, 0.25f);
                Slash(targetPos, dir, c, 1.3f * big);
                Impact(targetPos, c, 6, 3.5f, 0.14f * big);
            }
            else if (n.Contains("bat"))
            {
                Slash(targetPos, dir, new Color(0.75f, 0.45f, 0.95f), 0.8f * big);
            }
            else if (n.Contains("goblin"))
            {
                Color c = new Color(0.65f, 0.85f, 0.35f);
                Slash(targetPos, dir, c, 1.0f * big);
                Impact(targetPos, c, 4, 3f, 0.1f * big);
            }
            else
            {
                Slash(targetPos, dir, Color.white, 1.0f * big);
            }
        }

        // ---------- Mẹ chữa ----------
        public static void Heal(Vector3 pos)
        {
            Color g = new Color(0.4f, 1f, 0.5f, 0.9f);
            Spawn(Ring, pos + Vector3.down * 0.5f, g, A(g, 0f), new Vector3(0.3f, 0.12f, 1f), new Vector3(1.6f, 0.6f, 1f), 0.5f);
            Spawn(Circle, pos, A(g, 0.4f), A(g, 0f), V(0.5f), V(1.3f), 0.4f);
            for (int i = -1; i <= 1; i++)
            {
                var p = Spawn(Plus, pos + new Vector3(i * 0.3f, -0.2f + Rnd(0f, 0.2f), 0f), g, A(g, 0f), V(0.28f), V(0.28f), 0.8f);
                p.velocity = new Vector3(0f, Rnd(1f, 1.5f), 0f);
            }
        }

        public static void HealCast(Vector3 pos)
        {
            Color c = new Color(1f, 0.85f, 0.95f, 0.9f);
            Spawn(Ring, pos, c, A(c, 0f), V(0.3f), V(1.1f), 0.35f);
        }

        // ---------- Chết / hy sinh ----------
        public static void Death(Vector3 pos, bool member, float big)
        {
            if (member)
            {
                Color c = new Color(0.75f, 0.92f, 1f, 1f);
                var orb = Spawn(Circle, pos, c, A(c, 0f), V(0.45f), V(0.15f), 1.0f);
                orb.velocity = new Vector3(0f, 1.3f, 0f);
                for (int i = 0; i < 6; i++)
                {
                    var p = Spawn(Circle, pos + new Vector3(Rnd(-0.35f, 0.35f), Rnd(-0.3f, 0.2f), 0f),
                                  c, A(c, 0f), V(0.15f), V(0.03f), Rnd(0.7f, 1.1f));
                    p.velocity = new Vector3(Rnd(-0.3f, 0.3f), Rnd(0.6f, 1.4f), 0f);
                }
                Spawn(Ring, pos + Vector3.down * 0.4f, A(c, 0.9f), A(c, 0f),
                      new Vector3(0.4f, 0.16f, 1f), new Vector3(2.0f, 0.8f, 1f), 0.6f);
                Color gold = new Color(1f, 0.95f, 0.6f, 1f);
                var halo = Spawn(Ring, pos + Vector3.up * 0.8f, gold, A(gold, 0f),
                                 new Vector3(0.5f, 0.18f, 1f), new Vector3(0.5f, 0.18f, 1f), 1.2f);
                halo.velocity = new Vector3(0f, 0.5f, 0f);
            }
            else
            {
                Color smoke = new Color(0.9f, 0.9f, 0.9f, 0.85f);
                int n = big > 1.2f ? 12 : 6;
                for (int i = 0; i < n; i++)
                {
                    var p = Spawn(Circle, pos + new Vector3(Rnd(-0.25f, 0.25f) * big, Rnd(-0.2f, 0.2f) * big, 0f),
                                  smoke, A(smoke, 0f), V(0.2f * big), V(0.75f * big), 0.45f);
                    p.velocity = new Vector3(Rnd(-0.5f, 0.5f), Rnd(0.2f, 0.8f), 0f);
                }
                Impact(pos, new Color(1f, 0.85f, 0.3f), n, 3.5f, 0.12f * big);
            }
        }
    }
}