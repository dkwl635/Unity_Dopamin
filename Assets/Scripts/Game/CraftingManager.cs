using System;
using System.Collections.Generic;
using UnityEngine;

namespace KeepOnMining
{
    /// <summary>곡괭이 제작 해금 및 장착</summary>
    public class CraftingManager : MonoBehaviour
    {
        public static CraftingManager Instance { get; private set; }

        [SerializeField] PickaxeData[] allPickaxes = Array.Empty<PickaxeData>();
        [SerializeField] PickaxeController pickaxeController;

        readonly HashSet<PickaxeData> _crafted = new HashSet<PickaxeData>();
        PickaxeData _equipped;

        public PickaxeData Equipped => _equipped;
        public IReadOnlyCollection<PickaxeData> Crafted => _crafted;

        public event Action<PickaxeData> OnCrafted;
        public event Action<PickaxeData> OnEquipped;

        void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            if (pickaxeController == null) pickaxeController = FindFirstObjectByType<PickaxeController>();
            if (allPickaxes != null && allPickaxes.Length > 0 && _equipped == null)
            {
                _equipped = allPickaxes[0];
                _crafted.Add(_equipped);
                pickaxeController?.EquipPickaxe(_equipped);
            }
        }

        public bool IsCrafted(PickaxeData p) => p != null && _crafted.Contains(p);

        public bool CanCraft(PickaxeData p)
        {
            if (p == null || _crafted.Contains(p)) return false;
            var inv = InventoryManager.Instance;
            return inv != null && inv.GetBar(p.requiredBar) >= p.requiredBarCount;
        }

        public bool TryCraft(PickaxeData p)
        {
            if (p == null || _crafted.Contains(p)) return false;
            if (InventoryManager.Instance == null || !InventoryManager.Instance.TrySpendBar(p.requiredBar, p.requiredBarCount))
                return false;
            _crafted.Add(p);
            OnCrafted?.Invoke(p);
            Equip(p);
            return true;
        }

        public void Equip(PickaxeData p)
        {
            if (p == null || !_crafted.Contains(p)) return;
            _equipped = p;
            pickaxeController?.EquipPickaxe(p);
            OnEquipped?.Invoke(p);
        }

        public PickaxeData[] AllPickaxes => allPickaxes;
    }
}
