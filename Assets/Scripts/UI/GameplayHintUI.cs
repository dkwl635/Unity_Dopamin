using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace KeepOnMining
{
    /// <summary>화면에 게임 방법 안내 문구 표시 (선택 사항)</summary>
    public class GameplayHintUI : MonoBehaviour
    {
        [SerializeField] TMP_Text hintText;
        [SerializeField] float hideAfterSeconds = 8f;

        void Start()
        {
            if (hintText != null)
				hintText.text = "How to Play: Hover over rocks to mine. Ores drop; craft bars in the resource panel, then upgrade pickaxe and skills.";
            if (hideAfterSeconds > 0f)
                Destroy(gameObject, hideAfterSeconds);
        }
    }
}
