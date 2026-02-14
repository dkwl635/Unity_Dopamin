using System.Collections.Generic;
using UnityEngine;

namespace KeepOnMining
{
    /// <summary>채굴 영역 안의 바위에 자동 곡괭이 스폰 (Keep on Mining 스타일). 간단히 영역 내 바위 주기적 데미지로 구현.</summary>
    public class MiningArea : MonoBehaviour
    {
        [SerializeField] float radius = 5f;
        [SerializeField] float tickInterval = 0.5f;
        [SerializeField] LayerMask rockLayer = ~0;
        [SerializeField] PickaxeController pickaxeSource;

        float _nextTick;
        readonly List<Rock> _rocksInArea = new List<Rock>();

        void Awake()
        {
            if (pickaxeSource == null) pickaxeSource = FindFirstObjectByType<PickaxeController>();
        }

        void Update()
        {
            if (Time.time < _nextTick) return;
            _nextTick = Time.time + tickInterval;

            _rocksInArea.Clear();
            var hits = Physics2D.OverlapCircleAll(transform.position, radius, rockLayer);
            foreach (var c in hits)
            {
                var rock = c.GetComponent<Rock>();
                if (rock != null && !rock.IsDead) _rocksInArea.Add(rock);
            }

            if (pickaxeSource == null || pickaxeSource.CurrentPickaxe == null) return;
            float damage = pickaxeSource.GetTotalDamage() * tickInterval * 0.5f; // 영역 자동 채굴은 절반 효율
            foreach (var r in _rocksInArea)
                r.TakeDamage(damage);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.8f, 0f, 0.3f);
            Gizmos.DrawSphere(transform.position, radius);
        }
    }
}
