using UnityEngine;
using TMPro;
using UnityEngine.UI;
using NongTraiAnhHung.Progression;
using NongTraiAnhHung.Upgrade;
using NongTraiAnhHung.Family;
using NongTraiAnhHung.Core;

namespace NongTraiAnhHung.UI
{
    public class FarmUI : MonoBehaviour
    {
        [Header("Cũ (giữ nếu muốn dùng 1 dòng chữ)")]
        [SerializeField] private TMP_Text levelGoldText;

        [Header("Mới (tùy chọn, theo thiết kế)")]
        [SerializeField] private TMP_Text levelText;   // "Level 12"
        [SerializeField] private TMP_Text goldText;    // "150"

        [Header("Thành viên")]
        [SerializeField] private TMP_Text[] memberNameTexts;        // 4 ô: Bố, Mẹ, Con trai, Con gái
        [SerializeField] private GameObject[] memberLockedOverlays; // overlay "Mở khóa ở Level X"
        [SerializeField] private GameObject[] memberPortraits;      // hình nhân vật, tắt khi chưa mở khóa (tùy chọn)

        [SerializeField] private Button startBattleButton;

        private static readonly string[] DisplayNames = { "Bố", "Mẹ", "Con trai", "Con gái" };

        public void Bind(LevelManager level, UpgradeManager upgrade, FamilyManager family, System.Action onStartBattle)
        {
            level.OnLevelChanged += _ => Refresh(level, upgrade, family);
            upgrade.OnGoldChanged += _ => Refresh(level, upgrade, family);
            startBattleButton.onClick.AddListener(() => onStartBattle?.Invoke());
            Refresh(level, upgrade, family);
        }

        private void Refresh(LevelManager level, UpgradeManager upgrade, FamilyManager family)
        {
            if (levelGoldText != null) levelGoldText.text = $"Level {level.CurrentLevel}   |   Gold: {upgrade.Gold}";
            if (levelText != null) levelText.text = $"Level {level.CurrentLevel}";
            if (goldText != null) goldText.text = upgrade.Gold.ToString();

            MemberType[] order = { MemberType.Bo, MemberType.Me, MemberType.ConTrai, MemberType.ConGai };
            for (int i = 0; i < order.Length; i++)
            {
                bool unlocked = family.IsUnlocked(order[i]);
                if (i < memberNameTexts.Length && memberNameTexts[i] != null)
                    memberNameTexts[i].text = unlocked ? DisplayNames[i] : "???";
                if (i < memberLockedOverlays.Length && memberLockedOverlays[i] != null)
                {
                    var ov = memberLockedOverlays[i];
                    ov.SetActive(!unlocked);
                    if (!unlocked)
                    {
                        ov.transform.SetAsLastSibling();                 // vẽ đè lên chữ "Nhấn để nâng cấp"
                        foreach (var img in ov.GetComponentsInChildren<Image>(true))
                        {
                            var c = img.color; c.a = 1f; img.color = c;  // che kín, không còn mờ
                        }
                    }
                }
                if (i < memberPortraits.Length && memberPortraits[i] != null)
                    memberPortraits[i].SetActive(unlocked);
            }
        }
    }
}