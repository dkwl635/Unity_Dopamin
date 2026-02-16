#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

namespace KeepOnMining.Editor
{
    /// <summary>KeepOnMining 에디터 메뉴에서 공통으로 사용하는 경로·폰트·UI 생성 헬퍼</summary>
    public static class KeepOnMiningEditorShared
    {
        public const string UIPrefabPath = "Assets/Prefabs/UI";
        public const string TMPFontPathInAssets = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
        public const string TMPFontPathInPackages = "Packages/com.unity.textmeshpro/Resources/Fonts & Materials/LiberationSans SDF.asset";

        public static TMP_FontAsset GetDefaultTMPFont()
        {
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(TMPFontPathInAssets);
            if (font == null) font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(TMPFontPathInPackages);
            return font;
        }

        public static void CreateButtonPrefab(string name)
        {
            var path = UIPrefabPath + "/" + name + ".prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null) return;

            var btn = new GameObject(name);
            var rect = btn.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(160, 30);
            btn.AddComponent<Image>().color = new Color(0.2f, 0.5f, 0.9f);
            btn.AddComponent<Button>();
            var tmp = AddTMPText(btn.transform, "Text", name, 16, Vector2.zero, Vector2.one);
            tmp.alignment = TextAlignmentOptions.Center;

            PrefabUtility.SaveAsPrefabAsset(btn, path);
            Object.DestroyImmediate(btn);
        }

        public static void EnsureUIPrefabDirectory()
        {
            if (!System.IO.Directory.Exists(UIPrefabPath))
                System.IO.Directory.CreateDirectory(UIPrefabPath);
        }

        /// <summary>새 자식 GameObject에 RectTransform + TMP_Text 생성 (anchor 지정)</summary>
        public static TMP_Text AddTMPText(Transform parent, string goName, string content, int fontSize, Vector2 anchorMin, Vector2 anchorMax)
        {
            var go = new GameObject(goName);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = content;
            tmp.fontSize = fontSize;
            tmp.color = Color.white;
            var font = GetDefaultTMPFont();
            if (font != null) tmp.font = font;
            else Debug.LogWarning("[KeepOnMiningEditorShared] TMP default font not found. Assign a font to avoid NullReferenceException.");
            return tmp;
        }

        /// <summary>새 자식 "Text" GameObject에 RectTransform + TMP_Text 생성 (전체 stretch, 정렬 지정)</summary>
        public static TMP_Text AddTMPTextTo(Transform parent, string content, int fontSize, TextAlignmentOptions alignment)
        {
            var go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = content;
            tmp.fontSize = fontSize;
            tmp.color = Color.white;
            tmp.alignment = alignment;
            var font = GetDefaultTMPFont();
            if (font != null) tmp.font = font;
            else Debug.LogWarning("[KeepOnMiningEditorShared] TMP default font not found. Assign a font to avoid NullReferenceException.");
            return tmp;
        }

        /// <summary>기존 GameObject에 RectTransform/TMP_Text 추가 또는 기존 TMP에 내용만 설정 (SetupUIRefrences 스타일)</summary>
        public static TMP_Text AddTMP(GameObject go, string content, int fontSize, TextAlignmentOptions alignment = TextAlignmentOptions.TopLeft)
        {
            var rect = go.GetComponent<RectTransform>();
            if (rect == null) rect = go.AddComponent<RectTransform>();
            var tmp = go.GetComponent<TextMeshProUGUI>();
            if (tmp == null) tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = content;
            tmp.fontSize = fontSize;
            tmp.color = Color.white;
            tmp.alignment = alignment;
            var font = GetDefaultTMPFont();
            if (font != null) tmp.font = font;
            else Debug.LogWarning("[KeepOnMiningEditorShared] TMP default font not found.");
            return tmp;
        }

        /// <summary>새 자식 버튼 GameObject 생성 (Image + Button + TMP 라벨)</summary>
        public static Button AddButton(Transform parent, string goName, string label, Vector2 anchorMin, Vector2 anchorMax)
        {
            var go = new GameObject(goName);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            go.AddComponent<Image>().color = new Color(0.2f, 0.5f, 0.9f);
            var btn = go.AddComponent<Button>();
            AddTMPText(go.transform, "Text", label, 18, Vector2.zero, Vector2.one).alignment = TextAlignmentOptions.Center;
            return btn;
        }
    }
}
#endif
