using UnityEngine;
using UnityEngine.UI;

namespace KeepOnMining
{
    /// <summary>화면에 게임 방법 안내 문구 표시 (선택 사항)</summary>
    public class GameplayHintUI : MonoBehaviour
    {
        [SerializeField] Text hintText;
        [SerializeField] float hideAfterSeconds = 8f;

        void Start()
        {
            if (hintText != null)
				hintText.text = "【 게임 방법 】\n마우스를 바위에 올리면 자동 채굴됩니다.\n바위가 깨지면 광석이 쌓이고, 리소스 패널에서 주괴 제작 → 곡괭이/스킬 강화하세요.";
            if (hideAfterSeconds > 0f)
                Destroy(gameObject, hideAfterSeconds);
        }
    }
}
