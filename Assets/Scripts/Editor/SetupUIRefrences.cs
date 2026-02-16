#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;

namespace KeepOnMining.Editor
{
    /// <summary>씬의 UI 패널들에 필요한 프리팹 생성 및 참조 연결</summary>
    public static class SetupUIRefrences
    {
        [MenuItem("KeepOnMining/Setup/Game Session & Result Panel")]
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
            var text = KeepOnMiningEditorShared.AddTMP(textGo, "Session Result", 18);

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
            KeepOnMiningEditorShared.AddTMP(btnTextGo, "Save & Return", 18, TextAlignmentOptions.Center);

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

        [MenuItem("KeepOnMining/Setup/Preparation Panel")]
        public static void SetupPreparationPanel()
        {
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (canvas == null) { Debug.LogWarning("Canvas 없음."); return; }
            if (canvas.transform.Find("PreparationPanel") != null) { Debug.Log("PreparationPanel 이미 있음."); return; }

            var panel = new GameObject("PreparationPanel");
            panel.transform.SetParent(canvas.transform, false);
            var rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f); rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero; rect.sizeDelta = new Vector2(420, 320);
            panel.AddComponent<Image>().color = new Color(0.12f, 0.12f, 0.18f, 0.95f);

            var title = new GameObject("Title");
            title.transform.SetParent(panel.transform, false);
            var tRect = title.AddComponent<RectTransform>();
            tRect.anchorMin = new Vector2(0.05f, 0.85f); tRect.anchorMax = new Vector2(0.95f, 0.98f); tRect.offsetMin = tRect.offsetMax = Vector2.zero;
            KeepOnMiningEditorShared.AddTMP(title, "Preparation", 24);

            var invGo = new GameObject("InventorySummary");
            invGo.transform.SetParent(panel.transform, false);
            var iRect = invGo.AddComponent<RectTransform>();
            iRect.anchorMin = new Vector2(0.05f, 0.35f); iRect.anchorMax = new Vector2(0.95f, 0.8f); iRect.offsetMin = iRect.offsetMax = Vector2.zero;
            var invText = KeepOnMiningEditorShared.AddTMP(invGo, "Inventory (empty)", 18);

            var btnGo = new GameObject("GameStartButton");
            btnGo.transform.SetParent(panel.transform, false);
            var bRect = btnGo.AddComponent<RectTransform>();
            bRect.anchorMin = new Vector2(0.25f, 0.05f); bRect.anchorMax = new Vector2(0.75f, 0.28f); bRect.offsetMin = bRect.offsetMax = Vector2.zero;
            btnGo.AddComponent<Image>().color = new Color(0.2f, 0.6f, 0.3f);
            var btn = btnGo.AddComponent<Button>();
            var btnTextGo = new GameObject("Text");
            btnTextGo.transform.SetParent(btnGo.transform, false);
            var btRect = btnTextGo.AddComponent<RectTransform>();
            btRect.anchorMin = Vector2.zero; btRect.anchorMax = Vector2.one; btRect.offsetMin = btRect.offsetMax = Vector2.zero;
            KeepOnMiningEditorShared.AddTMP(btnTextGo, "Start Game", 18, TextAlignmentOptions.Center);

            var prepUi = panel.AddComponent<KeepOnMining.PreparationPanelUI>();
            var so = new SerializedObject(prepUi);
            so.FindProperty("panelRoot").objectReferenceValue = panel;
            so.FindProperty("gameStartButton").objectReferenceValue = btn;
            so.FindProperty("inventorySummaryText").objectReferenceValue = invText;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("[Setup] PreparationPanel 추가됨.");
        }

