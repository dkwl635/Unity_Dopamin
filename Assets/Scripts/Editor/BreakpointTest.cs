#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

namespace KeepOnMining.Editor
{
    /// <summary>중단점 테스트용 - 이 라인에 중단점을 걸고 메뉴 실행 시 멈추는지 확인</summary>
    public static class BreakpointTest
    {
        /// <summary>개발용: 이 라인에 중단점 걸고 메뉴 실행 시 멈추는지 확인</summary>
        [MenuItem("KeepOnMining/Debug/Test Breakpoint")]
        public static void TestBreakpoint()
        {
            var hit = true; // ← 이 줄에 중단점 설정 후, 메뉴 실행하면 여기서 멈춤
            Debug.Log($"Breakpoint hit: {hit}");
        }
    }
}
#endif
