using UnityEngine;

namespace KeepOnMining
{
    /// <summary>현재 장착 곡괭이 + 스킬 트리 보너스 적용</summary>
    public class PickaxeController : MonoBehaviour
    {
        [SerializeField] PickaxeData defaultPickaxe;
        [SerializeField] SkillTreeManager skillTree;
        [SerializeField] TalentCardManager talentCards;

        PickaxeData _currentPickaxe;

        public PickaxeData CurrentPickaxe => _currentPickaxe != null ? _currentPickaxe : defaultPickaxe;

        void Awake()
        {
            if (_currentPickaxe == null && defaultPickaxe != null)
                _currentPickaxe = defaultPickaxe;
            if (skillTree == null) skillTree = FindFirstObjectByType<SkillTreeManager>();
            if (talentCards == null) talentCards = FindFirstObjectByType<TalentCardManager>();
        }

        public void EquipPickaxe(PickaxeData data)
        {
            _currentPickaxe = data;
        }

        public float GetTotalDamage()
        {
            var p = CurrentPickaxe;
            if (p == null) return 10f;
            float mult = skillTree != null ? skillTree.GetDamageMultiplier() : 1f;
            float talentMult = talentCards != null ? talentCards.TotalDamageBonus : 1f;
            return p.damage * mult * talentMult;
        }

        public float GetTotalAttackRate()
        {
            var p = CurrentPickaxe;
            if (p == null) return 1f;
            float mult = skillTree != null ? skillTree.GetAttackRateMultiplier() : 1f;
            float talentMult = talentCards != null ? talentCards.TotalRateBonus : 1f;
            return p.attackRate * mult * talentMult;
        }

        public float GetOreDropMultiplier()
        {
            float tree = skillTree != null ? skillTree.GetOreDropMultiplier() : 1f;
            float talent = talentCards != null ? talentCards.TotalOreDropBonus : 1f;
            return tree * talent;
        }
    }
}
