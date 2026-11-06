using UnityEngine;
using NongTraiAnhHung.Family;
using NongTraiAnhHung.Enemy;
using NongTraiAnhHung.Progression;
using NongTraiAnhHung.Upgrade;
using NongTraiAnhHung.Area;

namespace NongTraiAnhHung.Combat
{
    /// <summary>
    /// "Nhạc trưởng" của Battle scene (mục 11: Combat/CombatManager.cs). Mỗi frame cho
    /// Family tự động tấn công và cho WaveManager kiểm tra tiến độ; khi 1 quái chết
    /// (EnemySpawner.OnEnemyDied), trao EXP/Gold đúng 1 lần - khớp sơ đồ 17.1 trong GDD.
    /// </summary>
    public class CombatManager : MonoBehaviour
    {
        [SerializeField] private FamilyManager familyManager;
        [SerializeField] private EnemySpawner enemySpawner;
        [SerializeField] private WaveManager waveManager;
        [SerializeField] private EXPManager expManager;
        [SerializeField] private UpgradeManager upgradeManager; // giữ Gold

        private void OnEnable() => enemySpawner.OnEnemyDied += HandleEnemyDied;
        private void OnDisable() => enemySpawner.OnEnemyDied -= HandleEnemyDied;

        private void HandleEnemyDied(EnemyUnit enemy)
        {
            expManager.AddExp(enemy.ExpReward);
            upgradeManager.AddGold(enemy.GoldReward);
        }

        private void Update()
        {
            if (familyManager == null || enemySpawner == null) return;

            familyManager.TickAll(enemySpawner.AliveEnemies); // Family tự tấn công (mục 4, 12)
            waveManager.Tick();                                 // Tiến độ wave/boss (mục 7)
        }
    }
}
