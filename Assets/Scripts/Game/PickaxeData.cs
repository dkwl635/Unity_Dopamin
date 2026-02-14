using UnityEngine;

namespace KeepOnMining
{
    [CreateAssetMenu(fileName = "Pickaxe", menuName = "KeepOnMining/Pickaxe Data")]
    public class PickaxeData : ScriptableObject
    {
        public string displayName = "Copper Pickaxe";
        public int tier = 1;
        [Tooltip("채굴 시 적용되는 데미지")]
        public float damage = 10f;
        [Tooltip("채굴 속도 (초당 횟수)")]
        public float attackRate = 1f;
        [Tooltip("제작에 필요한 주괴 타입")]
        public BarType requiredBar;
        [Tooltip("제작에 필요한 주괴 개수")]
        public int requiredBarCount;
    }
}
