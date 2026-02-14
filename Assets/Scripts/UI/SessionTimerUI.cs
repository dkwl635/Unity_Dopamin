using UnityEngine;
using UnityEngine.UI;

namespace KeepOnMining
{
    /// <summary>세션 남은 시간 표시</summary>
    public class SessionTimerUI : MonoBehaviour
    {
        [SerializeField] Text timerText;

        void Start()
        {
            if (GameSessionManager.Instance != null)
                GameSessionManager.Instance.OnTick += OnTick;
        }

        void OnDestroy()
        {
            if (GameSessionManager.Instance != null)
                GameSessionManager.Instance.OnTick -= OnTick;
        }

        void OnTick(float remaining)
        {
            if (timerText != null)
                timerText.text = $"{Mathf.CeilToInt(remaining)}초 남음";
        }
    }
}
