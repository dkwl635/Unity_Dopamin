using System.Text;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace KeepOnMining
{
    /// <summary>준비 단계 전용 UI. 게임 시작 버튼, 인벤토리(주괴) 요약. 준비 단계일 때만 표시.</summary>
    public class PreparationPanelUI : MonoBehaviour
    {
        [SerializeField] GameObject panelRoot;
        [SerializeField] Button gameStartButton;
        [SerializeField] TMP_Text inventorySummaryText;

        StringBuilder _sb = new StringBuilder();

        void Start()
        {
            if (gameStartButton != null)
                gameStartButton.onClick.AddListener(OnGameStartClicked);
            if (GameSessionManager.Instance != null)
            {
                GameSessionManager.Instance.OnPreparationPhase += ShowPanel;
                GameSessionManager.Instance.OnSessionStarted += HidePanel;
            }
            RefreshInventoryText();
            if (panelRoot != null)
                panelRoot.SetActive(GameSessionManager.Instance != null && GameSessionManager.Instance.CurrentPhase == GamePhase.Preparation);
        }

        void OnDestroy()
        {
            if (GameSessionManager.Instance != null)
            {
                GameSessionManager.Instance.OnPreparationPhase -= ShowPanel;
                GameSessionManager.Instance.OnSessionStarted -= HidePanel;
            }
        }

        void ShowPanel()
        {
            RefreshInventoryText();
            if (panelRoot != null) panelRoot.SetActive(true);
        }

        void HidePanel()
        {
            if (panelRoot != null) panelRoot.SetActive(false);
        }

        void RefreshInventoryText()
        {
            if (inventorySummaryText == null || InventoryManager.Instance == null) return;
            _sb.Clear();
            _sb.AppendLine("Inventory");
            foreach (BarType t in System.Enum.GetValues(typeof(BarType)))
            {
                int count = InventoryManager.Instance.GetBar(t);
                if (count > 0)
                    _sb.AppendLine($"{t}: {count}");
            }
            if (_sb.Length <= "Inventory\r\n".Length)
                _sb.AppendLine("(empty)");
            inventorySummaryText.text = _sb.ToString();
        }

        void OnGameStartClicked()
        {
            GameSessionManager.Instance?.StartSession();
        }
    }
}
