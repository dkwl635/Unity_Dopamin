#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace KeepOnMining.Editor
{
    public static class KeepOnMiningSceneSetup
    {
        [MenuItem("KeepOnMining/Create Demo Scene")]
        public static void CreateDemoScene()
        {
            var scene = EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            var cam = Object.FindFirstObjectByType<Camera>();
            if (cam != null) cam.orthographic = true;

            var eventSystem = Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>();
            if (eventSystem == null)
            {
                var esGo = new GameObject("EventSystem");
                esGo.AddComponent<UnityEngine.EventSystems.EventSystem>();
                esGo.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            var root = new GameObject("GameSystems");
            root.AddComponent<KeepOnMining.GameManager>();
            root.AddComponent<KeepOnMining.ResourceManager>();
            root.AddComponent<KeepOnMining.SkillTreeManager>();
            root.AddComponent<KeepOnMining.CraftingManager>();
            root.AddComponent<KeepOnMining.TalentCardManager>();

            var player = new GameObject("PlayerMiner");
            player.AddComponent<KeepOnMining.PickaxeController>();
            player.AddComponent<KeepOnMining.PlayerMiner>();

            var mineArea = new GameObject("MiningArea");
            mineArea.transform.position = Vector3.zero;
            mineArea.AddComponent<KeepOnMining.MiningArea>();

            var canvasGo = new GameObject("Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasGo.AddComponent<GraphicRaycaster>();

            var panel = new GameObject("ResourcePanel");
            panel.transform.SetParent(canvasGo.transform, false);
            var rp = panel.AddComponent<KeepOnMining.ResourcePanelUI>();
            var textGo = new GameObject("StatusText");
            textGo.transform.SetParent(panel.transform, false);
            var rect = textGo.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1); rect.anchorMax = new Vector2(0, 1); rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(10, -10); rect.sizeDelta = new Vector2(200, 200);
            var statusText = textGo.AddComponent<Text>();
            statusText.fontSize = 14;
            statusText.text = "Ores / Bars";

            var so = new SerializedObject(rp);
            so.FindProperty("statusText").objectReferenceValue = statusText;
            so.ApplyModifiedPropertiesWithoutUndo();

            var hintGo = new GameObject("GameplayHint");
            hintGo.transform.SetParent(canvasGo.transform, false);
            var hintRect = hintGo.AddComponent<RectTransform>();
            hintRect.anchorMin = new Vector2(0.5f, 0.5f); hintRect.anchorMax = new Vector2(0.5f, 0.5f);
            hintRect.anchoredPosition = new Vector2(0, 80); hintRect.sizeDelta = new Vector2(400, 120);
            var hintText = hintGo.AddComponent<Text>();
            hintText.fontSize = 16;
            hintText.alignment = TextAnchor.MiddleCenter;
            hintText.text = "【 게임 방법 】\n마우스를 바위에 올리면 자동 채굴됩니다.";
            var hintUi = hintGo.AddComponent<KeepOnMining.GameplayHintUI>();
            var hintSo = new SerializedObject(hintUi);
            hintSo.FindProperty("hintText").objectReferenceValue = hintText;
            hintSo.FindProperty("hideAfterSeconds").floatValue = 10f;
            hintSo.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveOpenScenes();
        }
    }
}
#endif
