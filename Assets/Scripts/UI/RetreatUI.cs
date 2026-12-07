using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NongTraiAnhHung.Farm;

namespace NongTraiAnhHung.UI
{
    public class RetreatUI : MonoBehaviour
    {
        [SerializeField] private GameObject popupRoot;

        [Header("Cũ: 1 ô chữ gộp")]
        [SerializeField] private TMP_Text messageText;

        [Header("Mới (tùy chọn): tách tiêu đề và số Gold")]
        [SerializeField] private TMP_Text titleText;     // "Nông trại bị tấn công!"
        [SerializeField] private TMP_Text goldLostText;  // "-12 Gold"
        [SerializeField] private Button closeButton;     // nút "Tiếp tục"

        [SerializeField] private float autoHideSeconds = 3f;

        public void Bind(RunManager runManager)
        {
            runManager.OnRetreated += ShowRetreatMessage;
            if (closeButton != null) closeButton.onClick.AddListener(Hide);
            popupRoot.SetActive(false);
        }

        private void ShowRetreatMessage(int goldLost)
        {
            if (titleText != null) titleText.text = "Nông trại bị tấn công!\nGia đình rút lui";
            if (goldLostText != null) goldLostText.text = $"-{goldLost} Gold";
            if (messageText != null)
                messageText.text = $"Nông trại bị tấn công! Gia đình rút lui.\n-{goldLost} Gold";

            popupRoot.SetActive(true);
            CancelInvoke(nameof(Hide));
            Invoke(nameof(Hide), autoHideSeconds);
        }

        private void Hide()
        {
            CancelInvoke(nameof(Hide));
            popupRoot.SetActive(false);
        }
    }
}