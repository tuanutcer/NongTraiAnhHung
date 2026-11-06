using System;
using System.Collections.Generic;
using UnityEngine;
using NongTraiAnhHung.Enemy;

namespace NongTraiAnhHung.Area
{
    public class WaveManager : MonoBehaviour
    {
        private const int WavesPerArea = 10;

        [SerializeField] private AreaManager areaManager;
        [SerializeField] private EnemySpawner enemySpawner;
        [SerializeField] private int enemiesPerWaveBase = 5;
        [SerializeField] private int enemiesPerWaveGrowth = 1;

        private int _currentWave = 1;
        private bool _bossWave;
        private bool _running;
        private bool _suspended;
        private int _runArea = -1;

        public int CurrentWave => _currentWave;
        public bool IsBossWave => _bossWave;

        public event Action<int> OnWaveStarted;
        public event Action OnAreaCleared;

        public void StartArea()
        {
            _currentWave = 1;
            _bossWave = false;
            _running = true;
            _suspended = false;
            SpawnCurrentWave();
        }

        public void ResumeOrStart()
        {
            bool hasProgress = _runArea == areaManager.CurrentAreaNumber && (_currentWave > 1 || _bossWave);
            if (!hasProgress)
            {
                _runArea = areaManager.CurrentAreaNumber;
                StartArea();
                return;
            }

            _suspended = false;
            _running = true;
            if (_bossWave) SpawnBoss(); else SpawnCurrentWave();
        }

        public void AbandonRun() => _runArea = -1;

        public void Suspend() => _suspended = true;

        public void Tick()
        {
            if (!_running || _suspended) return;
            if (!enemySpawner.WaveCleared) return;

            if (_bossWave)
            {
                _running = false;
                areaManager.UnlockNextArea();
                OnAreaCleared?.Invoke();
                return;
            }

            if (_currentWave >= WavesPerArea)
            {
                _bossWave = true;
                SpawnBoss();
            }
            else
            {
                _currentWave++;
                SpawnCurrentWave();
            }
        }

        private void SpawnCurrentWave()
        {
            var area = areaManager.CurrentArea;
            int count = enemiesPerWaveBase + enemiesPerWaveGrowth * (_currentWave - 1);
            var toSpawn = new List<GameObject>();
            for (int i = 0; i < count; i++)
                toSpawn.Add(area.enemyPrefabs[UnityEngine.Random.Range(0, area.enemyPrefabs.Count)]);

            enemySpawner.SpawnWave(toSpawn, area.hpMultiplier, area.damageMultiplier);
            OnWaveStarted?.Invoke(_currentWave);
        }

        private void SpawnBoss()
        {
            var area = areaManager.CurrentArea;
            enemySpawner.SpawnWave(new[] { area.bossPrefab }, area.hpMultiplier, area.damageMultiplier);
            OnWaveStarted?.Invoke(WavesPerArea + 1);
        }
    }
}