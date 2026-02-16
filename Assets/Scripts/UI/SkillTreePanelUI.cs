using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace KeepOnMining
{
    /// <summary>스킬 트리 노드 버튼 목록 표시</summary>
    public class SkillTreePanelUI : MonoBehaviour
    {
        [SerializeField] GameObject nodeButtonPrefab;
        [SerializeField] Transform container;
        [SerializeField] TMP_Text infoText;

        List<Button> _buttons = new List<Button>();

        void Start()
        {
            if (SkillTreeManager.Instance == null) return;
            var nodes = SkillTreeManager.Instance.AllNodes;
            if (nodes == null) return;

            foreach (var node in nodes)
            {
                if (nodeButtonPrefab != null && container != null)
                {
                    var go = Instantiate(nodeButtonPrefab, container);
                    var btn = go.GetComponent<Button>();
                    var label = go.GetComponentInChildren<TMP_Text>();
                    if (label != null) label.text = node.nodeName + $" ({node.costAmount} {node.costBar})";
                    if (btn != null)
                    {
                        var n = node;
                        btn.onClick.AddListener(() => OnNodeClick(n));
                        _buttons.Add(btn);
                    }
                }
            }
            SkillTreeManager.Instance.OnNodeUnlocked += _ => Refresh();
            if (GameSessionManager.Instance != null)
            {
                GameSessionManager.Instance.OnPreparationPhase += ShowPanel;
                GameSessionManager.Instance.OnSessionStarted += HidePanel;
                gameObject.SetActive(GameSessionManager.Instance.CurrentPhase == GamePhase.Preparation);
            }
            Refresh();
        }

        void OnDestroy()
        {
            if (GameSessionManager.Instance != null)
            {
                GameSessionManager.Instance.OnPreparationPhase -= ShowPanel;
                GameSessionManager.Instance.OnSessionStarted -= HidePanel;
            }
        }

        void ShowPanel() => gameObject.SetActive(true);
        void HidePanel() => gameObject.SetActive(false);

        void OnNodeClick(SkillNodeData node)
        {
            if (SkillTreeManager.Instance.TryUnlock(node))
                Refresh();
        }

        void Refresh()
        {
            if (SkillTreeManager.Instance == null || infoText == null) return;
            infoText.text = $"Damage x{SkillTreeManager.Instance.GetDamageMultiplier():F2} | Rate x{SkillTreeManager.Instance.GetAttackRateMultiplier():F2} | Ore x{SkillTreeManager.Instance.GetOreDropMultiplier():F2}";
        }
    }
}
