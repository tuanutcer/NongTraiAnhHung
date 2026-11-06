using UnityEngine;
using TMPro;
using UnityEngine.UI;
using NongTraiAnhHung.Progression;
using NongTraiAnhHung.Upgrade;
using NongTraiAnhHung.Family;
using NongTraiAnhHung.Core;

namespace NongTraiAnhHung.UI
{
    /// <summary>
    /// Farm UI (mục 9): Level và Gold, danh sách 4 thành viên + trạng thái mở khóa,
    /// nút Ra trận. Việc nâng cấp cụ thể (chi phí, nút Nâng cấp) do UpgradeUI.cs đảm nhiệm.
    /// </summary>
    public class FarmUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text levelGoldText;
        [SerializeField] private TMP_Text[] memberNameTexts;   // 4 ô: Bố, Mẹ, Con trai, Con gái
        [SerializeField] private GameObject[] memberLockedOverlays; // hiện "??? - Mở khóa ở Level X" nếu chưa mở
        [SerializeField] private Button startBattleButton;

        public void Bind(LevelManager level, UpgradeManager upgrade, FamilyManager family, System.Action onStartBattle)
        {
            level.OnLevelChanged += _ => Refresh(level, upgrade, family);
            upgrade.OnGoldChanged += _ => Refresh(level, upgrade, family);
            startBattleButton.onClick.AddListener(() => onStartBattle?.Invoke());
            Refresh(level, upgrade, family);
        }

        private void Refresh(LevelManager level, UpgradeManager upgrade, FamilyManager family)
        {
            levelGoldText.text = $"Level {level.CurrentLevel}   |   Gold: {upgrade.Gold}";

            MemberType[] order = { MemberType.Bo, MemberType.Me, MemberType.ConTrai, MemberType.ConGai };
            for (int i = 0; i < order.Length && i < memberNameTexts.Length; i++)
            {
                bool unlocked = family.IsUnlocked(order[i]);
                memberNameTexts[i].text = unlocked ? order[i].ToString() : "???";
                if (i < memberLockedOverlays.Length && memberLockedOverlays[i] != null)
                    memberLockedOverlays[i].SetActive(!unlocked);
            }
        }
    }
}
