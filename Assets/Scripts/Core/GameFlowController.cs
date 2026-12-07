using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NongTraiAnhHung.Area;
using NongTraiAnhHung.Combat;
using NongTraiAnhHung.Enemy;
using NongTraiAnhHung.Family;
using NongTraiAnhHung.Farm;
using NongTraiAnhHung.Progression;
using NongTraiAnhHung.Upgrade;
using NongTraiAnhHung.UI;

namespace NongTraiAnhHung.Core
{
    public class GameFlowController : MonoBehaviour
    {
        [SerializeField] private AreaManager areaManager;
        [SerializeField] private EXPManager expManager;
        [SerializeField] private BattleUI battleUI;
        [SerializeField] private LevelManager levelManager;
        [SerializeField] private UpgradeManager upgradeManager;
        [SerializeField] private FamilyManager familyManager;
        [SerializeField] private UnlockManager unlockManager;
        [SerializeField] private WaveManager waveManager;
        [SerializeField] private EnemySpawner enemySpawner;
        [SerializeField] private CombatManager combatManager;
        [SerializeField] private FarmHealth farmHealth;
        [SerializeField] private GameManager gameManager;
        [SerializeField] private RunManager runManager;
        [SerializeField] private GameObject farmPanel;
        [SerializeField] private GameObject battlePanel;
        [SerializeField] private FarmUI farmUI;
        [SerializeField] private UpgradeUI upgradeUI;
        [SerializeField] private UnlockUI unlockUI;
        [SerializeField] private RetreatUI retreatUI;

        [Header("Phí về Nông Trại giữa lượt")]
        [SerializeField] private int returnCostPerArea = 50;     // khu 1 = 50, khu 2 = 100...
        [SerializeField] private bool loseWaveOnRetreat = true;  // chết (Rút Lui) thì mất tiến độ wave
        [SerializeField] private Button backButton;              // nút VỀ NÔNG TRẠI trong BattlePanel
        [SerializeField] private TMP_Text backButtonLabel;       // chữ trên nút (không bắt buộc)
        [SerializeField] private Sprite[] truckFrames;
        public int ReturnCost => returnCostPerArea * areaManager.CurrentAreaNumber;
        private BossVictoryPopup _bossPopup;
        private void Start()
        {
            farmUI.Bind(levelManager, upgradeManager, familyManager, StartBattle);
            upgradeUI.Bind(upgradeManager);
            if (unlockUI != null) unlockUI.Bind(unlockManager);
            if (retreatUI != null) retreatUI.Bind(runManager);

            runManager.OnRetreated += _ =>
            {
                AudioManager.Play(Sfx.Retreat);
                if (loseWaveOnRetreat) waveManager.AbandonRun();
                ShowFarm(true);
            };
            waveManager.OnAreaCleared += HandleAreaCleared;

            if (battleUI != null)
                battleUI.Bind(areaManager, waveManager, levelManager, expManager,
                              upgradeManager, farmHealth, familyManager, BackToFarm);
            var fontSrc = battlePanel.GetComponentInChildren<TMP_Text>(true);
            SpecialSkill.Create(battlePanel.transform, upgradeManager, areaManager, truckFrames,
                                fontSrc != null ? fontSrc.font : null);
            int lastGold = upgradeManager.Gold;
            upgradeManager.OnGoldChanged += _ =>
            {
                if (upgradeManager.Gold > lastGold) AudioManager.Play(Sfx.Coin);
                lastGold = upgradeManager.Gold;
                RefreshBackButton();
            };
            areaManager.OnAreaChanged += _ => RefreshBackButton();
            waveManager.OnWaveStarted += _ => RefreshBackButton();

            ShowFarm(false);
        }

        public void StartBattle()
        {
            AudioManager.Play(Sfx.Click);
            AudioManager.PlayMusic(Music.Battle);
            farmPanel.SetActive(false);
            battlePanel.SetActive(true);
            familyManager.ReviveAllFull();
            farmHealth.ReviveFull();
            combatManager.enabled = true;
            waveManager.ResumeOrStart();
            if (backButtonLabel != null) backButtonLabel.text = $"VỀ NÔNG TRẠI (-{ReturnCost} Gold)";
            RefreshBackButton();
        }

        private void HandleAreaCleared()
        {
            AudioManager.Play(Sfx.AreaClear);
            gameManager.SaveGame();   // khu mới đã được mở khóa, lưu ngay

            if (_bossPopup == null)
            {
                var f = battlePanel.GetComponentInChildren<TMP_Text>(true);
                _bossPopup = new BossVictoryPopup(battlePanel.transform, f != null ? f.font : null);
            }

            int n = areaManager.CurrentAreaNumber;
            bool hasNext = n < areaManager.TotalAreas;
            string body = hasNext
                ? $"Khu {n + 1} đã sẵn sàng!\nBạn muốn làm gì tiếp?"
                : "Bạn đã chinh phục mọi khu vực!\nCảm ơn bạn đã bảo vệ nông trại.";
            _bossPopup.Show("HẠ BOSS THÀNH CÔNG!", body, hasNext, GoNextArea, GoFarmAfterBoss);
        }

        private void GoNextArea()
        {
            AudioManager.Play(Sfx.Click);
            _bossPopup.Hide();
            waveManager.AbandonRun();        // khu mới bắt đầu từ wave 1
            areaManager.SelectNext();
            enemySpawner.ClearAll();
            familyManager.ReviveAllFull();
            farmHealth.ReviveFull();
            waveManager.ResumeOrStart();
            gameManager.SaveGame();
            RefreshBackButton();
        }

        private void GoFarmAfterBoss()
        {
            AudioManager.Play(Sfx.Click);
            _bossPopup.Hide();
            waveManager.AbandonRun();
            areaManager.SelectNext();
            ShowFarm(true);                  // hạ Boss: về Farm miễn phí
        }

        // Nút của người chơi: tốn Gold, không đủ thì không về được
        public void BackToFarm()
        {
            AudioManager.Play(Sfx.Click);
            int cost = ReturnCost;
            if (upgradeManager.Gold < cost) return;
            upgradeManager.SpendGoldDirect(cost);
            ShowFarm(true);
        }

        private void RefreshBackButton()
        {
            if (backButton != null) backButton.interactable = upgradeManager.Gold >= ReturnCost;
            if (backButtonLabel != null) backButtonLabel.text = $"VỀ NÔNG TRẠI (-{ReturnCost} Gold)";
        }

        private void ShowFarm(bool save)
        {
            AudioManager.PlayMusic(Music.Farm);
            combatManager.enabled = false;
            waveManager.Suspend();
            enemySpawner.ClearAll();
            familyManager.ReviveAllFull();
            farmHealth.ReviveFull();
            battlePanel.SetActive(false);
            farmPanel.SetActive(true);
            if (save) gameManager.SaveGame();
        }
    }
}