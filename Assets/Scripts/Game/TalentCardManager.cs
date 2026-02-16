using System;
using System.Collections.Generic;
using UnityEngine;

namespace KeepOnMining
{
    /// <summary>탤런트 포인트 사용 시 3장 랜덤 카드 제시, 1장 선택</summary>
    public class TalentCardManager : MonoBehaviour
    {
        public static TalentCardManager Instance { get; private set; }

        [SerializeField] TalentCardData[] cardPool = Array.Empty<TalentCardData>();
        [SerializeField] int cardsToShow = 3;

        float _totalDamageBonus = 1f;
        float _totalRateBonus = 1f;
        float _totalOreDropBonus = 1f;
        readonly List<TalentCardData> _selectedThisRun = new List<TalentCardData>();

        public float TotalDamageBonus => _totalDamageBonus;
        public float TotalRateBonus => _totalRateBonus;
        public float TotalOreDropBonus => _totalOreDropBonus;

        /// <summary>이번 런에서 선택한 탤런트 카드 목록 (보기 전용)</summary>
        public IReadOnlyList<TalentCardData> SelectedCardsThisRun => _selectedThisRun;

        public event Action<TalentCardData[]> OnCardsOffered;
        public event Action<TalentCardData> OnCardSelected;

        void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
        }

        public bool CanOfferCards() => GameManager.Instance != null && GameManager.Instance.TalentPoints > 0 && cardPool != null && cardPool.Length > 0;

        public TalentCardData[] OfferCards()
        {
            if (!CanOfferCards()) return Array.Empty<TalentCardData>();
            int count = Mathf.Min(cardsToShow, cardPool.Length);
            var result = new TalentCardData[count];
            var indices = new List<int>();
            for (int i = 0; i < cardPool.Length; i++) indices.Add(i);
            for (int i = 0; i < count; i++)
            {
                int idx = UnityEngine.Random.Range(0, indices.Count);
                result[i] = cardPool[indices[idx]];
                indices.RemoveAt(idx);
            }
            OnCardsOffered?.Invoke(result);
            return result;
        }

        public void SelectCard(TalentCardData card)
        {
            if (card == null || GameManager.Instance == null || !GameManager.Instance.TrySpendTalentPoint()) return;
            _totalDamageBonus += card.damageBonus;
            _totalRateBonus += card.rateBonus;
            _totalOreDropBonus += card.oreDropBonus;
            _selectedThisRun.Add(card);
            OnCardSelected?.Invoke(card);
        }

        /// <summary>이번 런에서 쌓은 보너스만 초기화. 새 런 시작 시 호출.</summary>
        public void ResetRun()
        {
            _totalDamageBonus = 1f;
            _totalRateBonus = 1f;
            _totalOreDropBonus = 1f;
            _selectedThisRun.Clear();
        }
    }
}
