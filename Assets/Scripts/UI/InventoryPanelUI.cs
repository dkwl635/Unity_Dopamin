using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace KeepOnMining
{
    /// <summary>저장된 인벤토리(주괴) 표시. 곡괭이/스킬 강화 재료</summary>
    public class InventoryPanelUI : MonoBehaviour
    {
        [SerializeField] Text statusText;

        StringBuilder _sb = new StringBuilder();

        void Start()
        {
            if (InventoryManager.Instance == null) return;
            InventoryManager.Instance.OnBarChanged += (_, __) => Refresh();
            Refresh();
        }

        void Refresh()
        {
            if (InventoryManager.Instance == null) return;
            _sb.Clear();
            _sb.AppendLine("=== 인벤토리 (저장됨) ===");
            foreach (BarType t in System.Enum.GetValues(typeof(BarType)))
            {
                int v = InventoryManager.Instance.GetBar(t);
                if (v > 0)
                    _sb.AppendLine($"{t}: {v}");
            }
            if (_sb.Length <= 20) _sb.AppendLine("(비어 있음)");
            if (statusText != null) statusText.text = _sb.ToString();
        }
    }
}
