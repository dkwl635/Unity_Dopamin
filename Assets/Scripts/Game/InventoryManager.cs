using System;
using System.Collections.Generic;
using UnityEngine;

namespace KeepOnMining
{
    /// <summary>영구 저장되는 인벤토리(주괴). 세션 간 유지, 곡괭이/스킬 강화에 사용</summary>
    public class InventoryManager : MonoBehaviour
    {
        public static InventoryManager Instance { get; private set; }

        const string SaveKey = "KeepOnMining_Inventory";

        readonly Dictionary<BarType, int> _bars = new Dictionary<BarType, int>();

        public event Action<BarType, int> OnBarChanged;

        void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            Load();
        }

        public int GetBar(BarType type) => _bars.TryGetValue(type, out var v) ? v : 0;

        public void AddBar(BarType type, int amount)
        {
            _bars[type] = GetBar(type) + amount;
            OnBarChanged?.Invoke(type, _bars[type]);
            Save();
        }

        public bool TrySpendBar(BarType type, int amount)
        {
            if (GetBar(type) < amount) return false;
            _bars[type] -= amount;
            OnBarChanged?.Invoke(type, _bars[type]);
            Save();
            return true;
        }

        void Save()
        {
            var list = new System.Collections.Generic.List<BarEntry>();
            foreach (var kv in _bars)
                if (kv.Value > 0)
                    list.Add(new BarEntry { key = kv.Key.ToString(), value = kv.Value });
            var data = new InventorySaveData { bars = list.ToArray() };
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }

        void Load()
        {
            foreach (BarType t in Enum.GetValues(typeof(BarType)))
                _bars[t] = 0;
            var json = PlayerPrefs.GetString(SaveKey, "{}");
            if (string.IsNullOrEmpty(json)) return;
            var data = JsonUtility.FromJson<InventorySaveData>(json);
            if (data?.bars == null) return;
            foreach (var e in data.bars)
                if (!string.IsNullOrEmpty(e.key) && Enum.TryParse<BarType>(e.key, out var type))
                    _bars[type] = e.value;
        }

        [Serializable]
        class InventorySaveData
        {
            public BarEntry[] bars;
        }

        [Serializable]
        class BarEntry
        {
            public string key;
            public int value;
        }
    }
}
