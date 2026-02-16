using System;
using UnityEngine;

namespace KeepOnMining
{
    /// <summary>레벨, 경험치, 탤런트 포인트, 아이들 광산 등 전역 게임 상태</summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Level / XP")]
        [SerializeField] int xpPerRock = 1;
        [SerializeField] int xpToLevelBase = 10;
        [SerializeField] float xpToLevelMultiplier = 1.5f;

        int _level = 1;
        int _currentXp;
        int _talentPoints;
        int _totalTalentLevel; // 탤런트 선택 시 바위 HP 스케일용

        public int Level => _level;
        public int CurrentXp => _currentXp;
        public int TalentPoints => _talentPoints;
        public int TotalTalentLevel => _totalTalentLevel;

        public int XpToNextLevel => Mathf.RoundToInt(xpToLevelBase * Mathf.Pow(xpToLevelMultiplier, _level - 1));

        public event Action<int> OnLevelChanged;
        public event Action<int, int> OnXpChanged;
        public event Action<int> OnTalentPointsChanged;
        public event Action<int> OnTalentLevelChanged;

        void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
        }

        public void AddXp(int amount)
        {
            _currentXp += amount;
            OnXpChanged?.Invoke(_currentXp, XpToNextLevel);

            while (_currentXp >= XpToNextLevel)
            {
                _currentXp -= XpToNextLevel;
                _level++;
                _talentPoints++;
                OnLevelChanged?.Invoke(_level);
                OnTalentPointsChanged?.Invoke(_talentPoints);
                OnXpChanged?.Invoke(_currentXp, XpToNextLevel);
            }
        }

        public void OnRockMined() => AddXp(xpPerRock);

        public bool TrySpendTalentPoint()
        {
            if (_talentPoints <= 0) return false;
            _talentPoints--;
            _totalTalentLevel++;
            OnTalentPointsChanged?.Invoke(_talentPoints);
            OnTalentLevelChanged?.Invoke(_totalTalentLevel);
            return true;
        }

        public float GetRockHpMultiplier()
        {
            return 1f + _totalTalentLevel * 0.1f; // 탤런트 레벨당 10% HP 증가
        }

        /// <summary>이번 런만 초기화 (레벨/XP/탤런트). 메타 진행(인벤토리 등)은 유지.</summary>
        public void ResetRun()
        {
            _level = 1;
            _currentXp = 0;
            _talentPoints = 0;
            _totalTalentLevel = 0;
            OnLevelChanged?.Invoke(_level);
            OnXpChanged?.Invoke(_currentXp, XpToNextLevel);
            OnTalentPointsChanged?.Invoke(_talentPoints);
            OnTalentLevelChanged?.Invoke(_totalTalentLevel);
        }
    }
}
