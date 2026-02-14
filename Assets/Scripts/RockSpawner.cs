using System.Collections.Generic;
using UnityEngine;

namespace KeepOnMining
{
    /// <summary>바위를 영역 내에 계속 스폰</summary>
    public class RockSpawner : MonoBehaviour
    {
        [SerializeField] GameObject[] rockPrefabs;
        [SerializeField] Vector2 areaMin = new Vector2(-8f, -4f);
        [SerializeField] Vector2 areaMax = new Vector2(8f, 4f);
        [SerializeField] int maxRocks = 20;
        [SerializeField] float spawnInterval = 2f;

        float _nextSpawn;
        readonly List<Rock> _spawned = new List<Rock>();

        void Update()
        {
            if (GameSessionManager.Instance != null && !GameSessionManager.Instance.IsPlaying) return;
            _spawned.RemoveAll(r => r == null);
            if (_spawned.Count >= maxRocks) return;
            if (Time.time < _nextSpawn) return;
            _nextSpawn = Time.time + spawnInterval;

            if (rockPrefabs == null || rockPrefabs.Length == 0) return;
            var prefab = rockPrefabs[Random.Range(0, rockPrefabs.Length)];
            Vector2 pos = new Vector2(
                Random.Range(areaMin.x, areaMax.x),
                Random.Range(areaMin.y, areaMax.y));
            var go = Instantiate(prefab, pos, Quaternion.identity, transform);
            var rock = go.GetComponent<Rock>();
            if (rock != null)
            {
                rock.OnDestroyed += _ => _spawned.Remove(rock);
                _spawned.Add(rock);
            }
        }
    }
}
