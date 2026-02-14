using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace KeepOnMining
{
    public class PickaxePanelUI : MonoBehaviour
    {
        [SerializeField] GameObject pickaxeButtonPrefab;
        [SerializeField] Transform container;
        [SerializeField] Text equippedText;

        void Start()
        {
            if (CraftingManager.Instance == null) return;
            var all = CraftingManager.Instance.AllPickaxes;
            if (all == null) return;

            foreach (var p in all)
            {
                if (pickaxeButtonPrefab != null && container != null)
                {
                    var go = Instantiate(pickaxeButtonPrefab, container);
                    var btn = go.GetComponent<Button>();
                    var label = go.GetComponentInChildren<Text>();
                    if (label != null)
                        label.text = CraftingManager.Instance.IsCrafted(p)
                            ? $"{p.displayName} (Equip)"
                            : $"{p.displayName} - {p.requiredBarCount} {p.requiredBar}";
                    if (btn != null)
                    {
                        var pick = p;
                        btn.onClick.AddListener(() =>
                        {
                            if (CraftingManager.Instance.IsCrafted(pick))
                                CraftingManager.Instance.Equip(pick);
                            else
                                CraftingManager.Instance.TryCraft(pick);
                            Refresh();
                        });
                    }
                }
            }
            CraftingManager.Instance.OnEquipped += _ => Refresh();
            Refresh();
        }

        void Refresh()
        {
            if (CraftingManager.Instance == null || equippedText == null) return;
            var eq = CraftingManager.Instance.Equipped;
            equippedText.text = eq != null ? $"Equipped: {eq.displayName}" : "No pickaxe";
        }
    }
}
