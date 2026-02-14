using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace KeepOnMining
{
    /// <summary>플레이 중 광석(런타임 리소스) 표시</summary>
    public class ResourcePanelUI : MonoBehaviour
    {
        [SerializeField] Text statusText;

        StringBuilder _sb = new StringBuilder();

        void Start()
        {
            if (ResourceManager.Instance == null) return;
            ResourceManager.Instance.OnOreChanged += (_, __) => Refresh();
            Refresh();
        }

        void Refresh()
        {
            if (ResourceManager.Instance == null) return;
            _sb.Clear();
            _sb.AppendLine("=== Ores (이번 세션) ===");
            foreach (OreType t in System.Enum.GetValues(typeof(OreType)))
                _sb.AppendLine($"{t}: {ResourceManager.Instance.GetOre(t)}");
            if (statusText != null) statusText.text = _sb.ToString();
        }
    }
}
