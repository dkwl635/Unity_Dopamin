using System;
using UnityEngine;

namespace KeepOnMining
{
    /// <summary>1회 세션(채굴) 타이머. 종료 시 결과 단계로 전환</summary>
    public class GameSessionManager : MonoBehaviour
    {
        public static GameSessionManager Instance { get; private set; }

        [Header("Session")]
        [SerializeField] float sessionDurationSeconds = 60f;
        [SerializeField] bool autoStart = true;

        float _remaining;
        bool _playing;
        bool _resultPhase;

        public float SessionDurationSeconds => sessionDurationSeconds;
        public float RemainingSeconds => _remaining;
        public float Progress => sessionDurationSeconds > 0 ? 1f - (_remaining / sessionDurationSeconds) : 0f;
        public bool IsPlaying => _playing;
        public bool IsResultPhase => _resultPhase;

        public event Action OnSessionStarted;
        public event Action OnSessionEnded;
        public event Action<float> OnTick;

        void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
        }

        void Start()
        {
            if (autoStart)
                StartSession();
        }

        public void StartSession()
        {
            _remaining = sessionDurationSeconds;
            _playing = true;
            _resultPhase = false;
            OnSessionStarted?.Invoke();
        }

        public void EnterResultPhase()
        {
            _playing = false;
            _resultPhase = true;
            OnSessionEnded?.Invoke();
        }

        public void CloseResultAndRestart()
        {
            _resultPhase = false;
            StartSession();
        }

        void Update()
        {
            if (!_playing || _resultPhase) return;
            _remaining -= Time.deltaTime;
            OnTick?.Invoke(_remaining);
            if (_remaining <= 0f)
                EnterResultPhase();
        }
    }
}
