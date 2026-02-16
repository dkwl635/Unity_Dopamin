#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;

namespace KeepOnMining.Editor
{
    public static class CreateRockPrefab
    {
        [MenuItem("KeepOnMining/Create/Rock Prefab")]
        public static void Create()
        {
            var go = new GameObject("Rock");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
            sr.color = new Color(0.5f, 0.4f, 0.3f);
            var col = go.AddComponent<CircleCollider2D>();
            col.radius = 0.5f;
            go.AddComponent<KeepOnMining.Rock>();

            string path = "Assets/Prefabs";
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
            path = Path.Combine(path, "Rock.prefab");
            PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            AssetDatabase.Refresh();
        }
    }
}
#endif
