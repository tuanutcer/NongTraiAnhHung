using System;
using UnityEngine;
using NongTraiAnhHung.Family;
using NongTraiAnhHung.Upgrade;
using NongTraiAnhHung.Enemy;
using NongTraiAnhHung.Area;

namespace NongTraiAnhHung.Farm
{
    
    public class RunManager : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] private float goldPenaltyPercent = 0.10f; // "một phần Gold" tham khảo 10%
        [SerializeField] private FamilyManager familyManager;
        [SerializeField] private FarmHealth farmHealth;
        [SerializeField] private UpgradeManager upgradeManager; // giữ Gold, chỉ bị trừ %
        [SerializeField] private EnemySpawner enemySpawner;
        [SerializeField] private GameStateManager gameStateManager;
        [SerializeField] private WaveManager waveManager;


        public event Action<int> OnRetreated; // int = số Gold bị trừ

        public void Retreat()
        {
            waveManager.Suspend();

            int penalty = Mathf.RoundToInt(upgradeManager.Gold * goldPenaltyPercent);
            upgradeManager.SpendGoldDirect(penalty);

            familyManager.ReviveAllFull();
            farmHealth.ReviveFull();
            enemySpawner.ClearAll();

            OnRetreated?.Invoke(penalty);
            gameStateManager.ResetToFighting();
        }
    }
}
