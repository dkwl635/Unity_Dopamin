#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;

namespace KeepOnMining.Editor
{
    public static class KeepOnMiningSceneSetup
    {
        [MenuItem("KeepOnMining/Create/Demo Scene")]
        public static void CreateDemoScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            var cam = Object.FindFirstObjectByType<Camera>();
            if (cam != null) cam.orthographic = true;

            var eventSystem = Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>();
            if (eventSystem == null)
            {
                var esGo = new GameObject("EventSystem");
                esGo.AddComponent<UnityEngine.EventSystems.EventSystem>();
                esGo.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            // ----- GameSystems (all managers) -----
            var root = new GameObject("GameSystems");
            root.AddComponent<KeepOnMining.GameManager>();
            root.AddComponent<KeepOnMining.ResourceManager>();
            root.AddComponent<KeepOnMining.GameSessionManager>();
            root.AddComponent<KeepOnMining.InventoryManager>();
            root.AddComponent<KeepOnMining.SkillTreeManager>();
            root.AddComponent<KeepOnMining.CraftingManager>();
            root.AddComponent<KeepOnMining.TalentCardManager>();

            // ----- Player -----
            var player = new GameObject("PlayerMiner");
            player.AddComponent<KeepOnMining.PickaxeController>();
            player.AddComponent<KeepOnMining.PlayerMiner>();

            var mineArea = new GameObject("MiningArea");
            mineArea.transform.position = Vector3.zero;
            mineArea.AddComponent<KeepOnMining.MiningArea>();

            // ----- Canvas -----
            var canvasGo = new GameObject("Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            EnsureUIPrefabs();

            // ----- 1. PreparationPanel (준비 단계: 게임 시작 버튼 + 인벤토리) -----
            var prepPanel = CreateUIPanel(canvasGo.transform, "PreparationPanel", new Vector2(0.5f, 0.5f), new Vector2(420, 320));
            KeepOnMiningEditorShared.AddTMPText(prepPanel.transform, "Title", "Preparation", 24, new Vector2(0.05f, 0.85f), new Vector2(0.95f, 0.98f));
            var prepInvText = KeepOnMiningEditorShared.AddTMPText(prepPanel.transform, "InventorySummary", "Inventory (empty)", 18, new Vector2(0.05f, 0.35f), new Vector2(0.95f, 0.8f));
            var prepBtn = KeepOnMiningEditorShared.AddButton(prepPanel.transform, "GameStartButton", "Start Game", new Vector2(0.25f, 0.05f), new Vector2(0.75f, 0.28f));
            var prepUi = prepPanel.AddComponent<KeepOnMining.PreparationPanelUI>();
            SetSerialized(ref prepUi, ("panelRoot", prepPanel), ("gameStartButton", prepBtn), ("inventorySummaryText", prepInvText));

            // ----- 2. ResourcePanel (광석/주괴) -----
            var resPanel = new GameObject("ResourcePanel");
            resPanel.transform.SetParent(canvasGo.transform, false);
            var resRect = resPanel.AddComponent<RectTransform>();
            resRect.anchorMin = new Vector2(0, 1); resRect.anchorMax = new Vector2(0, 1); resRect.pivot = new Vector2(0, 1);
            resRect.anchoredPosition = new Vector2(10, -10); resRect.sizeDelta = new Vector2(220, 220);
            var resStatusText = KeepOnMiningEditorShared.AddTMPText(resPanel.transform, "StatusText", "Ores / Bars", 18, Vector2.zero, Vector2.one);
            resRect = resStatusText.GetComponent<RectTransform>();
            resRect.anchorMin = Vector2.zero; resRect.anchorMax = Vector2.one; resRect.offsetMin = resRect.offsetMax = Vector2.zero;
            var rp = resPanel.AddComponent<KeepOnMining.ResourcePanelUI>();
            SetSerialized(ref rp, ("statusText", resStatusText));

            // ----- 3. SessionTimer -----
            var timerGo = new GameObject("SessionTimer");
            timerGo.transform.SetParent(canvasGo.transform, false);
            var timerRect = timerGo.AddComponent<RectTransform>();
            timerRect.anchorMin = new Vector2(0.5f, 1); timerRect.anchorMax = new Vector2(0.5f, 1); timerRect.pivot = new Vector2(0.5f, 1);
            timerRect.anchoredPosition = new Vector2(0, -10); timerRect.sizeDelta = new Vector2(200, 28);
            var timerText = KeepOnMiningEditorShared.AddTMPTextTo(timerGo.transform, "60s left", 20, TextAlignmentOptions.Center);
            var sessionTimerUi = timerGo.AddComponent<KeepOnMining.SessionTimerUI>();
            SetSerialized(ref sessionTimerUi, ("timerText", timerText));

            // ----- 4. LevelXPUI -----
            var levelXpGo = new GameObject("LevelXP");
            levelXpGo.transform.SetParent(canvasGo.transform, false);
            var lxRect = levelXpGo.AddComponent<RectTransform>();
            lxRect.anchorMin = new Vector2(0, 1); lxRect.anchorMax = new Vector2(0, 1); lxRect.pivot = new Vector2(0, 1);
            lxRect.anchoredPosition = new Vector2(240, -10); lxRect.sizeDelta = new Vector2(180, 40);
            var levelText = KeepOnMiningEditorShared.AddTMPText(levelXpGo.transform, "LevelText", "Level 1", 18, new Vector2(0, 0.5f), new Vector2(0.5f, 1f));
            var sliderGo = new GameObject("XPSlider");
            sliderGo.transform.SetParent(levelXpGo.transform, false);
            var slRect = sliderGo.AddComponent<RectTransform>();
            slRect.anchorMin = new Vector2(0.5f, 0); slRect.anchorMax = new Vector2(1f, 0.5f); slRect.offsetMin = slRect.offsetMax = Vector2.zero;
            var slider = sliderGo.AddComponent<Slider>();
            slider.minValue = 0; slider.maxValue = 10; slider.value = 0;
            var fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(sliderGo.transform, false);
            var fillRect = fillArea.AddComponent<RectTransform>();
            fillRect.anchorMin = new Vector2(0, 0.25f); fillRect.anchorMax = new Vector2(1, 0.75f); fillRect.offsetMin = new Vector2(5, 0); fillRect.offsetMax = new Vector2(-5, 0);
            var fillGo = new GameObject("Fill");
            fillGo.transform.SetParent(fillArea.transform, false);
            var fill = fillGo.AddComponent<RectTransform>();
            fill.anchorMin = Vector2.zero; fill.anchorMax = Vector2.one; fill.offsetMin = fill.offsetMax = Vector2.zero;
            fillGo.AddComponent<Image>().color = new Color(0.2f, 0.8f, 0.3f);
            slider.fillRect = fill;
            var lxUi = levelXpGo.AddComponent<KeepOnMining.LevelXPUI>();
            SetSerialized(ref lxUi, ("levelText", levelText), ("xpSlider", slider));

            // ----- 5. ResultPanel -----
            var resultPanel = CreateUIPanel(canvasGo.transform, "ResultPanel", new Vector2(0.5f, 0.5f), new Vector2(400, 300));
            var resultText = KeepOnMiningEditorShared.AddTMPText(resultPanel.transform, "ResultText", "Session Result", 18, new Vector2(0.05f, 0.4f), new Vector2(0.95f, 0.95f));
            var saveBtn = KeepOnMiningEditorShared.AddButton(resultPanel.transform, "SaveButton", "Save & Return", new Vector2(0.3f, 0.05f), new Vector2(0.7f, 0.25f));
            var resultUi = resultPanel.AddComponent<KeepOnMining.ResultPanelUI>();
            SetSerialized(ref resultUi, ("panelRoot", resultPanel), ("resultText", resultText), ("saveButton", saveBtn));
            resultPanel.SetActive(false);

            // ----- 6. PickaxePanel (준비 단계에서만 표시) -----
            var pickaxePanel = new GameObject("PickaxePanel");
            pickaxePanel.transform.SetParent(canvasGo.transform, false);
            var pxRect = pickaxePanel.AddComponent<RectTransform>();
            pxRect.anchorMin = new Vector2(1, 0.5f); pxRect.anchorMax = new Vector2(1, 0.5f); pxRect.pivot = new Vector2(1, 0.5f);
            pxRect.anchoredPosition = new Vector2(-20, 0); pxRect.sizeDelta = new Vector2(200, 250);
            var pxBg = pickaxePanel.AddComponent<Image>();
            pxBg.color = new Color(0.15f, 0.15f, 0.2f, 0.9f);
            var container = new GameObject("Container");
            container.transform.SetParent(pickaxePanel.transform, false);
            var cRect = container.AddComponent<RectTransform>();
            cRect.anchorMin = new Vector2(0, 0.2f); cRect.anchorMax = new Vector2(1, 1); cRect.offsetMin = new Vector2(10, 10); cRect.offsetMax = new Vector2(-10, -10);
            var equippedText = KeepOnMiningEditorShared.AddTMPText(pickaxePanel.transform, "EquippedText", "Equipped: (none)", 16, new Vector2(0, 0.05f), new Vector2(1, 0.18f));
            var pickaxeUi = pickaxePanel.AddComponent<KeepOnMining.PickaxePanelUI>();
            var pickaxePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(KeepOnMiningEditorShared.UIPrefabPath + "/PickaxeButton.prefab");
            SetSerialized(ref pickaxeUi, ("pickaxeButtonPrefab", pickaxePrefab), ("container", container.transform), ("equippedText", equippedText));

            // ----- 7. SkillTreePanel -----
            var skillPanel = new GameObject("SkillTreePanel");
            skillPanel.transform.SetParent(canvasGo.transform, false);
            var skRect = skillPanel.AddComponent<RectTransform>();
            skRect.anchorMin = new Vector2(0, 0.5f); skRect.anchorMax = new Vector2(0, 0.5f); skRect.pivot = new Vector2(0, 0.5f);
            skRect.anchoredPosition = new Vector2(20, 0); skRect.sizeDelta = new Vector2(200, 250);
            skillPanel.AddComponent<Image>().color = new Color(0.15f, 0.15f, 0.2f, 0.9f);
            var skContainer = new GameObject("Container");
            skContainer.transform.SetParent(skillPanel.transform, false);
            var skcRect = skContainer.AddComponent<RectTransform>();
            skcRect.anchorMin = new Vector2(0, 0.2f); skcRect.anchorMax = new Vector2(1, 1); skcRect.offsetMin = new Vector2(10, 10); skcRect.offsetMax = new Vector2(-10, -10);
            var skInfoText = KeepOnMiningEditorShared.AddTMPText(skillPanel.transform, "InfoText", "Damage x1.00 | Rate x1.00 | Ore x1.00", 14, new Vector2(0, 0.05f), new Vector2(1, 0.18f));
            var skillUi = skillPanel.AddComponent<KeepOnMining.SkillTreePanelUI>();
            var nodePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(KeepOnMiningEditorShared.UIPrefabPath + "/NodeButton.prefab");
            SetSerialized(ref skillUi, ("nodeButtonPrefab", nodePrefab), ("container", skContainer.transform), ("infoText", skInfoText));

            // ----- 8. TalentCardPanel -----
            var talentGo = new GameObject("TalentCardPanel");
            talentGo.transform.SetParent(canvasGo.transform, false);
            var tcRect = talentGo.AddComponent<RectTransform>();
            tcRect.anchorMin = new Vector2(0.5f, 0); tcRect.anchorMax = new Vector2(0.5f, 0); tcRect.pivot = new Vector2(0.5f, 0);
            tcRect.anchoredPosition = new Vector2(0, 20); tcRect.sizeDelta = new Vector2(400, 60);
            var talentPointsText = KeepOnMiningEditorShared.AddTMPText(talentGo.transform, "TalentPointsText", "Talent: 0 | Lv 1", 18, new Vector2(0, 0), new Vector2(0.5f, 1f));
            var openCardsBtn = KeepOnMiningEditorShared.AddButton(talentGo.transform, "OpenCardsButton", "Open Cards", new Vector2(0.5f, 0), new Vector2(1f, 1f));
            var cardPanelRoot = new GameObject("CardPanelRoot");
            cardPanelRoot.transform.SetParent(talentGo.transform, false);
            var cprRect = cardPanelRoot.AddComponent<RectTransform>();
            cprRect.anchorMin = new Vector2(0.5f, 0.5f); cprRect.anchorMax = new Vector2(0.5f, 0.5f);
            cprRect.anchoredPosition = Vector2.zero; cprRect.sizeDelta = new Vector2(500, 180);
            cardPanelRoot.AddComponent<Image>().color = new Color(0.1f, 0.1f, 0.15f, 0.98f);
            Button[] cardBtns = new Button[3];
            TMP_Text[] cardLbls = new TMP_Text[3];
            for (int i = 0; i < 3; i++)
            {
                var cardBtn = KeepOnMiningEditorShared.AddButton(cardPanelRoot.transform, "Card" + i, "Card " + (i + 1), new Vector2(0.05f + i * 0.3f, 0.1f), new Vector2(0.28f + i * 0.3f, 0.9f));
                var lbl = KeepOnMiningEditorShared.AddTMPText(cardBtn.transform, "Label", "Select", 16, Vector2.zero, Vector2.one);
                cardBtns[i] = cardBtn;
                cardLbls[i] = lbl;
            }
            cardPanelRoot.SetActive(false);
            var talentUi = talentGo.AddComponent<KeepOnMining.TalentCardPanelUI>();
            var so = new SerializedObject(talentUi);
            so.FindProperty("talentPointsText").objectReferenceValue = talentPointsText;
            so.FindProperty("openCardsButton").objectReferenceValue = openCardsBtn;
            so.FindProperty("cardPanelRoot").objectReferenceValue = cardPanelRoot;
            var arr = so.FindProperty("cardButtons");
            arr.arraySize = 3;
            for (int i = 0; i < 3; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = cardBtns[i];
            arr = so.FindProperty("cardLabels");
            arr.arraySize = 3;
            for (int i = 0; i < 3; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = cardLbls[i];
            so.ApplyModifiedPropertiesWithoutUndo();

            // ----- 9. ActiveTalentsView (현재 발동 중인 탤런트 보기, 별도 패널) -----
            var activeTalentsRoot = new GameObject("ActiveTalentsView");
            activeTalentsRoot.transform.SetParent(canvasGo.transform, false);
            var atRootRect = activeTalentsRoot.AddComponent<RectTransform>();
            atRootRect.anchorMin = new Vector2(0.5f, 0); atRootRect.anchorMax = new Vector2(0.5f, 0); atRootRect.pivot = new Vector2(0.5f, 0);
            atRootRect.anchoredPosition = new Vector2(-220, 90); atRootRect.sizeDelta = new Vector2(180, 36);
            var viewTalentsBtn = KeepOnMiningEditorShared.AddButton(activeTalentsRoot.transform, "ViewTalentsButton", "Current Talents", new Vector2(0, 0), new Vector2(1, 1));
            var activeTalentsPanel = CreateUIPanel(canvasGo.transform, "ActiveTalentsPanel", new Vector2(0.5f, 0.5f), new Vector2(420, 360));
            KeepOnMiningEditorShared.AddTMPText(activeTalentsPanel.transform, "Title", "Current Talents", 22, new Vector2(0.05f, 0.88f), new Vector2(0.95f, 0.98f));
            var atContentGo = new GameObject("ContentText");
            atContentGo.transform.SetParent(activeTalentsPanel.transform, false);
            var atContentRect = atContentGo.AddComponent<RectTransform>();
            atContentRect.anchorMin = new Vector2(0.05f, 0.2f); atContentRect.anchorMax = new Vector2(0.95f, 0.82f); atContentRect.offsetMin = atContentRect.offsetMax = Vector2.zero;
            var atContentText = KeepOnMiningEditorShared.AddTMPText(atContentGo.transform, "Text", "No talents yet.", 16, Vector2.zero, Vector2.one);
            var atCloseBtn = KeepOnMiningEditorShared.AddButton(activeTalentsPanel.transform, "CloseButton", "Close", new Vector2(0.35f, 0.02f), new Vector2(0.65f, 0.15f));
            activeTalentsPanel.SetActive(false);
            var talentPanelUi = talentGo.GetComponent<KeepOnMining.TalentCardPanelUI>();
            if (talentPanelUi != null)
            {
                var atSo = new SerializedObject(talentPanelUi);
                atSo.FindProperty("currentTalentsViewRoot").objectReferenceValue = activeTalentsPanel;
                atSo.FindProperty("openCurrentTalentsViewButton").objectReferenceValue = viewTalentsBtn;
                atSo.FindProperty("closeCurrentTalentsViewButton").objectReferenceValue = atCloseBtn;
                atSo.FindProperty("currentTalentsContentText").objectReferenceValue = atContentText;
                atSo.ApplyModifiedPropertiesWithoutUndo();
            }

            // ----- 10. GameplayHint -----
            var hintGo = new GameObject("GameplayHint");
            hintGo.transform.SetParent(canvasGo.transform, false);
            var hintRect = hintGo.AddComponent<RectTransform>();
            hintRect.anchorMin = new Vector2(0.5f, 0.5f); hintRect.anchorMax = new Vector2(0.5f, 0.5f);
            hintRect.anchoredPosition = new Vector2(0, 80); hintRect.sizeDelta = new Vector2(400, 120);
            var hintText = KeepOnMiningEditorShared.AddTMPTextTo(hintGo.transform, "How to Play: Hover over rocks to mine. On level up, choose an upgrade card.", 20, TextAlignmentOptions.Center);
            var hintUi = hintGo.AddComponent<KeepOnMining.GameplayHintUI>();
            SetSerialized(ref hintUi, ("hintText", hintText), ("hideAfterSeconds", 10f));

            EditorSceneManager.SaveOpenScenes();
            Debug.Log("[KeepOnMining] Demo scene created. Add Rock prefabs via KeepOnMining > Create Rock Prefab, then assign Data assets to GameSystems / PlayerMiner.");
        }

        static void EnsureUIPrefabs()
        {
            KeepOnMiningEditorShared.EnsureUIPrefabDirectory();
            KeepOnMiningEditorShared.CreateButtonPrefab("PickaxeButton");
            KeepOnMiningEditorShared.CreateButtonPrefab("NodeButton");
        }

        static GameObject CreateUIPanel(Transform parent, string name, Vector2 anchorCenter, Vector2 sizeDelta)
        {
            var panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            var rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = anchorCenter; rect.anchorMax = anchorCenter; rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero; rect.sizeDelta = sizeDelta;
            panel.AddComponent<Image>().color = new Color(0.12f, 0.12f, 0.18f, 0.95f);
            return panel;
        }

        static void SetSerialized<T>(ref T component, params (string propertyName, object value)[] pairs) where T : UnityEngine.Component
        {
            var so = new SerializedObject(component);
            foreach (var (name, value) in pairs)
            {
                var prop = so.FindProperty(name);
                if (prop == null) continue;
                if (value is UnityEngine.Object uo)
                    prop.objectReferenceValue = uo;
                else if (value is float f)
                    prop.floatValue = f;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
#endif
