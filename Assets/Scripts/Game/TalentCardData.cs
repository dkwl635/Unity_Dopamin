using UnityEngine;

namespace KeepOnMining
{
    [CreateAssetMenu(fileName = "TalentCard", menuName = "KeepOnMining/Talent Card")]
    public class TalentCardData : ScriptableObject
    {
        public string title = "Strong Arm";
        [TextArea(2, 4)]
        public string description = "+10% mining damage.";
        public float damageBonus = 0.1f;   // 0.1 = +10%
        public float rateBonus;
        public float oreDropBonus;
    }
}
