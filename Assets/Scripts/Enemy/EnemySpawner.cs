using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NongTraiAnhHung.Family;
using NongTraiAnhHung.Farm;

namespace NongTraiAnhHung.Enemy
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private Transform farmPoint;
        [SerializeField] private FamilyManager familyManager;
        [SerializeField] private FarmHealth farmHealth;
        [SerializeField] private float spawnInterval = 1.5f; // giây giữa 2 quái

        private readonly List<EnemyUnit> _alive = new List<EnemyUnit>();
        private int _pending; // số quái đã lên lịch nhưng chưa spawn

        public IReadOnlyList<EnemyUnit> AliveEnemies => _alive;
        public event Action<EnemyUnit> OnEnemyDied;
        public bool WaveCleared => _alive.Count == 0 && _pending == 0;

        public void SpawnWave(IEnumerable<GameObject> enemyPrefabs, float hpMult, float damageMult)
        {
            StartCoroutine(SpawnRoutine(new List<GameObject>(enemyPrefabs), hpMult, damageMult));
        }

        private IEnumerator SpawnRoutine(List<GameObject> prefabs, float hpMult, float damageMult)
        {
            _pending += prefabs.Count;
            foreach (var prefab in prefabs)
            {
                SpawnOne(prefab, hpMult, damageMult);
                _pending--;
                yield return new WaitForSeconds(spawnInterval);
            }
        }

        private void SpawnOne(GameObject prefab, float hpMult, float damageMult)
        {
            var go = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
            var unit = go.GetComponent<EnemyUnit>();
            unit.ApplyAreaMultiplier(hpMult, damageMult);
            unit.Health.OnDeath += _ =>
            {
                _alive.Remove(unit);
                OnEnemyDied?.Invoke(unit);
                Destroy(unit.gameObject, 0.3f);
            };

            go.GetComponent<EnemyAI>().Init(familyManager, farmHealth, farmPoint);
            _alive.Add(unit);
        }

        public void ClearAll()
        {
            StopAllCoroutines();
            _pending = 0;
            foreach (var e in _alive)
                if (e != null) Destroy(e.gameObject);
            _alive.Clear();
        }
    }
}