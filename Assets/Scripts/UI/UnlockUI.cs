using UnityEngine;
using TMPro;
using UnityEngine.UI;
using NongTraiAnhHung.Core;
using NongTraiAnhHung.Progression;

namespace NongTraiAnhHung.UI
{
    public class UnlockUI : MonoBehaviour
    {
        [SerializeField] private GameObject popupRoot; // tắt sẵn trong Inspector
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text roleText;
        [SerializeField] private Button continueButton;

        [Header("Mới (tùy chọn)")]
        [SerializeField] private TMP_Text titleText;    // "MỞ KHÓA!"
        [SerializeField] private Image portraitImage;   // hình nhân vật vừa mở khóa
        [SerializeField] private Sprite[] portraits;    // thứ tự: Bố, Mẹ, Con trai, Con gái

        private static string VietName(MemberType m)
        {
            switch (m)
            {
                case MemberType.Bo: return "Bố";
                case MemberType.Me: return "Mẹ";
                case MemberType.ConTrai: return "Con trai";
                case MemberType.ConGai: return "Con gái";
                default: return m.ToString();
            }
        }

        private static string VietRole(MemberType m)
        {
            switch (m)
            {
                case MemberType.Bo: return "Đỡ đòn, cận chiến";
                case MemberType.Me: return "Hỗ trợ, hồi máu";
                case MemberType.ConTrai: return "Sát thương cận chiến";
                case MemberType.ConGai: return "Sát thương tầm xa";
                default: return "";
            }
        }

        private static int PortraitIndex(MemberType m)
        {
            switch (m)
            {
                case MemberType.Bo: return 0;
                case MemberType.Me: return 1;
                case MemberType.ConTrai: return 2;
                case MemberType.ConGai: return 3;
                default: return -1;
            }
        }

        public void Bind(UnlockManager unlockManager)
        {
            unlockManager.OnMemberUnlocked += ShowPopup;
            continueButton.onClick.AddListener(() =>
            {
                AudioManager.Play(Sfx.Click);
                popupRoot.SetActive(false);
            });
        }

        private void ShowPopup(MemberType member)
        {
            AudioManager.Play(Sfx.Unlock);
            if (titleText != null) titleText.text = "MỞ KHÓA!";
            nameText.text = $"{VietName(member)} gia nhập đội!";
            roleText.text = VietRole(member);

            int idx = PortraitIndex(member);
            if (portraitImage != null && portraits != null && idx >= 0 && idx < portraits.Length)
                portraitImage.sprite = portraits[idx];

            popupRoot.SetActive(true);
        }
    }
}