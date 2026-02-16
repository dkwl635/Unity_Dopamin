using System.Text;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace KeepOnMining
{
    /// <summary>탤런트 포인트 표시, 카드 선택 UI, 현재 발동 중인 탤런트 보기</summary>
    public class TalentCardPanelUI : MonoBehaviour
    {
        [SerializeField] TMP_Text talentPointsText;
        [SerializeField] Button openCardsButton;
        [SerializeField] GameObject cardPanelRoot;
        [SerializeField] Button[] cardButtons;
        [SerializeField] TMP_Text[] cardLabels;

        [Header("Current Talents View (보기 전용, 열면 시간 정지)")]
        [SerializeField] GameObject currentTalentsViewRoot;
        [SerializeField] Button openCurrentTalentsViewButton;
        [SerializeField] Button closeCurrentTalentsViewButton;
        [SerializeField] TMP_Text currentTalentsContentText;

        readonly StringBuilder _sb = new StringBuilder();

        void Start()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnTalentPointsChanged += OnTalentPointsChanged;
            }
            if (openCardsButton != null) openCardsButton.onClick.AddListener(() => OfferCards(pauseTime: false));
            if (cardPanelRoot != null) cardPanelRoot.SetActive(false);
            if (openCurrentTalentsViewButton != null) openCurrentTalentsViewButton.onClick.AddListener(OpenCurrentTalentsView);
            if (closeCurrentTalentsViewButton != null) closeCurrentTalentsViewButton.onClick.AddListener(CloseCurrentTalentsView);
            if (currentTalentsViewRoot != null) currentTalentsViewRoot.SetActive(false);
            Refresh();
        }

        void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnTalentPointsChanged -= OnTalentPointsChanged;
        }

        void OnTalentPointsChanged(int points)
        {
            Refresh();
            Debug.Log($"[TalentCardPanelUI] OnTalentPointsChanged: points={points}");
            if (points <= 0)
            {
                Debug.Log("[TalentCardPanelUI] 스킵: points <= 0");
                return;
            }
            var gs = GameSessionManager.Instance;
            if (gs == null)
            {
                Debug.Log("[TalentCardPanelUI] 스킵: GameSessionManager.Instance == null");
                return;
            }
            if (gs.CurrentPhase != GamePhase.MainGame)
            {
                Debug.Log($"[TalentCardPanelUI] 스킵: CurrentPhase={gs.CurrentPhase} (MainGame일 때만 자동 오픈)");
                return;
            }
            Debug.Log("[TalentCardPanelUI] 탤런트 카드 패널 자동 오픈 (일시정지)");
            Time.timeScale = 0f;
            OfferCards(pauseTime: true);
        }

        void Refresh()
        {
            if (talentPointsText != null && GameManager.Instance != null)
                talentPointsText.text = $"Talent: {GameManager.Instance.TalentPoints} | Lv {GameManager.Instance.Level}";
        }

        public void OfferCards(bool pauseTime = false)
        {
            if (TalentCardManager.Instance == null)
            {
                Debug.Log("[TalentCardPanelUI] OfferCards 스킵: TalentCardManager.Instance == null");
                return;
            }
            if (!TalentCardManager.Instance.CanOfferCards())
            {
                var gm = GameManager.Instance;
                Debug.Log($"[TalentCardPanelUI] OfferCards 스킵: CanOfferCards() false | GameManager==null? {gm == null} | TalentPoints= {(gm != null ? gm.TalentPoints.ToString() : "N/A")} (카드풀 비었거나 포인트 부족)");
                return;
            }
            var cards = TalentCardManager.Instance.OfferCards();
            if (cardLabels != null)
                for (int i = 0; i < cardLabels.Length && i < cards.Length; i++)
                {
                    cardLabels[i].text = cards[i].title + "\n" + cards[i].description;
                    if (cardButtons != null && i < cardButtons.Length)
                    {
                        var card = cards[i];
                        var shouldResume = pauseTime;
                        cardButtons[i].onClick.RemoveAllListeners();
                        cardButtons[i].onClick.AddListener(() =>
                        {
                            TalentCardManager.Instance.SelectCard(card);
                            if (cardPanelRoot != null) cardPanelRoot.SetActive(false);
                            if (shouldResume) Time.timeScale = 1f;
                            Refresh();
                        });
                    }
                }
            if (cardPanelRoot != null) cardPanelRoot.SetActive(true);
        }

        void OpenCurrentTalentsView()
        {
            if (currentTalentsViewRoot != null) currentTalentsViewRoot.SetActive(true);
            RefreshCurrentTalentsContent();
            Time.timeScale = 0f;
        }

        void CloseCurrentTalentsView()
        {
            if (currentTalentsViewRoot != null) currentTalentsViewRoot.SetActive(false);
            Time.timeScale = 1f;
        }

        void RefreshCurrentTalentsContent()
        {
            if (currentTalentsContentText == null) return;
            _sb.Clear();
            if (TalentCardManager.Instance == null)
            {
                currentTalentsContentText.text = "TalentCardManager 없음.";
                return;
            }
            var selected = TalentCardManager.Instance.SelectedCardsThisRun;
            if (selected == null || selected.Count == 0)
            {
                currentTalentsContentText.text = "현재 발동 중인 탤런트 없음.";
                return;
            }
            for (int i = 0; i < selected.Count; i++)
            {
                var card = selected[i];
                if (card != null)
                {
                    if (i > 0) _sb.AppendLine();
                    _sb.AppendLine($"【{card.title}】");
                    _sb.AppendLine(card.description);
                }
            }
            currentTalentsContentText.text = _sb.ToString();
        }
    }
}
