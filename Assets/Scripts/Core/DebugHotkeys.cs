using UnityEngine;
using NongTraiAnhHung.Area;
using NongTraiAnhHung.Farm;
using NongTraiAnhHung.Progression;
using NongTraiAnhHung.Upgrade;
using System.Collections.Generic;
using NongTraiAnhHung.Enemy;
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
        [SerializeField] private EnemySpawner enemySpawner;
        private void Update()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (Input.GetKeyDown(KeyCode.G)) upgradeManager.AddGold(500);   // +500 Gold
            if (Input.GetKeyDown(KeyCode.E)) expManager.AddExp(1000f);      // +1000 EXP
            if (Input.GetKeyDown(KeyCode.L)) farmHealth.TakeDamage(99999f); // ép Rút Lui
            if (Input.GetKeyDown(KeyCode.K)) areaManager.UnlockNextArea();  // mở khu vực kế
            if (Input.GetKeyDown(KeyCode.R)) gameManager.ResetSave();       // reset save

            if (Input.GetKeyDown(KeyCode.B))                                // diệt hết quái đang sống
            {
                Debug.Log("Phim B duoc nhan");
                foreach (var e in new List<EnemyUnit>(enemySpawner.AliveEnemies))
                    if (e != null) e.Health.TakeDamage(99999f);
            }
#endif
        }
    }
}