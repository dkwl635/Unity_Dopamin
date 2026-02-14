using UnityEngine;
using UnityEngine.InputSystem;

namespace KeepOnMining
{
    /// <summary>마우스 호버/클릭으로 바위 채굴. 현재 장착 곡괭이 스탯 적용.</summary>
    public class PlayerMiner : MonoBehaviour
    {
        [SerializeField] Camera mainCam;
        [SerializeField] LayerMask rockLayer = ~0;
        [SerializeField] float hoverMineRadius = 0.5f;
        [Tooltip("호버/채굴 시 Console에 로그 출력")]
        [SerializeField] bool debugLog = true;
        [Tooltip("디버그 시 주기적으로 마우스/좌표 상태 출력 (Input 문제 확인용)")]
        [SerializeField] float debugInterval = 1.5f;

        PickaxeController _pickaxe;
        Rock _hoveredRock;
        float _nextAttackTime;
        float _nextDebugLog;

        void Awake()
        {
            _pickaxe = GetComponent<PickaxeController>();
            if (mainCam == null) mainCam = Camera.main;
        }

        void Update()
        {
            if (GameSessionManager.Instance != null && !GameSessionManager.Instance.IsPlaying) return;
            Vector2 screenPos = GetMouseScreenPosition(out bool hasMouse);

            if (mainCam != null)
            {
                float camZ = mainCam.transform.position.z;
                float dist = Mathf.Abs(camZ);
                Vector3 world3 = mainCam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, dist));
                DetectHoveredRock(new Vector2(world3.x, world3.y));
            }
            else
            {
                DetectHoveredRock(transform.position);
            }

            if (debugLog && debugInterval > 0f && Time.time >= _nextDebugLog)
            {
                _nextDebugLog = Time.time + debugInterval;
                Vector2 w = mainCam != null ? (Vector2)mainCam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, Mathf.Abs(mainCam.transform.position.z))) : Vector2.zero;
                Collider2D hit = Physics2D.OverlapCircle(w, hoverMineRadius, rockLayer);
                Debug.Log($"[PlayerMiner] Input: Mouse.current={(hasMouse ? "OK" : "NULL")} | 화면=({screenPos.x:F0},{screenPos.y:F0}) | 월드=({w.x:F2},{w.y:F2}) | 바위감지={hit != null} | 호버중={_hoveredRock != null}");
            }

            if (_hoveredRock != null && _pickaxe != null && _pickaxe.CurrentPickaxe != null)
            {
                if (Time.time >= _nextAttackTime)
                {
                    float damage = _pickaxe.GetTotalDamage();
                    float rate = _pickaxe.GetTotalAttackRate();
                    _hoveredRock.TakeDamage(damage);
                    if (debugLog) Debug.Log($"[PlayerMiner] 채굴 중 — 데미지 {damage:F0}, 바위 {_hoveredRock.OreType}");
                    _nextAttackTime = Time.time + 1f / rate;
                }
            }
        }

        /// <summary>Input System 마우스/포인터 화면 좌표. Mouse.current가 null이면 Pointer 사용.</summary>
        static Vector2 GetMouseScreenPosition(out bool inputOk)
        {
            if (Mouse.current != null)
            {
                inputOk = true;
                return Mouse.current.position.ReadValue();
            }
            if (Pointer.current != null)
            {
                inputOk = true;
                return Pointer.current.position.ReadValue();
            }
            inputOk = false;
            return Vector2.zero;
        }

        void DetectHoveredRock(Vector2 worldPos)
        {
            Collider2D hit = Physics2D.OverlapCircle(worldPos, hoverMineRadius, rockLayer);
            Rock next = hit != null ? hit.GetComponent<Rock>() : null;

            if (debugLog && next != _hoveredRock)
            {
                if (next != null)
                    Debug.Log($"[PlayerMiner] 호버: 바위 감지 (월드 {worldPos}, Ore={next.OreType})");
                else
                    Debug.Log("[PlayerMiner] 호버 해제");
            }
            _hoveredRock = next;
        }

        public Rock GetHoveredRock() => _hoveredRock;
    }
}
