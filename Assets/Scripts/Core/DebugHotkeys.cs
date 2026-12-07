using UnityEngine;
using NongTraiAnhHung.Area;
using NongTraiAnhHung.Farm;
using NongTraiAnhHung.Progression;
using NongTraiAnhHung.Upgrade;

namespace NongTraiAnhHung.Core
{
    /// Chỉ chạy trong Editor / Development Build. Xóa khi nộp bản cuối.
    public class DebugHotkeys : MonoBehaviour
    {
        [SerializeField] private UpgradeManager upgradeManager;
        [SerializeField] private EXPManager expManager;
        [SerializeField] private FarmHealth farmHealth;
        [SerializeField] private AreaManager areaManager;
        [SerializeField] private GameManager gameManager;

        private void Update()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (Input.GetKeyDown(KeyCode.G)) upgradeManager.AddGold(500);   // +500 Gold
            if (Input.GetKeyDown(KeyCode.E)) expManager.AddExp(1000f);      // +1000 EXP
            if (Input.GetKeyDown(KeyCode.L)) farmHealth.TakeDamage(99999f); // ép Rút Lui
            if (Input.GetKeyDown(KeyCode.K)) areaManager.UnlockNextArea();  // mở khu vực kế
            if (Input.GetKeyDown(KeyCode.R)) gameManager.ResetSave();       // reset save
#endif
        }
    }
}