using System;
using UnityEngine;
using NongTraiAnhHung.Family;

namespace NongTraiAnhHung.Farm
{
    /// <summary>
    /// Trạng thái trận đấu hiện tại (mục 11 - bổ sung theo ghi chú của GDD).
    /// Nghe FamilyManager.OnAllDead để chuyển mục tiêu của quái sang Farm (EnemyAI tự
    /// đọc FamilyManager.AllDead), và nghe FarmHealth.OnFarmDepleted để gọi RunManager.Retreat().
    /// </summary>
    public enum BattleState { Fighting, FamilyDownFarmUnderAttack, Retreating }

    public class GameStateManager : MonoBehaviour
    {
        [SerializeField] private FamilyManager familyManager;
        [SerializeField] private FarmHealth farmHealth;
        [SerializeField] private RunManager runManager;

        public BattleState State { get; private set; } = BattleState.Fighting;
        public event Action<BattleState> OnStateChanged;

        private void OnEnable()
        {
            familyManager.OnAllDead += HandleAllFamilyDead;
            farmHealth.OnFarmDepleted += HandleFarmDepleted;
        }

        private void OnDisable()
        {
            familyManager.OnAllDead -= HandleAllFamilyDead;
            farmHealth.OnFarmDepleted -= HandleFarmDepleted;
        }

        private void HandleAllFamilyDead()
        {
            if (State != BattleState.Fighting) return;
            State = BattleState.FamilyDownFarmUnderAttack;
            OnStateChanged?.Invoke(State);
        }

        private void HandleFarmDepleted()
        {
            State = BattleState.Retreating;
            OnStateChanged?.Invoke(State);
            runManager.Retreat();
        }

        /// <summary>Gọi sau khi Retreat() xử lý xong, để quay lại trạng thái bình thường.</summary>
        public void ResetToFighting()
        {
            State = BattleState.Fighting;
            OnStateChanged?.Invoke(State);
        }
    }
}
