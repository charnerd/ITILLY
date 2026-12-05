#if UNITY_EDITOR
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menu: Like Like Love > ...
// Builds and wires the menu scenes and applies fixes, using Unity's own APIs.
// Safe to run more than once: it reuses objects that already exist (matched by name).
public static class LikeLoveBuilder
{
    const string LevelKitPath = "Assets/Prefabs/LevelKit.prefab";
    const string Level1Path = "Assets/Scenes/Level1_FirstGlance.unity";
    const string MainMenuPath = "Assets/Scenes/MainMenu.unity";
    const string CharacterSelectPath = "Assets/Scenes/CharacterSelect.unity";
    const string EndingPath = "Assets/Scenes/Ending.unity";

    static readonly Color PanelColor = new Color(0f, 0f, 0f, 0.8f);
    static readonly Color BackgroundPink = new Color(1f, 0.84f, 0.9f, 1f);

    // =====================================================================
    // Step 4A: fix Level 1 + finish the Main Menu
    // =====================================================================

    [MenuItem("Like Like Love/Step 4A - Fix Level 1 and Finish Main Menu")]
    public static void Step4A()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        FixLevelKitPrefab();
        FixLevel1Scene();
        BuildMainMenu();

        EditorUtility.DisplayDialog("Like Like Love",
            "Step 4A done.\n\n- Level 1 fixes applied\n- Main Menu finished and wired\n\nPress Play in MainMenu to test.", "OK");
    }

    static void FixLevelKitPrefab()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(LevelKitPath);
        try
        {
            Transform t = root.transform;

            // 1. The attraction bar was never connected, so it couldn't move.
            AttractionMeter meter = Get<AttractionMeter>(t, "AttractionMeter");
            Slider slider = Get<Slider>(t, "Canvas/AttractionBar");
            if (meter != null && slider != null)
            {
                SetRef(meter, "meterSlider", slider);
                slider.interactable = false;
                slider.transition = Selectable.Transition.None;
            }

            // 2. Choice buttons were squeezed into a 100px-wide column.
            RectTransform choices = t.Find("Canvas/DialoguePanel/Choices") as RectTransform;
            if (choices != null)
            {
                choices.sizeDelta = new Vector2(1000f, 220f);
                VerticalLayoutGroup vlg = GetOrAdd<VerticalLayoutGroup>(choices.gameObject);
                vlg.spacing = 10f;
                vlg.childAlignment = TextAnchor.LowerCenter;
                vlg.childControlWidth = true;
                vlg.childControlHeight = true;
                vlg.childForceExpandWidth = true;
                vlg.childForceExpandHeight = false;

                foreach (Transform child in choices)
                {
                    LayoutElement le = GetOrAdd<LayoutElement>(child.gameObject);
                    le.minHeight = 60f;
                    le.preferredHeight = 60f;
                    TextMeshProUGUI label = child.GetComponentInChildren<TextMeshProUGUI>(true);
                    if (label != null) label.fontSize = 26f;
                }
            }

            // 3. Player never sleeps, so hazards always register (applies to every level now).
            Rigidbody2D rb = Get<Rigidbody2D>(t, "Player");
            if (rb != null) rb.sleepMode = RigidbodySleepMode2D.NeverSleep;

            // 4. Bigger end-screen / pause buttons and readable panels.
            foreach (string panelPath in new[] { "Canvas/LevelCompletePanel", "Canvas/LevelFailedPanel", "Canvas/PausePanel" })
            {
                Transform panel = t.Find(panelPath);
                if (panel == null) continue;
                DarkenIfDefault(panel.GetComponent<Image>());

                foreach (Button b in panel.GetComponentsInChildren<Button>(true))
                {
                    RectTransform rt = (RectTransform)b.transform;
                    rt.sizeDelta = new Vector2(320f, 64f);
                    TextMeshProUGUI label = b.GetComponentInChildren<TextMeshProUGUI>(true);
                    if (label != null) label.fontSize = 28f;
                }
            }

            // Pause buttons were 40px apart; with 64px-tall buttons, space them out.
            string[] pauseButtons = { "Resume", "Save", "Restart", "Main Menu" };
            for (int i = 0; i < pauseButtons.Length; i++)
            {
                RectTransform rt = t.Find("Canvas/PausePanel/" + pauseButtons[i]) as RectTransform;
                if (rt != null) rt.anchoredPosition = new Vector2(0f, 20f - i * 80f);
            }
            RectTransform paused = t.Find("Canvas/PausePanel/Paused") as RectTransform;
            if (paused != null)
            {
                paused.anchoredPosition = new Vector2(0f, 130f);
                paused.sizeDelta = new Vector2(600f, 80f);
                StyleText(paused.GetComponent<TextMeshProUGUI>(), null, 56f);
            }

            RectTransform failed = t.Find("Canvas/LevelFailedPanel/FailedReason") as RectTransform;
            if (failed != null)
            {
                failed.anchoredPosition = new Vector2(0f, 100f);
                failed.sizeDelta = new Vector2(1200f, 200f);
                StyleText(failed.GetComponent<TextMeshProUGUI>(), null, 40f);
            }

            foreach (string p in new[] { "Canvas/DialoguePanel", "Canvas/PromptPanel", "Canvas/Toast" })
            {
                Transform panel = t.Find(p);
                if (panel != null) DarkenIfDefault(panel.GetComponent<Image>());
            }

            PrefabUtility.SaveAsPrefabAsset(root, LevelKitPath);
            Debug.Log("[Builder] LevelKit prefab fixed.");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void FixLevel1Scene()
    {
        Scene scene = EditorSceneManager.OpenScene(Level1Path, OpenSceneMode.Single);

        // The finale had no dialogue assigned, so the level could never be completed.
        DialogueData finale = AssetDatabase.LoadAssetAtPath<DialogueData>("Assets/Dialogue/L1_Finale.asset");
        Transform finaleTrigger = FindInScene(scene, "LevelKit/Crush/FinaleTrigger");
        if (finaleTrigger != null && finale != null)
        {
            SetRef(finaleTrigger.GetComponent<DialogueTrigger>(), "dialogue", finale);
        }
        else Debug.LogWarning("[Builder] Couldn't find FinaleTrigger or L1_Finale.");

        // Scale was typed into Z instead of X/Y.
        Transform frisbee = FindInScene(scene, "Frisbee");
        if (frisbee != null) frisbee.localScale = new Vector3(0.5f, 0.5f, 1f);

        Transform bench = FindInScene(scene, "Bench");
        if (bench != null)
        {
            bench.localScale = Vector3.one;
            // The bench shouldn't vanish after 3 jokes.
            SetRef(bench.GetComponent<InteractableActivity>(), "hideWhenUsedUp", null);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[Builder] Level 1 scene fixed.");
    }

    static void BuildMainMenu()
    {
        Scene scene = EditorSceneManager.OpenScene(MainMenuPath, OpenSceneMode.Single);
        Canvas canvas = EnsureCanvas(scene);
        Transform c = canvas.transform;

        // Background fills the screen, drawn first.
        GameObject bg = EnsureImage(c, "Background", BackgroundPink);
        Stretch(bg);
        bg.transform.SetAsFirstSibling();

        // Title
        GameObject title = EnsureText(c, "GameTitle", "Like Like = Love", 90f);
        Place(title, new Vector2(0.5f, 1f), new Vector2(0f, -180f), new Vector2(1400f, 150f));
        StyleText(title.GetComponent<TextMeshProUGUI>(), new Color(0.55f, 0.1f, 0.3f), 90f);

        // ---- Main panel: buttons must be INSIDE it so they hide with it ----
        GameObject mainPanel = EnsureEmpty(c, "MainPanel");
        Stretch(mainPanel);
        Button newGame = EnsureButton(mainPanel.transform, "NewGameButton", "New Game", new Vector2(0f, 50f), new Vector2(400f, 80f), 36f, c);
        Button loadGame = EnsureButton(mainPanel.transform, "LoadGameButton", "Load Game", new Vector2(0f, -50f), new Vector2(400f, 80f), 36f, c);
        Button quit = EnsureButton(mainPanel.transform, "QuitButton", "Quit", new Vector2(0f, -150f), new Vector2(400f, 80f), 36f, c);

        // ---- Slot panel ----
        GameObject slotPanel = EnsurePanel(c, "SlotPanel");
        GameObject slotTitle = EnsureText(slotPanel.transform, "SlotTitle", "Choose a slot", 50f);
        Place(slotTitle, Center, new Vector2(0f, 350f), new Vector2(1200f, 100f));

        SaveSlotUI[] slots = new SaveSlotUI[3];
        float[] slotY = { 150f, 0f, -150f };
        for (int i = 0; i < 3; i++)
        {
            Button slotButton = EnsureButton(slotPanel.transform, "Slot" + (i + 1), "Slot " + (i + 1) + ": Empty", new Vector2(0f, slotY[i]), new Vector2(900f, 140f), 28f);
            Button deleteButton = EnsureButton(slotPanel.transform, "Delete" + (i + 1), "X", new Vector2(530f, slotY[i]), new Vector2(80f, 80f), 36f);
            ClearOnClick(slotButton);     // wired by SaveSlotUI in code
            ClearOnClick(deleteButton);

            SaveSlotUI ui = GetOrAdd<SaveSlotUI>(slotButton.gameObject);
            SetInt(ui, "slotIndex", i);
            SetRef(ui, "slotButton", slotButton);
            SetRef(ui, "label", slotButton.GetComponentInChildren<TextMeshProUGUI>(true));
            SetRef(ui, "deleteButton", deleteButton);
            slots[i] = ui;
        }
        Button slotBack = EnsureButton(slotPanel.transform, "SlotBackButton", "Back", new Vector2(0f, -350f), new Vector2(300f, 70f), 32f);

        // ---- Level select panel ----
        GameObject levelPanel = EnsurePanel(c, "LevelSelectPanel");
        GameObject header = EnsureText(levelPanel.transform, "LevelHeader", "", 50f);
        Place(header, Center, new Vector2(0f, 350f), new Vector2(1200f, 100f));
        Button cont = EnsureButton(levelPanel.transform, "ContinueButton", "Continue", new Vector2(0f, 200f), new Vector2(500f, 80f), 32f);
        Button level1 = EnsureButton(levelPanel.transform, "Level1Button", "Level 1", new Vector2(0f, 50f), new Vector2(500f, 80f), 32f);
        Button level2 = EnsureButton(levelPanel.transform, "Level2Button", "Level 2", new Vector2(0f, -50f), new Vector2(500f, 80f), 32f);
        Button levelBack = EnsureButton(levelPanel.transform, "LevelBackButton", "Back", new Vector2(0f, -250f), new Vector2(300f, 70f), 32f);
        ClearOnClick(cont);    // wired by LevelSelectController in code
        ClearOnClick(level1);
        ClearOnClick(level2);

        LevelSelectController levelSelect = GetOrAdd<LevelSelectController>(levelPanel);
        SetRef(levelSelect, "headerText", header.GetComponent<TextMeshProUGUI>());
        SetRef(levelSelect, "continueButton", cont);
        SetArray(levelSelect, "levelButtons", new Object[] { level1, level2 });
        SetStrings(levelSelect, "levelNames", new[] { "First Glance", "Study Buddies" });

        // ---- Toast (copied from the LevelKit prefab) ----
        Transform toast = c.Find("Toast");
        if (toast == null)
        {
            GameObject kit = AssetDatabase.LoadAssetAtPath<GameObject>(LevelKitPath);
            Transform source = kit != null ? kit.transform.Find("Canvas/Toast") : null;
            if (source != null)
            {
                GameObject copy = Object.Instantiate(source.gameObject, c, false);
                copy.name = "Toast";
                toast = copy.transform;
            }
            else Debug.LogWarning("[Builder] Couldn't find Toast in LevelKit to copy.");
        }
        if (toast != null) toast.SetAsLastSibling();

        // ---- Controller ----
        GameObject menuObj = EnsureRootObject(scene, "MainMenu");
        MainMenuController menu = GetOrAdd<MainMenuController>(menuObj);
        SetRef(menu, "mainPanel", mainPanel);
        SetRef(menu, "slotPanel", slotPanel);
        SetRef(menu, "levelSelectPanel", levelPanel);
        SetRef(menu, "loadGameButton", loadGame);
        SetRef(menu, "slotPanelTitle", slotTitle.GetComponent<TextMeshProUGUI>());
        SetArray(menu, "slots", slots);

        SetOnClick(newGame, menu.OnNewGameButton);
        SetOnClick(loadGame, menu.OnLoadGameButton);
        SetOnClick(quit, menu.OnQuitButton);
        SetOnClick(slotBack, menu.OnBackButton);
        SetOnClick(levelBack, menu.OnBackButton);

        EnsureEventSystem(scene);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[Builder] Main Menu built and wired.");
    }

    // =====================================================================
    // Step 4B: Character Select
    // =====================================================================

    [MenuItem("Like Like Love/Step 4B - Build Character Select")]
    public static void Step4B()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        Scene scene = EditorSceneManager.OpenScene(CharacterSelectPath, OpenSceneMode.Single);
        Canvas canvas = EnsureCanvas(scene);
        Transform c = canvas.transform;

        GameObject bg = EnsureImage(c, "Background", BackgroundPink);
        Stretch(bg);
        bg.transform.SetAsFirstSibling();

        GameObject title = EnsureText(c, "Title", "Choose Your Story", 70f);
        Place(title, new Vector2(0.5f, 1f), new Vector2(0f, -120f), new Vector2(1400f, 120f));
        StyleText(title.GetComponent<TextMeshProUGUI>(), new Color(0.55f, 0.1f, 0.3f), 70f);

        // Left column: you. Right column: crush.
        GameObject playerLabel = EnsureText(c, "PlayerLabel", "You", 44f);
        Place(playerLabel, Center, new Vector2(-450f, 300f), new Vector2(500f, 70f));
        StyleText(playerLabel.GetComponent<TextMeshProUGUI>(), Color.black, 44f);
        GameObject crushLabel = EnsureText(c, "CrushLabel", "Your Crush", 44f);
        Place(crushLabel, Center, new Vector2(450f, 300f), new Vector2(500f, 70f));
        StyleText(crushLabel.GetComponent<TextMeshProUGUI>(), Color.black, 44f);

        GameObject playerPreview = EnsureImage(c, "PlayerPreview", new Color(0.3f, 0.55f, 1f));
        Place(playerPreview, Center, new Vector2(-450f, 80f), new Vector2(250f, 250f));
        GameObject crushPreview = EnsureImage(c, "CrushPreview", new Color(1f, 0.45f, 0.7f));
        Place(crushPreview, Center, new Vector2(450f, 80f), new Vector2(250f, 250f));
        playerPreview.GetComponent<Image>().preserveAspect = true;
        crushPreview.GetComponent<Image>().preserveAspect = true;

        Button playerBoy = EnsureButton(c, "PlayerBoyButton", "Boy", new Vector2(-560f, -120f), new Vector2(200f, 70f), 32f);
        Button playerGirl = EnsureButton(c, "PlayerGirlButton", "Girl", new Vector2(-340f, -120f), new Vector2(200f, 70f), 32f);
        Button crushBoy = EnsureButton(c, "CrushBoyButton", "Boy", new Vector2(340f, -120f), new Vector2(200f, 70f), 32f);
        Button crushGirl = EnsureButton(c, "CrushGirlButton", "Girl", new Vector2(560f, -120f), new Vector2(200f, 70f), 32f);

        TMP_InputField playerName = EnsureInputField(c, "PlayerNameInput", "Your name", new Vector2(-450f, -230f));
        TMP_InputField crushName = EnsureInputField(c, "CrushNameInput", "Maya", new Vector2(450f, -230f));

        Button start = EnsureButton(c, "StartButton", "Start Story", new Vector2(0f, -400f), new Vector2(400f, 80f), 36f);
        Button back = EnsureButton(c, "BackButton", "Back", new Vector2(-750f, -450f), new Vector2(200f, 70f), 32f);

        // Placeholder look until real art: square = boy, circle = girl (taken from the LevelKit).
        Sprite square = null, circle = null;
        GameObject kit = AssetDatabase.LoadAssetAtPath<GameObject>(LevelKitPath);
        if (kit != null)
        {
            SpriteRenderer playerSr = Get<SpriteRenderer>(kit.transform, "Player");
            SpriteRenderer emoteSr = Get<SpriteRenderer>(kit.transform, "Crush/Emote");
            if (playerSr != null) square = playerSr.sprite;
            if (emoteSr != null) circle = emoteSr.sprite;
        }

        GameObject ctrlObj = EnsureRootObject(scene, "CharacterSelect");
        CharacterSelectController ctrl = GetOrAdd<CharacterSelectController>(ctrlObj);
        SetRef(ctrl, "playerPreview", playerPreview.GetComponent<Image>());
        SetRef(ctrl, "crushPreview", crushPreview.GetComponent<Image>());
        SetRef(ctrl, "playerBoySprite", square);
        SetRef(ctrl, "crushBoySprite", square);
        SetRef(ctrl, "playerGirlSprite", circle);
        SetRef(ctrl, "crushGirlSprite", circle);
        SetRef(ctrl, "playerNameInput", playerName);
        SetRef(ctrl, "crushNameInput", crushName);
        SetRef(ctrl, "playerBoyButtonImage", playerBoy.GetComponent<Image>());
        SetRef(ctrl, "playerGirlButtonImage", playerGirl.GetComponent<Image>());
        SetRef(ctrl, "crushBoyButtonImage", crushBoy.GetComponent<Image>());
        SetRef(ctrl, "crushGirlButtonImage", crushGirl.GetComponent<Image>());

        SetOnClick(playerBoy, ctrl.SetPlayerBoy);
        SetOnClick(playerGirl, ctrl.SetPlayerGirl);
        SetOnClick(crushBoy, ctrl.SetCrushBoy);
        SetOnClick(crushGirl, ctrl.SetCrushGirl);
        SetOnClick(start, ctrl.OnStartButton);
        SetOnClick(back, ctrl.OnBackButton);

        EnsureEventSystem(scene);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        EditorUtility.DisplayDialog("Like Like Love", "Step 4B done: Character Select built and wired.", "OK");
    }

    // =====================================================================
    // Step 4C: Ending
    // =====================================================================

    [MenuItem("Like Like Love/Step 4C - Build Ending")]
    public static void Step4C()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        Scene scene = EditorSceneManager.OpenScene(EndingPath, OpenSceneMode.Single);
        Canvas canvas = EnsureCanvas(scene);
        Transform c = canvas.transform;

        GameObject bg = EnsureImage(c, "Background", BackgroundPink);
        Stretch(bg);
        bg.transform.SetAsFirstSibling();

        GameObject title = EnsureText(c, "EndingTitle", "You + Your Crush", 70f);
        Place(title, Center, new Vector2(0f, 250f), new Vector2(1400f, 120f));
        StyleText(title.GetComponent<TextMeshProUGUI>(), new Color(0.55f, 0.1f, 0.3f), 70f);

        GameObject summary = EnsureText(c, "EndingSummary", "", 36f);
        Place(summary, Center, new Vector2(0f, 0f), new Vector2(1200f, 300f));
        StyleText(summary.GetComponent<TextMeshProUGUI>(), Color.black, 36f);

        Button menuButton = EnsureButton(c, "EndingMenuButton", "Main Menu", new Vector2(0f, -300f), new Vector2(400f, 80f), 36f);

        GameObject ctrlObj = EnsureRootObject(scene, "Ending");
        EndingController ctrl = GetOrAdd<EndingController>(ctrlObj);
        SetRef(ctrl, "titleText", title.GetComponent<TextMeshProUGUI>());
        SetRef(ctrl, "summaryText", summary.GetComponent<TextMeshProUGUI>());
        SetOnClick(menuButton, ctrl.OnMainMenuButton);

        EnsureEventSystem(scene);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        EditorUtility.DisplayDialog("Like Like Love", "Step 4C done: Ending scene built and wired.", "OK");
    }

    // =====================================================================
    // Helpers
    // =====================================================================

    static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

    static TMP_DefaultControls.Resources TmpResources()
    {
        TMP_DefaultControls.Resources r = new TMP_DefaultControls.Resources();
        r.standard = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        r.background = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
        r.inputField = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/InputFieldBackground.psd");
        return r;
    }

    static T Get<T>(Transform root, string path) where T : Component
    {
        Transform t = root.Find(path);
        return t != null ? t.GetComponent<T>() : null;
    }

    static T GetOrAdd<T>(GameObject go) where T : Component
    {
        T c = go.GetComponent<T>();
        return c != null ? c : go.AddComponent<T>();
    }

    static Transform FindInScene(Scene scene, string path)
    {
        string[] parts = path.Split(new[] { '/' }, 2);
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name != parts[0]) continue;
            if (parts.Length == 1) return root.transform;
            Transform found = root.transform.Find(parts[1]);
            if (found != null) return found;
        }
        return null;
    }

    static GameObject EnsureRootObject(Scene scene, string name)
    {
        Transform existing = FindInScene(scene, name);
        if (existing != null) return existing.gameObject;
        GameObject go = new GameObject(name);
        SceneManager.MoveGameObjectToScene(go, scene);
        return go;
    }

    static Canvas EnsureCanvas(Scene scene)
    {
        Canvas canvas = null;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            canvas = root.GetComponentInChildren<Canvas>(true);
            if (canvas != null) break;
        }

        if (canvas == null)
        {
            GameObject go = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            SceneManager.MoveGameObjectToScene(go, scene);
            go.layer = LayerMask.NameToLayer("UI");
            canvas = go.GetComponent<Canvas>();
        }

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = GetOrAdd<CanvasScaler>(canvas.gameObject);
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        GetOrAdd<GraphicRaycaster>(canvas.gameObject);
        return canvas;
    }

    static void EnsureEventSystem(Scene scene)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.GetComponentInChildren<EventSystem>(true) != null) return;
        }
        GameObject es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        SceneManager.MoveGameObjectToScene(es, scene);
    }

    static GameObject EnsureEmpty(Transform parent, string name)
    {
        Transform t = parent.Find(name);
        if (t != null) return t.gameObject;
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        return go;
    }

    static GameObject EnsurePanel(Transform parent, string name)
    {
        Transform t = parent.Find(name);
        GameObject go;
        if (t != null) go = t.gameObject;
        else
        {
            go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.layer = parent.gameObject.layer;
            go.transform.SetParent(parent, false);
        }
        Image img = GetOrAdd<Image>(go);
        if (img.sprite == null) img.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
        img.type = Image.Type.Sliced;
        img.color = PanelColor;
        Stretch(go);
        return go;
    }

    static GameObject EnsureImage(Transform parent, string name, Color color)
    {
        Transform t = parent.Find(name);
        if (t != null)
        {
            Image existing = GetOrAdd<Image>(t.gameObject);
            if (existing.color == Color.white) existing.color = color;
            return t.gameObject;
        }
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = color;
        return go;
    }

    static GameObject EnsureText(Transform parent, string name, string text, float size)
    {
        Transform t = parent.Find(name);
        GameObject go;
        if (t != null) go = t.gameObject;
        else
        {
            go = TMP_DefaultControls.CreateText(TmpResources());
            go.name = name;
            go.layer = parent.gameObject.layer;
            go.transform.SetParent(parent, false);
        }
        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        if (tmp != null)
        {
            if (!string.IsNullOrEmpty(text)) tmp.text = text;
            else if (t == null) tmp.text = "";
            StyleText(tmp, null, size);
        }
        return go;
    }

    // Finds the button under `parent` (or anywhere under `alsoSearch`, then moves it under parent).
    static Button EnsureButton(Transform parent, string name, string label, Vector2 pos, Vector2 size, float fontSize, Transform alsoSearch = null)
    {
        Transform t = parent.Find(name);
        if (t == null && alsoSearch != null) t = alsoSearch.Find(name);

        GameObject go;
        if (t != null)
        {
            go = t.gameObject;
            if (go.transform.parent != parent) go.transform.SetParent(parent, false);
        }
        else
        {
            go = TMP_DefaultControls.CreateButton(TmpResources());
            go.name = name;
            go.layer = parent.gameObject.layer;
            go.transform.SetParent(parent, false);
        }

        Place(go, Center, pos, size);
        Button button = GetOrAdd<Button>(go);
        TextMeshProUGUI tmp = go.GetComponentInChildren<TextMeshProUGUI>(true);
        if (tmp != null)
        {
            tmp.text = label;
            tmp.fontSize = fontSize;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(0.2f, 0.2f, 0.2f);
            tmp.textWrappingMode = TextWrappingModes.Normal;
        }
        return button;
    }

    static TMP_InputField EnsureInputField(Transform parent, string name, string placeholder, Vector2 pos)
    {
        Transform t = parent.Find(name);
        GameObject go;
        if (t != null) go = t.gameObject;
        else
        {
            go = TMP_DefaultControls.CreateInputField(TmpResources());
            go.name = name;
            go.layer = parent.gameObject.layer;
            go.transform.SetParent(parent, false);
        }
        Place(go, Center, pos, new Vector2(420f, 70f));
        TMP_InputField field = go.GetComponent<TMP_InputField>();
        if (field != null)
        {
            field.pointSize = 30f;
            if (field.placeholder is TextMeshProUGUI ph) ph.text = placeholder;
        }
        return field;
    }

    static void StyleText(TextMeshProUGUI tmp, Color? color, float size)
    {
        if (tmp == null) return;
        tmp.fontSize = size;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        if (color.HasValue) tmp.color = color.Value;
    }

    static void DarkenIfDefault(Image img)
    {
        if (img == null) return;
        Color col = img.color;
        // Unity's default panel color is white at ~39% alpha, which makes white text unreadable.
        if (col.r > 0.9f && col.g > 0.9f && col.b > 0.9f && col.a < 0.6f) img.color = PanelColor;
    }

    static void Place(GameObject go, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = Center;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    static void Stretch(GameObject go)
    {
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = Center;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    static void ClearOnClick(Button b)
    {
        for (int i = b.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
        {
            UnityEventTools.RemovePersistentListener(b.onClick, i);
        }
    }

    static void SetOnClick(Button b, UnityAction action)
    {
        ClearOnClick(b);
        UnityEventTools.AddPersistentListener(b.onClick, action);
        EditorUtility.SetDirty(b);
    }

    static void SetRef(Object target, string field, Object value)
    {
        if (target == null) return;
        SerializedObject so = new SerializedObject(target);
        SerializedProperty p = so.FindProperty(field);
        if (p == null) { Debug.LogWarning($"[Builder] {target.GetType().Name} has no field '{field}'"); return; }
        p.objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void SetInt(Object target, string field, int value)
    {
        SerializedObject so = new SerializedObject(target);
        SerializedProperty p = so.FindProperty(field);
        if (p == null) return;
        p.intValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void SetArray(Object target, string field, IList<Object> values)
    {
        SerializedObject so = new SerializedObject(target);
        SerializedProperty p = so.FindProperty(field);
        if (p == null) { Debug.LogWarning($"[Builder] {target.GetType().Name} has no field '{field}'"); return; }
        p.arraySize = values.Count;
        for (int i = 0; i < values.Count; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void SetStrings(Object target, string field, string[] values)
    {
        SerializedObject so = new SerializedObject(target);
        SerializedProperty p = so.FindProperty(field);
        if (p == null) return;
        p.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).stringValue = values[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
#endif
