using UnityEngine;
using NongTraiAnhHung.Progression;
using NongTraiAnhHung.Upgrade;
using NongTraiAnhHung.Area;
using NongTraiAnhHung.Family;
using NongTraiAnhHung.Persistence;

namespace NongTraiAnhHung.Core
{
    /// <summary>
    /// Điểm khởi động của game (tương ứng Scenes/MainMenu tự tải dữ liệu đã lưu - mục 10).
    /// Ráp toàn bộ manager lại: Load() lúc Start, Save() khi thoát/tạm dừng (mục 12, 13).
    /// Đặt DontDestroyOnLoad để sống xuyên suốt Farm <-> Battle scene.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] private LevelManager levelManager;
        [SerializeField] private EXPManager expManager;
        [SerializeField] private UnlockManager unlockManager;
        [SerializeField] private UpgradeManager upgradeManager;
        [SerializeField] private AreaManager areaManager;
        [SerializeField] private FamilyManager familyManager;
        [SerializeField] private SaveManager saveManager;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start() => LoadGame();

        public void LoadGame()
        {
            unlockManager.Suppress = true;

            GameData data = saveManager.Load();
            expManager.LoadFrom(data.level, data.currentExp);
            unlockManager.ApplyUnlockedFromSave(ParseMembers(data.unlockedMembers));
            upgradeManager.LoadFrom(data.gold, data.upgradeLevels);
            areaManager.LoadFrom(data.currentArea, data.highestAreaUnlocked);

            unlockManager.Suppress = false;
        }

        /// <summary>Gọi khi: thoát game, OnApplicationPause/Quit, về Farm sau mỗi wave, Rút Lui.</summary>
        public void SaveGame()
        {
            if (_skipSave) return;
            var data = new GameData
            {
                level = levelManager.CurrentLevel,
                currentExp = expManager.CurrentExp,
                gold = upgradeManager.Gold,
                highestAreaUnlocked = areaManager.HighestUnlockedNumber,
                currentArea = areaManager.CurrentAreaNumber,
                upgradeLevels = upgradeManager.ExportForSave(),
            };
            data.unlockedMembers.Clear();
            foreach (MemberType m in System.Enum.GetValues(typeof(MemberType)))
                if (familyManager.IsUnlocked(m)) data.unlockedMembers.Add(m.ToString());

            saveManager.Save(data);
        }

        private System.Collections.Generic.List<MemberType> ParseMembers(System.Collections.Generic.List<string> names)
        {
            var list = new System.Collections.Generic.List<MemberType>();
            foreach (var n in names)
                if (System.Enum.TryParse<MemberType>(n, out var m)) list.Add(m);
            return list;
        }
        private bool _skipSave;

        public void ResetSave()
        {
            _skipSave = true;
            saveManager.DeleteSave();
            Debug.Log("Da xoa save. Dung Play roi bam Play lai de choi tu Level 1.");
        }
        private void OnApplicationPause(bool paused) { if (paused) SaveGame(); }
        private void OnApplicationQuit() => SaveGame();
    }
}
