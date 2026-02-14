using UnityEngine;
using UnityEngine.UI;

namespace KeepOnMining
{
    /// <summary>탤런트 포인트 표시 및 카드 선택 UI 트리거</summary>
    public class TalentCardPanelUI : MonoBehaviour
    {
        [SerializeField] Text talentPointsText;
        [SerializeField] Button openCardsButton;
        [SerializeField] GameObject cardPanelRoot;
        [SerializeField] Button[] cardButtons;
        [SerializeField] Text[] cardLabels;

        void Start()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnTalentPointsChanged += _ => Refresh();
            }
            if (openCardsButton != null) openCardsButton.onClick.AddListener(OfferCards);
            if (cardPanelRoot != null) cardPanelRoot.SetActive(false);
            Refresh();
        }

        void Refresh()
        {
            if (talentPointsText != null && GameManager.Instance != null)
                talentPointsText.text = $"Talent: {GameManager.Instance.TalentPoints} | Lv {GameManager.Instance.Level}";
        }

        public void OfferCards()
        {
            if (TalentCardManager.Instance == null || !TalentCardManager.Instance.CanOfferCards()) return;
            var cards = TalentCardManager.Instance.OfferCards();
            if (cardLabels != null)
                for (int i = 0; i < cardLabels.Length && i < cards.Length; i++)
                {
                    cardLabels[i].text = cards[i].title + "\n" + cards[i].description;
                    if (cardButtons != null && i < cardButtons.Length)
                    {
                        var card = cards[i];
                        cardButtons[i].onClick.RemoveAllListeners();
                        cardButtons[i].onClick.AddListener(() => { TalentCardManager.Instance.SelectCard(card); cardPanelRoot.SetActive(false); Refresh(); });
                    }
                }
            if (cardPanelRoot != null) cardPanelRoot.SetActive(true);
        }
    }
}
