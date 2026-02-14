using System;
using UnityEngine;

namespace KeepOnMining
{
    [RequireComponent(typeof(Collider2D))]
    public class Rock : MonoBehaviour
    {
        [SerializeField] OreType oreType = OreType.Copper;
        [SerializeField] int baseHp = 100;
        [SerializeField] int minOreDrop = 1;
        [SerializeField] int maxOreDrop = 3;
        [SerializeField] GameObject destroyEffectPrefab;

        float _currentHp;
        int _effectiveMaxHp;
        bool _dead;

        public OreType OreType => oreType;
        public float NormalizedHp => _effectiveMaxHp > 0 ? _currentHp / _effectiveMaxHp : 0f;
        public bool IsDead => _dead;

        public event Action<Rock> OnDestroyed;

        void Start()
        {
            RefreshMaxHp();
            _currentHp = _effectiveMaxHp;
        }

        public void RefreshMaxHp()
        {
            float mult = GameManager.Instance != null ? GameManager.Instance.GetRockHpMultiplier() : 1f;
            _effectiveMaxHp = Mathf.RoundToInt(baseHp * mult);
        }

        public void TakeDamage(float damage)
        {
            if (_dead) return;
            _currentHp -= damage;
            if (_currentHp <= 0)
                Die();
        }

        void Die()
        {
            _dead = true;
            int drop = UnityEngine.Random.Range(minOreDrop, maxOreDrop + 1);
            if (ResourceManager.Instance != null)
                ResourceManager.Instance.AddOre(oreType, drop);
            if (GameManager.Instance != null)
                GameManager.Instance.OnRockMined();

            if (destroyEffectPrefab != null)
                Instantiate(destroyEffectPrefab, transform.position, Quaternion.identity);

            OnDestroyed?.Invoke(this);
            Destroy(gameObject);
        }
    }
}
