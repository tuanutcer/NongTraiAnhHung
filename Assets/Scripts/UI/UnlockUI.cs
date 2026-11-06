using UnityEngine;
using TMPro;
using UnityEngine.UI;
using NongTraiAnhHung.Core;
using NongTraiAnhHung.Progression;

namespace NongTraiAnhHung.UI
{
    /// <summary>
    /// Unlock Popup (mục 9): "Hiển thị thông báo MỞ KHÓA khi đạt Level 5, 10 hoặc 15,
    /// kèm tên thành viên, vai trò và nút Tiếp tục."
    /// </summary>
    public class UnlockUI : MonoBehaviour
    {
        [SerializeField] private GameObject popupRoot; // tắt sẵn trong Inspector
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text roleText;
        [SerializeField] private Button continueButton;

        private static readonly System.Collections.Generic.Dictionary<MemberType, string> Roles = new()
        {
            { MemberType.Bo, "Tank / Melee" },
            { MemberType.Me, "Support" },
            { MemberType.ConTrai, "Melee DPS" },
            { MemberType.ConGai, "Ranged DPS" },
        };

        public void Bind(UnlockManager unlockManager)
        {
            unlockManager.OnMemberUnlocked += ShowPopup;
            continueButton.onClick.AddListener(() => popupRoot.SetActive(false));
            popupRoot.SetActive(false);
        }

        private void ShowPopup(MemberType member)
        {
            nameText.text = $"MỞ KHÓA: {member}";
            roleText.text = Roles.TryGetValue(member, out var r) ? r : "";
            popupRoot.SetActive(true);
        }
    }
}
