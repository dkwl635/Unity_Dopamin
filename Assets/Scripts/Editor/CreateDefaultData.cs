#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

namespace KeepOnMining.Editor
{
    public static class CreateDefaultData
    {
        [MenuItem("KeepOnMining/Create/Default Pickaxe & Skill Data")]
        public static void Create()
        {
            string path = "Assets/Data";
            if (!System.IO.Directory.Exists(path)) System.IO.Directory.CreateDirectory(path);

            var p1 = ScriptableObject.CreateInstance<KeepOnMining.PickaxeData>();
            p1.displayName = "Copper Pickaxe";
            p1.tier = 1;
            p1.damage = 10f;
            p1.attackRate = 1.2f;
            p1.requiredBar = KeepOnMining.BarType.CopperBar;
            p1.requiredBarCount = 0;
            AssetDatabase.CreateAsset(p1, path + "/Pickaxe_Copper.asset");

            var p2 = ScriptableObject.CreateInstance<KeepOnMining.PickaxeData>();
            p2.displayName = "Iron Pickaxe";
            p2.tier = 2;
            p2.damage = 25f;
            p2.attackRate = 1.5f;
            p2.requiredBar = KeepOnMining.BarType.IronBar;
            p2.requiredBarCount = 5;
            AssetDatabase.CreateAsset(p2, path + "/Pickaxe_Iron.asset");

            var s1 = ScriptableObject.CreateInstance<KeepOnMining.SkillNodeData>();
            s1.nodeName = "Damage +10%";
            s1.description = "Mining damage +10%";
            s1.costBar = KeepOnMining.BarType.CopperBar;
            s1.costAmount = 3;
            s1.damageMultiplier = 1.1f;
            s1.attackRateMultiplier = 1f;
            s1.oreDropMultiplier = 1f;
            AssetDatabase.CreateAsset(s1, path + "/Skill_Damage.asset");

            var t1 = ScriptableObject.CreateInstance<KeepOnMining.TalentCardData>();
            t1.title = "Strong Arm";
            t1.description = "+10% mining damage.";
            t1.damageBonus = 0.1f;
            AssetDatabase.CreateAsset(t1, path + "/Talent_StrongArm.asset");

            var t2 = ScriptableObject.CreateInstance<KeepOnMining.TalentCardData>();
            t2.title = "Quick Swing";
            t2.description = "+10% attack speed.";
            t2.rateBonus = 0.1f;
            AssetDatabase.CreateAsset(t2, path + "/Talent_QuickSwing.asset");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }
}
#endif
