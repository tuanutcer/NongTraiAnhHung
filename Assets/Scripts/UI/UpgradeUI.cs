using UnityEngine;
using TMPro;
using UnityEngine.UI;
using NongTraiAnhHung.Core;
using NongTraiAnhHung.Upgrade;

namespace NongTraiAnhHung.UI
{
    public class UpgradeUI : MonoBehaviour
    {
        [System.Serializable]
        public class UpgradeRow
        {
            public StatType stat;
            public TMP_Text statNameText;
            public TMP_Text levelText;
            public TMP_Text costText;
            public Button upgradeButton;
        }

        [SerializeField] private UpgradeRow[] rows;
        private UpgradeManager _upgradeManager;
        private MemberType _selectedMember;

        public void Bind(UpgradeManager upgradeManager)
        {
            _upgradeManager = upgradeManager;
            upgradeManager.OnUpgradeChanged += (m, s, lvl) => { if (m == _selectedMember) RefreshRows(); };
            upgradeManager.OnGoldChanged += _ => RefreshRows();

            foreach (var row in rows)
            {
                var captured = row; // tránh lỗi closure trong vòng lặp
                captured.upgradeButton.onClick.AddListener(() =>
                {
                    int before = _upgradeManager.GetUpgradeLevel(_selectedMember, captured.stat);
                    _upgradeManager.TryUpgrade(_selectedMember, captured.stat);
                    int after = _upgradeManager.GetUpgradeLevel(_selectedMember, captured.stat);
                    if (after > before) AudioManager.Play(Sfx.Upgrade);
                });
            }
        }

        /// <summary>Gọi khi người chơi bấm chọn 1 trong 4 thành viên ở Farm UI.</summary>
        public void SelectMember(MemberType member)
        {
            _selectedMember = member;
            RefreshRows();
        }
        public void SelectBo() => SelectMember(MemberType.Bo);
        public void SelectMe() => SelectMember(MemberType.Me);
        public void SelectConTrai() => SelectMember(MemberType.ConTrai);
        public void SelectConGai() => SelectMember(MemberType.ConGai);

        private void RefreshRows()
        {
            foreach (var row in rows)
            {
                int level = _upgradeManager.GetUpgradeLevel(_selectedMember, row.stat);
                int cost = _upgradeManager.GetUpgradeCost(_selectedMember, row.stat);
                row.statNameText.text = row.stat.ToString();
                row.levelText.text = $"Lv.{level}";
                row.costText.text = $"{cost} Gold";
                row.upgradeButton.interactable = _upgradeManager.Gold >= cost;
            }
        }
    }
}