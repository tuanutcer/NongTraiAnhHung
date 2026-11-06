using UnityEngine;
using TMPro;
using NongTraiAnhHung.Farm;

namespace NongTraiAnhHung.UI
{
    /// <summary>
    /// Thông báo Rút Lui - thay cho Game Over (mục 9): "Nông trại bị tấn công! Gia đình
    /// rút lui", cùng số Gold vừa bị trừ. Tự ẩn sau vài giây, không chặn gameplay lâu.
    /// </summary>
    public class RetreatUI : MonoBehaviour
    {
        [SerializeField] private GameObject popupRoot;
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private float autoHideSeconds = 3f;

        public void Bind(RunManager runManager)
        {
            runManager.OnRetreated += ShowRetreatMessage;
            popupRoot.SetActive(false);
        }

        private void ShowRetreatMessage(int goldLost)
        {
            messageText.text = $"Nông trại bị tấn công! Gia đình rút lui.\n-{goldLost} Gold";
            popupRoot.SetActive(true);
            CancelInvoke(nameof(Hide));
            Invoke(nameof(Hide), autoHideSeconds);
        }

        private void Hide() => popupRoot.SetActive(false);
    }
}
