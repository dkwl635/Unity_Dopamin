using System;
using UnityEngine;

namespace KeepOnMining
{
    /// <summary>게임 단계: 준비 → 본게임 → 결과 → 준비 (로그라이크 사이클)</summary>
    public enum GamePhase
    {
        Preparation,
        MainGame,
        Result
    }

    /// <summary>1회 세션(채굴) 타이머. 종료 시 결과 단계로 전환</summary>
    public class GameSessionManager : MonoBehaviour
    {
        public static GameSessionManager Instance { get; private set; }

        [Header("Session")]
        [SerializeField] float sessionDurationSeconds = 60f;
        [SerializeField] bool autoStart = false;

        float _remaining;
        bool _playing;
        GamePhase _phase = GamePhase.Preparation;

        public float SessionDurationSeconds => sessionDurationSeconds;
        public float RemainingSeconds => _remaining;
        public float Progress => sessionDurationSeconds > 0 ? 1f - (_remaining / sessionDurationSeconds) : 0f;
        public bool IsPlaying => _playing;
        public GamePhase CurrentPhase => _phase;

        public event Action OnSessionStarted;
        public event Action OnSessionEnded;
        public event Action<float> OnTick;
        public event Action OnPreparationPhase;

        void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
        }

        void Start()
        {
            if (autoStart)
                StartSession();
            else
                OnPreparationPhase?.Invoke();
        }

        public void StartSession()
        {
            if (GameManager.Instance != null) GameManager.Instance.ResetRun();
            if (TalentCardManager.Instance != null) TalentCardManager.Instance.ResetRun();

            _remaining = sessionDurationSeconds;
            _playing = true;
            _phase = GamePhase.MainGame;
            OnSessionStarted?.Invoke();
        }

        public void EnterResultPhase()
        {
            _playing = false;
            _phase = GamePhase.Result;
            OnSessionEnded?.Invoke();
        }

        /// <summary>결과 단계 후 준비 단계로 복귀. 세션은 자동 시작하지 않음.</summary>
        public void GoToPreparationPhase()
        {
            _playing = false;
            _phase = GamePhase.Preparation;
            OnPreparationPhase?.Invoke();
        }

        /// <summary>결과→준비 전환 (로그라이크: 다음 런은 사용자가 시작 버튼으로 시작)</summary>
        public void CloseResultAndRestart()
        {
            GoToPreparationPhase();
        }

        void Update()
        {
            if (_phase != GamePhase.MainGame || !_playing) return;
            _remaining -= Time.deltaTime;
            OnTick?.Invoke(_remaining);
            if (_remaining <= 0f)
                EnterResultPhase();
        }
    }
}
