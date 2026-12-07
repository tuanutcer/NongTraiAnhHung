using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using NongTraiAnhHung.Area;
using NongTraiAnhHung.Enemy;
using NongTraiAnhHung.Upgrade;
using NongTraiAnhHung.Core;
namespace NongTraiAnhHung.Combat
{
    /// <summary>Chiêu đặc biệt: xe tải lúa mì lao qua màn hình. Quái thường chết, boss mất 100–200 HP.</summary>
    public class SpecialSkill : MonoBehaviour
    {
        [Header("Chi phí / hồi chiêu")]
        public int baseCost = 100;            // tiền = baseCost × số khu vực
        public float cooldown = 60f;

        [Header("Xe tải")]
        public float truckScale = 1.5f;         // to nhỏ của xe, chỉnh ở đây
        public float truckSpeed = 16f;        // đơn vị/giây
        public float frameTime = 0.07f;       // tốc độ xoay bánh

        [Header("Sát thương boss (theo % máu tối đa)")]
        [Range(0f, 1f)] public float bossDamagePercentMin = 0.08f;   // 8%
        [Range(0f, 1f)] public float bossDamagePercentMax = 0.12f;   // 12%

        private UpgradeManager _upgrade;
        private AreaManager _area;
        private Sprite[] _frames;
        private Button _button;
        private TMP_Text _label;
        private float _readyAt;
        private bool _running;
        private GameObject _truck;
        private SpriteRenderer _truckSr;
        private float _halfW, _endX, _rightEdge, _animT;
        private readonly HashSet<EnemyUnit> _hit = new HashSet<EnemyUnit>();

        private int Cost => baseCost * Mathf.Max(1, _area.CurrentAreaNumber);

