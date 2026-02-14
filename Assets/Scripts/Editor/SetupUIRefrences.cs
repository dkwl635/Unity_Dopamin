#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace KeepOnMining.Editor
{
    /// <summary>씬의 UI 패널들에 필요한 프리팹 생성 및 참조 연결</summary>
    public static class SetupUIRefrences
    {
        const string PrefabPath = "Assets/Prefabs/UI";

        [MenuItem("KeepOnMining/Setup Game Session & Result Panel")]
        public static void SetupGameSession()
        {
            var gs = GameObject.Find("GameSystems");
            if (gs == null) { Debug.LogWarning("GameSystems 없음. 먼저 씬에 GameSystems 오브젝트를 만드세요."); return; }
            if (gs.GetComponent<KeepOnMining.GameSessionManager>() == null) gs.AddComponent<KeepOnMining.GameSessionManager>();
            if (gs.GetComponent<KeepOnMining.InventoryManager>() == null) gs.AddComponent<KeepOnMining.InventoryManager>();

            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (canvas == null) return;
            var existing = canvas.transform.Find("ResultPanel");
            if (existing != null) { Debug.Log("ResultPanel 이미 있음."); EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene()); return; }

            var panel = new GameObject("ResultPanel");
            panel.transform.SetParent(canvas.transform, false);
            var rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f); rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero; rect.sizeDelta = new Vector2(400, 300);
            var img = panel.AddComponent<Image>();
            img.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);

            var textGo = new GameObject("ResultText");
            textGo.transform.SetParent(panel.transform, false);
            var tRect = textGo.AddComponent<RectTransform>();
            tRect.anchorMin = new Vector2(0.05f, 0.4f); tRect.anchorMax = new Vector2(0.95f, 0.95f);
            tRect.offsetMin = tRect.offsetMax = Vector2.zero;
            var text = textGo.AddComponent<Text>();
            text.text = "세션 결과";
            text.fontSize = 14;
            text.color = Color.white;

            var btnGo = new GameObject("SaveButton");
            btnGo.transform.SetParent(panel.transform, false);
            var bRect = btnGo.AddComponent<RectTransform>();
            bRect.anchorMin = new Vector2(0.3f, 0.05f); bRect.anchorMax = new Vector2(0.7f, 0.25f);
            bRect.offsetMin = bRect.offsetMax = Vector2.zero;
            btnGo.AddComponent<Image>().color = new Color(0.2f, 0.6f, 0.3f);
            var btn = btnGo.AddComponent<Button>();
            var btnTextGo = new GameObject("Text");
            btnTextGo.transform.SetParent(btnGo.transform, false);
            var btRect = btnTextGo.AddComponent<RectTransform>();
            btRect.anchorMin = Vector2.zero; btRect.anchorMax = Vector2.one; btRect.offsetMin = btRect.offsetMax = Vector2.zero;
            var btnText = btnTextGo.AddComponent<Text>();
            btnText.text = "저장 후 다시 시작";
            btnText.fontSize = 16;
            btnText.alignment = TextAnchor.MiddleCenter;
            btnText.color = Color.white;

            var rp = panel.AddComponent<KeepOnMining.ResultPanelUI>();
            var so = new SerializedObject(rp);
            so.FindProperty("panelRoot").objectReferenceValue = panel;
            so.FindProperty("resultText").objectReferenceValue = text;
            so.FindProperty("saveButton").objectReferenceValue = btn;
            so.ApplyModifiedPropertiesWithoutUndo();

            panel.SetActive(false);
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("[Setup] GameSessionManager, InventoryManager, ResultPanel 추가됨.");
        }

        [MenuItem("KeepOnMining/Setup UI Prefabs & References")]
        public static void Setup()
        {
            if (!System.IO.Directory.Exists(PrefabPath))
                System.IO.Directory.CreateDirectory(PrefabPath);

            CreateButtonPrefab("PickaxeButton");
            CreateButtonPrefab("NodeButton");

            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (canvas == null) return;

            foreach (Transform t in canvas.transform)
            {
                var levelXp = t.GetComponent<KeepOnMining.LevelXPUI>();
                if (levelXp != null) WireLevelXP(levelXp);

                var pickaxe = t.GetComponent<KeepOnMining.PickaxePanelUI>();
                if (pickaxe != null) WirePickaxePanel(pickaxe);

                var skillTree = t.GetComponent<KeepOnMining.SkillTreePanelUI>();
                if (skillTree != null) WireSkillTreePanel(skillTree);

                var talentCard = t.GetComponent<KeepOnMining.TalentCardPanelUI>();
                if (talentCard != null) WireTalentCardPanel(talentCard);

                var hint = t.GetComponent<KeepOnMining.GameplayHintUI>();
                if (hint != null) WireGameplayHint(hint);
            }

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("[SetupUIRefrences] UI prefabs and references applied.");
        }

        static void CreateButtonPrefab(string name)
        {
            var path = $"{PrefabPath}/{name}.prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null) return;

            var btn = new GameObject(name);
            var rect = btn.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(160, 30);
            btn.AddComponent<Image>().color = new Color(0.2f, 0.5f, 0.9f);
            btn.AddComponent<Button>();

            var textGo = new GameObject("Text");
            textGo.transform.SetParent(btn.transform, false);
            var textRect = textGo.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = textRect.offsetMax = Vector2.zero;
            var text = textGo.AddComponent<Text>();
            text.text = name;
            text.fontSize = 14;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;

            PrefabUtility.SaveAsPrefabAsset(btn, path);
            Object.DestroyImmediate(btn);
        }

        static void WireLevelXP(KeepOnMining.LevelXPUI ui)
        {
            var so = new SerializedObject(ui);
            var text = ui.GetComponentInChildren<Text>();
            var slider = ui.GetComponentInChildren<Slider>();
            if (text != null) so.FindProperty("levelText").objectReferenceValue = text;
            if (slider != null) so.FindProperty("xpSlider").objectReferenceValue = slider;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void WirePickaxePanel(KeepOnMining.PickaxePanelUI ui)
        {
            var so = new SerializedObject(ui);
            var container = ui.transform.Find("Container");
            var equippedText = ui.transform.GetComponentInChildren<Text>();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabPath}/PickaxeButton.prefab");
            if (container != null) so.FindProperty("container").objectReferenceValue = container;
            if (equippedText != null) so.FindProperty("equippedText").objectReferenceValue = equippedText;
            if (prefab != null) so.FindProperty("pickaxeButtonPrefab").objectReferenceValue = prefab;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void WireSkillTreePanel(KeepOnMining.SkillTreePanelUI ui)
        {
            var so = new SerializedObject(ui);
            var container = ui.transform.Find("Container");
            var infoText = ui.transform.GetComponentInChildren<Text>();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabPath}/NodeButton.prefab");
            if (container != null) so.FindProperty("container").objectReferenceValue = container;
            if (infoText != null) so.FindProperty("infoText").objectReferenceValue = infoText;
            if (prefab != null) so.FindProperty("nodeButtonPrefab").objectReferenceValue = prefab;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void WireTalentCardPanel(KeepOnMining.TalentCardPanelUI ui)
        {
            var so = new SerializedObject(ui);
            var cardRoot = ui.transform.Find("CardPanelRoot") ?? ui.transform.Find("Panel");
            Text talentText = null;
            Button openBtn = null;
            foreach (Transform c in ui.transform)
            {
                if (c == cardRoot) continue;
                var txt = c.GetComponent<Text>();
                if (txt != null && talentText == null) talentText = txt;
                var btn = c.GetComponent<Button>();
                if (btn != null && openBtn == null) openBtn = btn;
            }
            var buttons = cardRoot != null ? cardRoot.GetComponentsInChildren<Button>() : new Button[0];
            var labels = cardRoot != null ? cardRoot.GetComponentsInChildren<Text>() : new Text[0];

            so.FindProperty("talentPointsText").objectReferenceValue = talentText;
            so.FindProperty("openCardsButton").objectReferenceValue = openBtn;
            so.FindProperty("cardPanelRoot").objectReferenceValue = cardRoot != null ? cardRoot.gameObject : null;
            var btnArr = so.FindProperty("cardButtons");
            btnArr.arraySize = Mathf.Min(3, buttons.Length);
            for (int i = 0; i < btnArr.arraySize; i++)
                btnArr.GetArrayElementAtIndex(i).objectReferenceValue = buttons[i];
            var labelArr = so.FindProperty("cardLabels");
            labelArr.arraySize = Mathf.Min(3, labels.Length);
            for (int i = 0; i < labelArr.arraySize; i++)
                labelArr.GetArrayElementAtIndex(i).objectReferenceValue = labels[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void WireGameplayHint(KeepOnMining.GameplayHintUI ui)
        {
            var so = new SerializedObject(ui);
            var text = ui.GetComponentInChildren<Text>();
            if (text != null) so.FindProperty("hintText").objectReferenceValue = text;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
#endif
