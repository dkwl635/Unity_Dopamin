using System;
using System.Collections.Generic;
using UnityEngine;

namespace KeepOnMining
{
    /// <summary>스킬 노드 해금 상태 및 배율 합산</summary>
    public class SkillTreeManager : MonoBehaviour
    {
        public static SkillTreeManager Instance { get; private set; }

        [SerializeField] SkillNodeData[] allNodes = Array.Empty<SkillNodeData>();

        readonly HashSet<SkillNodeData> _unlocked = new HashSet<SkillNodeData>();

        public event Action<SkillNodeData> OnNodeUnlocked;

        void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
        }

        public bool IsUnlocked(SkillNodeData node) => node != null && _unlocked.Contains(node);

        public bool CanUnlock(SkillNodeData node)
        {
            if (node == null || _unlocked.Contains(node)) return false;
            return InventoryManager.Instance != null && InventoryManager.Instance.GetBar(node.costBar) >= node.costAmount;
        }

        public bool TryUnlock(SkillNodeData node)
        {
            if (node == null || _unlocked.Contains(node)) return false;
            if (InventoryManager.Instance == null || !InventoryManager.Instance.TrySpendBar(node.costBar, node.costAmount))
                return false;
            _unlocked.Add(node);
            OnNodeUnlocked?.Invoke(node);
            return true;
        }

        public float GetDamageMultiplier()
        {
            float m = 1f;
            foreach (var n in _unlocked)
                m *= n.damageMultiplier;
            return m;
        }

        public float GetAttackRateMultiplier()
        {
            float m = 1f;
            foreach (var n in _unlocked)
                m *= n.attackRateMultiplier;
            return m;
        }

        public float GetOreDropMultiplier()
        {
            float m = 1f;
            foreach (var n in _unlocked)
                m *= n.oreDropMultiplier;
            return m;
        }

        public IReadOnlyCollection<SkillNodeData> AllNodes => allNodes;
        public IReadOnlyCollection<SkillNodeData> UnlockedNodes => _unlocked;
    }
}
