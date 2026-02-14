using UnityEngine;

namespace KeepOnMining
{
    [CreateAssetMenu(fileName = "SkillNode", menuName = "KeepOnMining/Skill Node")]
    public class SkillNodeData : ScriptableObject
    {
        public string nodeName = "Damage +10%";
        public string description = "Increases mining damage.";
        public BarType costBar = BarType.CopperBar;
        public int costAmount = 5;
        [Header("Effect (multiplier, e.g. 1.1 = +10%)")]
        public float damageMultiplier = 1f;
        public float attackRateMultiplier = 1f;
        public float oreDropMultiplier = 1f;
    }
}
