using System.Text;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace KeepOnMining
{
    /// <summary>세션 종료 후 결과창. 캠 광물 → 3:1 주괴 변환, 인벤토리 저장</summary>
    public class ResultPanelUI : MonoBehaviour
    {
        [SerializeField] GameObject panelRoot;
        [SerializeField] TMP_Text resultText;
        [SerializeField] Button saveButton;

        StringBuilder _sb = new StringBuilder();

        void Start()
        {
            if (panelRoot != null) panelRoot.SetActive(false);
            if (GameSessionManager.Instance != null)
                GameSessionManager.Instance.OnSessionEnded += ShowResult;
            if (saveButton != null)
                saveButton.onClick.AddListener(OnSaveClicked);
        }

        void OnDestroy()
        {
            if (GameSessionManager.Instance != null)
                GameSessionManager.Instance.OnSessionEnded -= ShowResult;
        }

        void ShowResult()
        {
            RefreshText();
            if (panelRoot != null) panelRoot.SetActive(true);
        }

        void RefreshText()
        {
            if (ResourceManager.Instance == null || resultText == null) return;
            _sb.Clear();
            _sb.AppendLine("Session Result\n");
            int totalBars = 0;
            foreach (OreType t in System.Enum.GetValues(typeof(OreType)))
            {
                int ore = ResourceManager.Instance.GetOre(t);
                int bars = ResourceManager.Instance.GetConvertibleBars(t);
                if (ore > 0)
                {
                    _sb.AppendLine($"{t}: {ore} ore -> {bars} bars");
                    totalBars += bars;
                }
            }
            _sb.AppendLine($"\n(3 ore = 1 bar)\nTotal {totalBars} bars to save");
            resultText.text = _sb.ToString();
        }

        void OnSaveClicked()
        {
            ResourceManager.Instance?.ConvertSessionToInventory();
            if (panelRoot != null) panelRoot.SetActive(false);
            GameSessionManager.Instance?.GoToPreparationPhase();
        }
    }
}