        public static SpecialSkill Create(Transform parent, UpgradeManager up, AreaManager area,
                                  Sprite[] frames, TMP_FontAsset font)
        {
            var go = new GameObject("SpecialSkillButton", typeof(RectTransform), typeof(CanvasRenderer),
                                    typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(1, 0);
            rt.pivot = new Vector2(1, 0);
            rt.anchoredPosition = new Vector2(-36, 36);
            rt.sizeDelta = new Vector2(300, 130);

            var img = go.GetComponent<Image>();
            img.color = new Color32(0x4C, 0x9A, 0x3F, 255);

            var lgo = new GameObject("Label", typeof(RectTransform));
            lgo.transform.SetParent(go.transform, false);
            var lrt = (RectTransform)lgo.transform;
            lrt.anchorMin = Vector2.zero; lrt.anchorMax = Vector2.one;
            lrt.offsetMin = new Vector2(8, 8); lrt.offsetMax = new Vector2(-8, -8);
            var t = lgo.AddComponent<TextMeshProUGUI>();
            if (font != null) t.font = font;
            t.alignment = TextAlignmentOptions.Center;
            t.color = Color.white;
            t.fontStyle = FontStyles.Bold;
            t.enableAutoSizing = true; t.fontSizeMin = 18; t.fontSizeMax = 34;
            t.raycastTarget = false;

            var s = go.AddComponent<SpecialSkill>();
            s._upgrade = up; s._area = area; s._frames = frames; s._label = t;
            s._button = go.GetComponent<Button>();
            s._button.targetGraphic = img;
            s._button.onClick.AddListener(s.OnClick);

            // ===== Sao chép kiểu từ nút "Về nông trại" cho đồng bộ =====
            var src = FindStyleSource(parent, go);
            if (src != null)
            {
                var si = src.GetComponent<Image>();
                if (si != null)
                {
                    img.sprite = si.sprite; img.type = si.type; img.color = si.color;
                    img.pixelsPerUnitMultiplier = si.pixelsPerUnitMultiplier;
                }
                var sh = src.GetComponent<Shadow>();          // Shadow hoặc Outline
                if (sh != null)
                {
                    var d = (Shadow)go.AddComponent(sh.GetType());
                    d.effectColor = sh.effectColor; d.effectDistance = sh.effectDistance;
                    d.useGraphicAlpha = sh.useGraphicAlpha;
                }
                s._button.transition = src.transition;
                s._button.colors = src.colors;

                var srt = (RectTransform)src.transform;
                rt.sizeDelta = srt.sizeDelta;
                if (srt.anchorMin == srt.anchorMax)           // nút gốc neo cố định: đặt đối xứng bên phải
                {
                    rt.anchorMin = rt.anchorMax = new Vector2(1f, srt.anchorMin.y);
                    rt.pivot = new Vector2(1f, srt.pivot.y);
                    rt.anchoredPosition = new Vector2(-Mathf.Abs(srt.anchoredPosition.x), srt.anchoredPosition.y);
                }

                var sl = src.GetComponentInChildren<TMP_Text>(true);
                if (sl != null)
                {
                    t.font = sl.font; t.fontSharedMaterial = sl.fontSharedMaterial;
                    t.fontStyle = sl.fontStyle; t.color = sl.color; t.alignment = sl.alignment;
                    t.lineSpacing = sl.lineSpacing;
                    t.enableAutoSizing = false; t.fontSize = sl.fontSize;
                    var slr = sl.rectTransform;
                    lrt.offsetMin = slr.offsetMin; lrt.offsetMax = slr.offsetMax;
                }
            }
            else
            {
                var ol = go.AddComponent<Outline>();           // dự phòng nếu không tìm thấy nút gốc
                ol.effectColor = new Color32(0x2B, 0x1B, 0x10, 255);
                ol.effectDistance = new Vector2(4, -4);
            }
            return s;
        }

        private static Button FindStyleSource(Transform parent, GameObject self)
        {
            foreach (var b in parent.GetComponentsInChildren<Button>(true))
            {
                if (b.gameObject == self) continue;
                var tx = b.GetComponentInChildren<TMP_Text>(true);
                string txt = tx != null ? tx.text.ToUpperInvariant() : "";
                string nm = b.name.ToLowerInvariant();
                if (txt.Contains("NÔNG TRẠI") || nm.Contains("back") || nm.Contains("retreat")) return b;
            }
            return null;
        }

        private void OnEnable() { _readyAt = 0f; }      // mỗi lần vào trận là sẵn sàng
        private void OnDisable() { StopTruck(); }

        private void Update()
        {
            if (_area == null || _upgrade == null) return;
            float left = _readyAt - Time.time;
            if (left > 0f)
            {
                _label.text = $"XE TẢI LÚA MÌ\nHồi {Mathf.CeilToInt(left)}s";
                _button.interactable = false;
            }
            else
            {
                _label.text = $"XE TẢI LÚA MÌ\n-{Cost} Gold";
                _button.interactable = !_running && _upgrade.Gold >= Cost;
            }
            if (_running) MoveTruck();
        }

        private void OnClick()
        {
            if (_running || Time.time < _readyAt) return;
            if (_upgrade.Gold < Cost) return;
            if (_frames == null || _frames.Length == 0 || _frames[0] == null)
            {
                Debug.LogWarning("SpecialSkill: chưa gán hình xe tải (Tools/Nạp xe tải chiêu đặc biệt).");
                return;
            }
            _upgrade.SpendGoldDirect(Cost);
            AudioManager.Play(Sfx.AreaClear);   // tiếng khi xe tải xuất phát
            _readyAt = Time.time + cooldown;
            StartTruck();
        }

        private void StartTruck()
        {
            var cam = Camera.main;
            if (cam == null) return;
            float z = Mathf.Abs(cam.transform.position.z);
            float left = cam.ViewportToWorldPoint(new Vector3(0f, 0.5f, z)).x;
            _rightEdge = cam.ViewportToWorldPoint(new Vector3(1f, 0.5f, z)).x;

            _truck = new GameObject("SpecialTruck");
            _truckSr = _truck.AddComponent<SpriteRenderer>();
            _truckSr.sprite = _frames[0];
            _truckSr.sortingOrder = 100;
            _truck.transform.localScale = Vector3.one * truckScale;
            _halfW = _truckSr.bounds.size.x * 0.5f;

            // đặt bánh xe ngang chân nhân vật Bố (không tìm thấy thì ngang 30% chiều cao màn hình)
            float groundY = cam.ViewportToWorldPoint(new Vector3(0.5f, 0.3f, z)).y;
            var bo = GameObject.Find("Bo");
            if (bo != null)
            {
                var bsr = bo.GetComponentInChildren<SpriteRenderer>();
                if (bsr != null) groundY = bsr.bounds.min.y;
            }
            _truck.transform.position = new Vector3(left - _halfW, 0f, 0f);
            float dy = groundY - _truckSr.bounds.min.y;
            _truck.transform.position += new Vector3(0f, dy, 0f);

            _endX = _rightEdge + _halfW;
            _hit.Clear(); _animT = 0f; _running = true;
        }

        private void MoveTruck()
        {
            if (_truck == null) { _running = false; return; }
            _truck.transform.position += Vector3.right * (truckSpeed * Time.deltaTime);

            _animT += Time.deltaTime;
            if (_frames.Length > 1)
                _truckSr.sprite = _frames[(int)(_animT / frameTime) % _frames.Length];

            float front = _truck.transform.position.x + _halfW * 0.8f;
            foreach (var e in Object.FindObjectsByType<EnemyUnit>(FindObjectsInactive.Exclude))
            {
                if (e == null || _hit.Contains(e)) continue;
                float ex = e.transform.position.x;
                if (ex > front || ex > _rightEdge + 0.5f) continue;     // chưa tới hoặc ngoài màn hình
                var hp = e.GetComponent<Health>();
                if (hp == null || hp.IsDead) continue;
                _hit.Add(e);
                float dmg = e.IsBoss
                ? hp.MaxHP * Random.Range(bossDamagePercentMin, bossDamagePercentMax)
                : hp.MaxHP;
                hp.TakeDamage(dmg);
                AudioManager.Play(Sfx.FarmHit);
            }

            if (_truck.transform.position.x >= _endX) StopTruck();
        }

        private void StopTruck()
        {
            _running = false;
            if (_truck != null) Destroy(_truck);
            _truck = null;
        }
    }
}