        [MenuItem("KeepOnMining/Setup/UI Prefabs & References")]
        public static void Setup()
        {
            KeepOnMiningEditorShared.EnsureUIPrefabDirectory();
            KeepOnMiningEditorShared.CreateButtonPrefab("PickaxeButton");
            KeepOnMiningEditorShared.CreateButtonPrefab("NodeButton");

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

                var prep = t.GetComponent<KeepOnMining.PreparationPanelUI>();
                if (prep != null) WirePreparationPanel(prep);
            }

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("[SetupUIRefrences] UI prefabs and references applied.");
        }

        static void WireLevelXP(KeepOnMining.LevelXPUI ui)
        {
            var so = new SerializedObject(ui);
            var text = ui.transform.Find("LevelText")?.GetComponent<TMP_Text>();
            var slider = ui.GetComponentInChildren<Slider>();
            if (text != null) so.FindProperty("levelText").objectReferenceValue = text;
            if (slider != null) so.FindProperty("xpSlider").objectReferenceValue = slider;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void WirePickaxePanel(KeepOnMining.PickaxePanelUI ui)
        {
            var so = new SerializedObject(ui);
            var container = ui.transform.Find("Container");
            var equippedText = ui.transform.Find("EquippedText")?.GetComponent<TMP_Text>();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{KeepOnMiningEditorShared.UIPrefabPath}/PickaxeButton.prefab");
            if (container != null) so.FindProperty("container").objectReferenceValue = container;
            if (equippedText != null) so.FindProperty("equippedText").objectReferenceValue = equippedText;
            if (prefab != null) so.FindProperty("pickaxeButtonPrefab").objectReferenceValue = prefab;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void WireSkillTreePanel(KeepOnMining.SkillTreePanelUI ui)
        {
            var so = new SerializedObject(ui);
            var container = ui.transform.Find("Container");
            var infoText = ui.transform.Find("InfoText")?.GetComponent<TMP_Text>();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{KeepOnMiningEditorShared.UIPrefabPath}/NodeButton.prefab");
            if (container != null) so.FindProperty("container").objectReferenceValue = container;
            if (infoText != null) so.FindProperty("infoText").objectReferenceValue = infoText;
            if (prefab != null) so.FindProperty("nodeButtonPrefab").objectReferenceValue = prefab;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void WireTalentCardPanel(KeepOnMining.TalentCardPanelUI ui)
        {
            var so = new SerializedObject(ui);
            var cardRoot = ui.transform.Find("CardPanelRoot") ?? ui.transform.Find("Panel");
            TMP_Text talentText = null;
            Button openBtn = null;
            foreach (Transform c in ui.transform)
            {
                if (c == cardRoot) continue;
                var txt = c.GetComponent<TMP_Text>();
                if (txt != null && talentText == null) talentText = txt;
                var btn = c.GetComponent<Button>();
                if (btn != null && openBtn == null) openBtn = btn;
            }
            var buttons = cardRoot != null ? cardRoot.GetComponentsInChildren<Button>() : new Button[0];
            var labels = cardRoot != null ? cardRoot.GetComponentsInChildren<TMP_Text>() : new TMP_Text[0];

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
            var text = ui.GetComponentInChildren<TMP_Text>();
            if (text != null) so.FindProperty("hintText").objectReferenceValue = text;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void WirePreparationPanel(KeepOnMining.PreparationPanelUI ui)
        {
            var so = new SerializedObject(ui);
            if (so.FindProperty("panelRoot").objectReferenceValue == null)
                so.FindProperty("panelRoot").objectReferenceValue = ui.gameObject;
            var startBtn = ui.transform.Find("GameStartButton")?.GetComponent<Button>();
            var invText = ui.transform.Find("InventorySummary")?.GetComponent<TMP_Text>();
            if (startBtn != null) so.FindProperty("gameStartButton").objectReferenceValue = startBtn;
            if (invText != null) so.FindProperty("inventorySummaryText").objectReferenceValue = invText;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        [MenuItem("KeepOnMining/Setup/Fix TMP Missing Font (current scene)")]
        public static void FixTMPMissingFont()
        {
            var font = KeepOnMiningEditorShared.GetDefaultTMPFont();
            if (font == null)
            {
                Debug.LogError("[FixTMPMissingFont] No TMP font found at Assets/TextMesh Pro/... or Packages. Import TMP or add LiberationSans SDF.");
                return;
            }
            int count = 0;
            foreach (var root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
            {
                foreach (var tmp in root.GetComponentsInChildren<TMP_Text>(true))
                {
                    if (tmp.font == null)
                    {
                        tmp.font = font;
                        count++;
                        EditorUtility.SetDirty(tmp);
                    }
                }
            }
            if (count > 0)
                EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log($"[FixTMPMissingFont] Assigned font to {count} TMP_Text component(s). Save scene to keep changes.");
        }

        [MenuItem("KeepOnMining/Setup/Set All UI Text to English (current scene)")]
        public static void SetAllUITextToEnglish()
        {
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (canvas == null) { Debug.LogWarning("Canvas not found in scene."); return; }

            int count = 0;
            foreach (var tmp in canvas.GetComponentsInChildren<TMP_Text>(true))
            {
                var path = GetPath(tmp.transform, canvas.transform);
                var goName = tmp.gameObject.name;

                if (path.Contains("PreparationPanel"))
                {
                    if (goName == "Title") { tmp.text = "Preparation"; count++; }
                    else if (goName == "InventorySummary") { tmp.text = "Inventory (empty)"; count++; }
                    else if (path.Contains("GameStartButton") && goName == "Text") { tmp.text = "Start Game"; count++; }
                }
                else if (path.Contains("SessionTimer")) { tmp.text = "60s left"; count++; }
                else if (path.Contains("ResultPanel"))
                {
                    if (goName == "ResultText") { tmp.text = "Session Result"; count++; }
                    else if (path.Contains("SaveButton") && goName == "Text") { tmp.text = "Save & Return"; count++; }
                }
                else if (path.Contains("ResourcePanel") && goName == "StatusText") { tmp.text = "=== Ores (this session) ===\nCopper: 0\nIron: 0\nSilver: 0\nGold: 0\nDiamond: 0"; count++; }
                else if (path.Contains("LevelXP") && goName == "LevelText") { tmp.text = "Level 1"; count++; }
                else if (path.Contains("PickaxePanel") && goName == "EquippedText") { tmp.text = "Equipped: (none)"; count++; }
                else if (path.Contains("SkillTreePanel") && goName == "InfoText") { tmp.text = "Damage x1.00 | Rate x1.00 | Ore x1.00"; count++; }
                else if (path.Contains("TalentCardPanel"))
                {
                    if (goName == "TalentPointsText") { tmp.text = "Talent: 0 | Lv 1"; count++; }
                    else if (path.Contains("OpenCardsButton") && goName == "Text") { tmp.text = "Open Cards"; count++; }
                    else if (path.Contains("CardPanelRoot") && goName == "Label") { tmp.text = "Select"; count++; }
                }
                else if (path.Contains("GameplayHint")) { tmp.text = "How to Play: Hover over rocks to mine. On level up, choose an upgrade card."; count++; }
            }

            foreach (var legacy in canvas.GetComponentsInChildren<Text>(true))
            {
                var path = GetPath(legacy.transform, canvas.transform);
                var goName = legacy.gameObject.name;
                if (path.Contains("PreparationPanel") && goName == "Title") { legacy.text = "Preparation"; count++; }
                else if (path.Contains("PreparationPanel") && goName == "InventorySummary") { legacy.text = "Inventory (empty)"; count++; }
                else if (path.Contains("GameStartButton") && goName == "Text") { legacy.text = "Start Game"; count++; }
                else if (path.Contains("ResultText")) { legacy.text = "Session Result"; count++; }
                else if (path.Contains("SaveButton") && goName == "Text") { legacy.text = "Save & Return"; count++; }
            }

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log($"[SetAllUITextToEnglish] Updated {count} text component(s). Save scene to keep changes.");
        }

        static string GetPath(Transform t, Transform root)
        {
            var sb = new System.Text.StringBuilder();
            while (t != null && t != root) { sb.Insert(0, t.name); sb.Insert(0, "/"); t = t.parent; }
            return sb.Length > 0 ? sb.ToString(1, sb.Length - 1) : "";
        }
    }
}
#endif
