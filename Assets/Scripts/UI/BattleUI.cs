using UnityEngine;
using TMPro;
using UnityEngine.UI;
using NongTraiAnhHung.Area;
using NongTraiAnhHung.Combat;
using NongTraiAnhHung.Progression;
using NongTraiAnhHung.Upgrade;
using NongTraiAnhHung.Family;
using NongTraiAnhHung.Farm;

namespace NongTraiAnhHung.UI
{
    public class BattleUI : MonoBehaviour
    {
        [Header("Text")]
        [SerializeField] private TMP_Text areaWaveText;
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private TMP_Text goldText;
        [SerializeField] private TMP_Text expText;        // tùy chọn: "212 / 616 EXP"
        [SerializeField] private TMP_Text farmHpText;     // tùy chọn: "780 / 1000"

        [Header("Sliders")]
        [SerializeField] private Slider expSlider;
        [SerializeField] private Slider farmHpSlider;

        [Header("Thành viên (thứ tự: Bo, Me, ConTrai, ConGai)")]
        [SerializeField] private Slider[] memberHpSliders;
        [SerializeField] private TMP_Text[] memberStatusTexts;
        [SerializeField] private TMP_Text[] memberHpTexts;   // tùy chọn: "131/156"
        [SerializeField] private Image[] memberFillImages;   // tùy chọn: Fill của slider, để đổi màu

        [Header("Nút")]
        [SerializeField] private Button backToFarmButton;

        private static readonly Color HpGreen = new Color32(0x58, 0xC4, 0x5A, 255);
        private static readonly Color HpYellow = new Color32(0xE3, 0xC2, 0x3A, 255);
        private static readonly Color HpRed = new Color32(0xC8, 0x47, 0x3B, 255);

        private FamilyManager _family;

        public void Bind(AreaManager area, WaveManager wave, LevelManager level, EXPManager exp,
                          UpgradeManager upgrade, FarmHealth farmHealth, FamilyManager family,
                          System.Action onBackToFarm)
        {
            _family = family;

            area.OnAreaChanged += _ => RefreshAreaWave(area, wave);
            wave.OnWaveStarted += _ => RefreshAreaWave(area, wave);
            level.OnLevelChanged += _ =>
            {
                levelText.text = $"Level {level.CurrentLevel}";
                RefreshMemberVisibility();
            };
            exp.OnExpChanged += (cur, needed) => SetExp(cur, needed);
            upgrade.OnGoldChanged += g => goldText.text = g.ToString();
            farmHealth.OnFarmHPChanged += (cur, max) => SetFarmHp(cur, max);

            backToFarmButton.onClick.AddListener(() => onBackToFarm?.Invoke());

            // Giá trị ban đầu
            RefreshAreaWave(area, wave);
            levelText.text = $"Level {level.CurrentLevel}";
            goldText.text = upgrade.Gold.ToString();
            SetExp(exp.CurrentExp, EXPManager.ExpRequiredForLevel(level.CurrentLevel));
            SetFarmHp(farmHealth.CurrentFarmHP, farmHealth.MaxFarmHP);

            BindMemberHP(family);
            RefreshMemberVisibility();
        }

        private void OnEnable() => RefreshMemberVisibility();

        private void SetExp(float cur, float needed)
        {
            expSlider.value = needed > 0 ? cur / needed : 0f;
            if (expText != null) expText.text = $"{Mathf.FloorToInt(cur)} / {Mathf.FloorToInt(needed)} EXP";
        }

        private void SetFarmHp(float cur, float max)
        {
            farmHpSlider.value = max > 0 ? cur / max : 0f;
            if (farmHpText != null) farmHpText.text = $"{Mathf.CeilToInt(cur)} / {Mathf.CeilToInt(max)}";
        }

        private void BindMemberHP(FamilyManager family)
        {
            var members = family.AllMembers;
            for (int i = 0; i < members.Count && i < memberHpSliders.Length; i++)
            {
                int index = i; // tránh lỗi biến vòng lặp trong lambda
                var slider = memberHpSliders[i];
                var status = i < memberStatusTexts.Length ? memberStatusTexts[i] : null;
                var hpText = i < memberHpTexts.Length ? memberHpTexts[i] : null;
                var fill = i < memberFillImages.Length ? memberFillImages[i] : null;

                var hp = members[i].GetComponent<Health>();
                hp.OnHPChanged += (h, cur, max) =>
                {
                    float ratio = max > 0 ? cur / max : 0f;
                    slider.value = ratio;
                    if (status != null) status.text = h.IsDead ? "Đã ngã xuống" : "Còn sống";
                    if (hpText != null) hpText.text = $"{Mathf.CeilToInt(cur)}/{Mathf.CeilToInt(max)}";
                    if (fill != null) fill.color = ratio > 0.5f ? HpGreen : (ratio > 0.25f ? HpYellow : HpRed);
                };

                slider.value = 1f;
                if (status != null) status.text = "Còn sống";
            }
        }

        private const float CardGap = 20f;   // khoảng hở giữa các thẻ

        private void RefreshMemberVisibility()
        {
            if (_family == null) return;
            var members = _family.AllMembers;
            int n = Mathf.Min(members.Count, memberHpSliders.Length);

            // 1) Đếm số thẻ đang hiện và tổng bề rộng
            int shown = 0;
            float cardW = 0f, rowW = 0f;
            for (int i = 0; i < n; i++)
            {
                var card = memberHpSliders[i].transform.parent as RectTransform;
                if (card == null) continue;
                if (cardW <= 0f) cardW = card.rect.width;
                if (rowW <= 0f && card.parent is RectTransform row) rowW = row.rect.width;
                if (_family.IsUnlocked(members[i].Type)) shown++;
            }
            float total = shown * cardW + Mathf.Max(0, shown - 1) * CardGap;
            float x = (rowW - total) * 0.5f;

            // 2) Ẩn thẻ chưa mở khóa, xếp thẻ đang hiện vào giữa hàng
            for (int i = 0; i < n; i++)
            {
                bool unlocked = _family.IsUnlocked(members[i].Type);
                var card = memberHpSliders[i].transform.parent as RectTransform;
                if (card != null)
                {
                    card.gameObject.SetActive(unlocked);
                    if (unlocked)
                    {
                        var p = card.anchoredPosition;
                        card.anchoredPosition = new Vector2(x, p.y);
                        x += cardW + CardGap;
                    }
                }
                memberHpSliders[i].gameObject.SetActive(unlocked);
                if (i < memberStatusTexts.Length && memberStatusTexts[i] != null)
                    memberStatusTexts[i].gameObject.SetActive(unlocked);
                if (i < memberHpTexts.Length && memberHpTexts[i] != null)
                    memberHpTexts[i].gameObject.SetActive(unlocked);
            }
        }

        private void RefreshAreaWave(AreaManager area, WaveManager wave)
        {
            string waveLabel = wave.IsBossWave ? "BOSS" : $"Wave {wave.CurrentWave}/10";
            areaWaveText.text = $"{area.CurrentArea.areaName} - {waveLabel}";
        }
    }
}