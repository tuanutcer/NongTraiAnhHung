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
        [Header("Sliders")]
        [SerializeField] private Slider expSlider;
        [SerializeField] private Slider farmHpSlider;
        [Header("Thành viên (đúng thứ tự trong Family Manager: Bo, Me, ConTrai, ConGai)")]
        [SerializeField] private Slider[] memberHpSliders;
        [SerializeField] private TMP_Text[] memberStatusTexts;
        [Header("Nút")]
        [SerializeField] private Button backToFarmButton;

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
            exp.OnExpChanged += (cur, needed) => expSlider.value = needed > 0 ? cur / needed : 0f;
            upgrade.OnGoldChanged += g => goldText.text = $"Gold: {g}";
            farmHealth.OnFarmHPChanged += (cur, max) => farmHpSlider.value = max > 0 ? cur / max : 0f;

            backToFarmButton.onClick.AddListener(() => onBackToFarm?.Invoke());

            // Giá trị ban đầu (không phụ thuộc thứ tự Start giữa các script)
            RefreshAreaWave(area, wave);
            levelText.text = $"Level {level.CurrentLevel}";
            goldText.text = $"Gold: {upgrade.Gold}";
            expSlider.value = exp.CurrentExp / EXPManager.ExpRequiredForLevel(level.CurrentLevel);
            farmHpSlider.value = farmHealth.MaxFarmHP > 0 ? farmHealth.CurrentFarmHP / farmHealth.MaxFarmHP : 1f;

            BindMemberHP(family);
            RefreshMemberVisibility();
        }

        // BattlePanel được bật mỗi lần vào trận -> cập nhật lại ai đã mở khóa
        private void OnEnable() => RefreshMemberVisibility();

        private void BindMemberHP(FamilyManager family)
        {
            var members = family.AllMembers;
            for (int i = 0; i < members.Count && i < memberHpSliders.Length; i++)
            {
                var slider = memberHpSliders[i];
                var status = i < memberStatusTexts.Length ? memberStatusTexts[i] : null;

                // Dùng GetComponent vì thành viên chưa mở khóa đang tắt, chưa chạy Awake
                var hp = members[i].GetComponent<Health>();
                hp.OnHPChanged += (h, cur, max) =>
                {
                    slider.value = max > 0 ? cur / max : 0f;
                    if (status != null) status.text = h.IsDead ? "Đã ngã xuống" : "Còn sống";
                };

                slider.value = 1f;
                if (status != null) status.text = "Còn sống";
            }
        }

        private void RefreshMemberVisibility()
        {
            if (_family == null) return;
            var members = _family.AllMembers;
            for (int i = 0; i < members.Count && i < memberHpSliders.Length; i++)
            {
                bool unlocked = _family.IsUnlocked(members[i].Type);
                memberHpSliders[i].gameObject.SetActive(unlocked);
                if (i < memberStatusTexts.Length) memberStatusTexts[i].gameObject.SetActive(unlocked);
            }
        }

        private void RefreshAreaWave(AreaManager area, WaveManager wave)
        {
            string waveLabel = wave.IsBossWave ? "BOSS" : $"Wave {wave.CurrentWave}/10";
            areaWaveText.text = $"{area.CurrentArea.areaName} - {waveLabel}";
        }
    }
}