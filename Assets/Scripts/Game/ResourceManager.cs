using System;
using System.Collections.Generic;
using UnityEngine;

namespace KeepOnMining
{
    /// <summary>플레이 중(세션) 광석만 관리. 주괴는 InventoryManager에 저장</summary>
    public class ResourceManager : MonoBehaviour
    {
        public static ResourceManager Instance { get; private set; }

        [Header("Ore → Bar (세션 종료 시 변환 비율)")]
        [SerializeField] int orePerBar = 3;

        readonly Dictionary<OreType, int> _ores = new Dictionary<OreType, int>();

        public int OrePerBar => orePerBar;
        public event Action<OreType, int> OnOreChanged;

        void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            ClearSessionOres();
        }

        void OnEnable()
        {
            if (GameSessionManager.Instance != null)
                GameSessionManager.Instance.OnSessionStarted += ClearSessionOres;
        }

        void OnDisable()
        {
            if (GameSessionManager.Instance != null)
                GameSessionManager.Instance.OnSessionStarted -= ClearSessionOres;
        }

        void ClearSessionOres()
        {
            foreach (OreType t in Enum.GetValues(typeof(OreType)))
            {
                _ores[t] = 0;
                OnOreChanged?.Invoke(t, 0);
            }
        }

        public int GetOre(OreType type) => _ores.TryGetValue(type, out var v) ? v : 0;

        public void AddOre(OreType type, int amount)
        {
            _ores[type] = GetOre(type) + amount;
            OnOreChanged?.Invoke(type, _ores[type]);
        }

        /// <summary>세션 광석을 주괴로 변환해 인벤토리에 저장. 광석은 초기화됨</summary>
        public void ConvertSessionToInventory()
        {
            if (InventoryManager.Instance == null) return;
            foreach (OreType oreType in Enum.GetValues(typeof(OreType)))
            {
                int have = GetOre(oreType);
                int bars = have / orePerBar;
                if (bars <= 0) continue;
                BarType barType = OreToBar(oreType);
                int spent = bars * orePerBar;
                _ores[oreType] = have - spent;
                OnOreChanged?.Invoke(oreType, _ores[oreType]);
                InventoryManager.Instance.AddBar(barType, bars);
            }
        }

        /// <summary>이번 세션에서 변환 가능한 주괴 수 (실제 저장 전 미리보기)</summary>
        public int GetConvertibleBars(OreType oreType) => GetOre(oreType) / orePerBar;

        public static BarType OreToBar(OreType o)
        {
            return o switch
            {
                OreType.Copper => BarType.CopperBar,
                OreType.Iron => BarType.IronBar,
                OreType.Silver => BarType.SilverBar,
                OreType.Gold => BarType.GoldBar,
                OreType.Diamond => BarType.DiamondBar,
                _ => BarType.CopperBar
            };
        }
    }
}
