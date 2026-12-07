using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NongTraiAnhHung.Area;

namespace NongTraiAnhHung.UI
{
    public class AreaSelectorUI : MonoBehaviour
    {
        [SerializeField] private AreaManager areaManager;
        [SerializeField] private TMP_Text areaText;
        [SerializeField] private Button prevButton;
        [SerializeField] private Button nextButton;

        private void Start()
        {
            prevButton.onClick.AddListener(() => areaManager.SelectPrevious());
            nextButton.onClick.AddListener(() => areaManager.SelectNext());
            areaManager.OnAreaChanged += _ => Refresh();
            areaManager.OnNewAreaUnlocked += _ => Refresh();
            Refresh();
        }

        private void OnEnable() => Refresh();

        private void Refresh()
        {
            areaText.text = $"Khu {areaManager.CurrentAreaNumber}\n" +
                            $"<size=75%><color=#6B4A2E>{areaManager.CurrentArea.areaName}</color></size>";
            prevButton.interactable = areaManager.CurrentAreaNumber > 1;
            nextButton.interactable = areaManager.CurrentAreaNumber < areaManager.HighestUnlockedNumber;
        }
    }
}