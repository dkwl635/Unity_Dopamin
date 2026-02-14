using UnityEngine;

namespace KeepOnMining
{
    /// <summary>중단점 테스트용 - 이 오브젝트를 씬에 넣고 Play → F5 후 바위 채굴 시 여기서 멈춤</summary>
    public class BreakpointTestRuntime : MonoBehaviour
    {
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.F9)) // F9 누르면 이 줄에서 멈춤 (중단점 설정)
            {
                var _ = 1; // ← 이 줄에 중단점 설정
            }
        }
    }
}
