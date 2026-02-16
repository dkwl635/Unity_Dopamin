using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace KeepOnMining
{
    public class LevelXPUI : MonoBehaviour
    {
        [SerializeField] TMP_Text levelText;
        [SerializeField] Slider xpSlider;

        void Start()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnLevelChanged += _ => Refresh();
                GameManager.Instance.OnXpChanged += (_, __) => Refresh();
            }
            Refresh();
        }

        void Refresh()
        {
            if (GameManager.Instance == null) return;
            if (levelText != null) levelText.text = $"Level {GameManager.Instance.Level}";
            if (xpSlider != null)
            {
                xpSlider.minValue = 0;
                xpSlider.maxValue = GameManager.Instance.XpToNextLevel;
                xpSlider.value = GameManager.Instance.CurrentXp;
            }
        }
    }
}
