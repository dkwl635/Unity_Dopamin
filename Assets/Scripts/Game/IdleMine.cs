using UnityEngine;

namespace KeepOnMining
{
    /// <summary>아이들 광산: 자동 채굴 + 광석을 즉시 주괴로 제작</summary>
    public class IdleMine : MonoBehaviour
    {
        [SerializeField] float barsPerSecond = 0.1f;
        [SerializeField] BarType barType = BarType.CopperBar;
        [SerializeField] bool unlockedByDefault = false;

        bool _unlocked;
        float _accumulator;

        public bool IsUnlocked => _unlocked;

        void Start()
        {
            _unlocked = unlockedByDefault;
        }

        public void Unlock() => _unlocked = true;

        void Update()
        {
            if (!_unlocked || InventoryManager.Instance == null) return;
            _accumulator += barsPerSecond * Time.deltaTime;
            while (_accumulator >= 1f)
            {
                _accumulator -= 1f;
                InventoryManager.Instance.AddBar(barType, 1);
            }
        }
    }
}
