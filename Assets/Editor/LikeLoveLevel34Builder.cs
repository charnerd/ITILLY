#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menu: Like Like Love > Step 7 - Build Levels 3 and 4
// Creates Level3_FirstDate (photo minigame) and Level4_SalsaNight (salsa rhythm minigame),
// their dialogue, art, minigame UI, the build scene list, and 4 buttons in Level Select.
// Safe to run more than once: it reuses scenes, objects and dialogue files that already exist.
public static class LikeLoveLevel34Builder
{
    const string KitPath = "Assets/Prefabs/LevelKit.prefab";
    const string NotePrefabPath = "Assets/Prefabs/SalsaNote.prefab";
    const string Level3Path = "Assets/Scenes/Level3_FirstDate.unity";
    const string Level4Path = "Assets/Scenes/Level4_SalsaNight.unity";
    const string MainMenuPath = "Assets/Scenes/MainMenu.unity";
    const string DialogueFolder = "Assets/Dialogue";
    const string ArtFolder = "Assets/Art/Use";

    static int interactableLayer;

    [MenuItem("Like Like Love/Step 7 - Build Levels 3 and 4")]
    public static void Step7()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        if (AssetDatabase.LoadAssetAtPath<GameObject>(KitPath) == null)
        {
            EditorUtility.DisplayDialog("Like Like Love", "Couldn't find " + KitPath, "OK");
            return;
        }
        interactableLayer = LayerMask.NameToLayer("Interactable");

        // 1. Art import settings
        PrepareArt("floor_level3", 1f, true);
        PrepareArt("floor_level4", 1f, true);
        PrepareArt("table", 1f, false);
        PrepareArt("stool", 1f, false);
        PrepareArt("fountain", 1f, false);
        foreach (string a in new[] { "arrow_up", "arrow_down", "arrow_left", "arrow_right" }) PrepareArt(a, 1f, false);

        // 2. Dialogue files
        CreateDialogues();
        AssetDatabase.SaveAssets();

        // 3. Salsa note prefab
        CreateNotePrefab();

        // 4. Scenes
        BuildLevel3();
        BuildLevel4();

        // 5. Build list and Level Select
        UpdateBuildSettings();
        UpdateLevelSelect();

        EditorUtility.DisplayDialog("Like Like Love",
            "Step 7 done: Level 3 (First Date) and Level 4 (Salsa Night) built.\n\n" +
            "Build scene list and Level Select now include all 4 levels.", "OK");
    }

    // =====================================================================
    // Dialogue
    // =====================================================================

    static void CreateDialogues()
    {
        MakeDialogue("L3_Intro",
            N(Speaker.Narrator, "Date night. You booked a table downtown, and {crush} actually showed up.", 0, true));

        MakeDialogue("L3_Dinner",
            N(Speaker.Crush, "So what made you want to do this tonight?", 0, false,
                C("Honestly? I couldn't stop thinking about you.", 8, 1),
                C("My roommate dared me.", -6, 2),
                C("The food here is supposed to be amazing.", 2, 3)),
            N(Speaker.Crush, "That's... really sweet.", 0, true),
            N(Speaker.Crush, "Wow. Romantic.", 0, true),
            N(Speaker.Crush, "It is! Good pick.", 0, true));

        MakeDialogue("L3_Repeat",
            N(Speaker.Crush, "This place is so cute. Good pick, {player}.", 0, true));

        MakeDialogue("L3_PhotoIntro",
            N(Speaker.Crush, "Wait, the fountain lights are on! We have to get a picture.", 0, true));

        MakeDialogue("L3_Finale",
            N(Speaker.Player, "Can I walk you home?"),
            N(Speaker.Crush, "I was hoping you'd ask.", 2),
            N(Speaker.Narrator, "You took the long way back. Neither of you minded.", 0, true));

        MakeDialogue("L4_Intro",
            N(Speaker.Narrator, "{crush} signed you both up for beginner salsa. You have never salsa'd in your life.", 0, true));

        MakeDialogue("L4_Chat",
            N(Speaker.Crush, "Okay, be honest. Have you ever danced salsa before?", 0, false,
                C("Not once. But I'll learn for you.", 8, 1),
                C("Obviously. I'm basically a pro.", -3, 2),
                C("Does the Cha-Cha Slide count?", 5, 3)),
            N(Speaker.Crush, "That's honestly adorable.", 0, true),
            N(Speaker.Crush, "...We'll see about that.", 0, true),
            N(Speaker.Crush, "Ha! Close enough.", 0, true));

        MakeDialogue("L4_Repeat",
            N(Speaker.Crush, "Ready to hit the dance floor?", 0, true));

        MakeDialogue("L4_DanceIntro",
            N(Speaker.Crush, "This is our song! Don't step on my feet."),
            N(Speaker.Player, "No promises.", 0, true));

        MakeDialogue("L4_Finale",
            N(Speaker.Crush, "You stepped on my foot like four times."),
            N(Speaker.Player, "Five. I was counting."),
            N(Speaker.Crush, "{player}... what are we?", 0, false,
                C("I don't want to see anyone else. Will you be my {partner}?", 10, 3),
                C("Uh, salsa buddies?", -15, 4)),
            N(Speaker.Crush, "Yes. Obviously yes.", 0, true),
            N(Speaker.Crush, "...Oh. Okay.", 0, true));
    }

    // =====================================================================
    // Level 3: First Date
    // =====================================================================

    static void BuildLevel3()
    {
        Scene scene = OpenOrCreateScene(Level3Path);
        GameObject kit = SetupKit(scene, 2, "Level 3: First Date",
            "Make the date unforgettable. Fill the heart line, then walk {them} home.",
            "L3_Intro", 25, 70, new Vector3(-11f, -2f, 0f), new Vector3(7f, 3f, 0f),
            "L3_Dinner", "L3_Repeat", "L3_Finale", "Walk {them} home");

        Sprite square = KitSquare();
        Sprite floor = LoadSprite("floor_level3");
        Sprite table = LoadSprite("table");
        Sprite stool = LoadSprite("stool");
        Sprite fountain = LoadSprite("fountain");

        MakeFloor(scene, floor, square, new Color(0.75f, 0.78f, 0.85f));

        // Café tables (solid) and stools (decor)
        Vector3[] tables = { new Vector3(-7f, 5f, 0f), new Vector3(-3f, 5f, 0f), new Vector3(-7f, -2f, 0f), new Vector3(1f, -6f, 0f), new Vector3(7f, 1.6f, 0f) };
        for (int i = 0; i < tables.Length; i++)
        {
            GameObject t = MakeSprite(scene, "Table" + (i + 1), tables[i], new Vector3(1.2f, 1.2f, 1f), Color.white, table ?? square, 0);
            GetOrAdd<BoxCollider2D>(t).isTrigger = false;
            MakeSprite(scene, "Stool" + (i + 1), tables[i] + new Vector3(-1f, 0f, 0f), Vector3.one, Color.white, stool ?? square, 0);
        }

        // Activities
        MakeActivity(scene, "MenuBoard", new Vector3(-11f, 5f, 0f), new Vector3(0.8f, 1f, 1f), new Color(0.2f, 0.2f, 0.2f), square,
            "Order {their} favorite dish", 8, 1, 0f, 1f, -3, "{crush}: \"You remembered!\"", "", false);
        MakeActivity(scene, "DessertCart", new Vector3(-3f, -6f, 0f), new Vector3(1.2f, 0.8f, 1f), new Color(1f, 0.75f, 0.85f), square,
            "Grab a dessert to share", 8, 1, 0f, 1f, -3, "{crush} stole the last bite. Worth it.", "", false);
        MakeActivity(scene, "FlowerStand", new Vector3(-12f, -6f, 0f), new Vector3(0.8f, 0.8f, 1f), new Color(1f, 0.4f, 0.55f), square,
            "Buy {them} a flower", 6, 1, 0f, 1f, -3, "{crush} tucked it behind {their} ear.", "", true);
        MakeActivity(scene, "ComplimentSpot", new Vector3(3f, 4f, 0f), new Vector3(0.5f, 0.5f, 1f), new Color(1f, 0.85f, 0.3f), square,
            "Compliment {their} outfit", 6, 2, 5f, 0.7f, -3, "{crush} blushed. \"Thanks!\"", "...That came out weird.", false);

        // Fountain: photo minigame
        GameObject photoObj = EnsureRoot(scene, "PhotoMinigame");
        PhotoMinigame photo = GetOrAdd<PhotoMinigame>(photoObj);
        BuildPhotoUI(kit, photo);

        GameObject fountainGo = MakeSprite(scene, "Fountain", new Vector3(11f, -5f, 0f), new Vector3(1.5f, 1.5f, 1f), Color.white, fountain ?? square, 0);
        fountainGo.layer = interactableLayer;
        GetOrAdd<BoxCollider2D>(fountainGo).isTrigger = true;
        MinigameTrigger mt = GetOrAdd<MinigameTrigger>(fountainGo);
        SetString(mt, "promptText", "Take a photo with {crush}");
        SetRef(mt, "minigame", photo);
        SetBool(mt, "oneTimeOnly", true);
        SetRef(mt, "introDialogue", LoadDialogue("L3_PhotoIntro"));

        // Hazards
        MakeHazard(scene, "Waiter", new Vector3(-2f, 1.5f, 0f), new Vector3(0.9f, 1.3f, 1f), new Color(0.15f, 0.15f, 0.2f), square,
            new Vector2(-7f, 0f), new Vector2(5f, 0f), 3f, 0.4f, new[]
            {
                "A waiter spilled water on you!",
                "You bumped a waiter. Plates everywhere.",
                "\"Table for one?\" the waiter asked. Ouch."
            });
        MakeHazard(scene, "Pigeon", new Vector3(8f, -4f, 0f), new Vector3(0.5f, 0.5f, 1f), new Color(0.55f, 0.55f, 0.6f), square,
            new Vector2(0f, -3f), new Vector2(0f, 3f), 4f, 0.2f, new[]
            {
                "A pigeon stole your breadstick!",
                "A pigeon flew right at your face. {crush} screamed.",
                "You got pooped on. Seriously?"
            });

        SaveScene(scene);
    }

    // =====================================================================
    // Level 4: Salsa Night
    // =====================================================================

    static void BuildLevel4()
    {
        Scene scene = OpenOrCreateScene(Level4Path);
        GameObject kit = SetupKit(scene, 3, "Level 4: Salsa Night",
            "Dance the night away. Fill the heart line, then ask {them} to make it official.",
            "L4_Intro", 35, 80, new Vector3(-11f, -2f, 0f), new Vector3(9f, 3f, 0f),
            "L4_Chat", "L4_Repeat", "L4_Finale", "Ask {them} to make it official");

        Sprite square = KitSquare();
        Sprite floor = LoadSprite("floor_level4");
        MakeFloor(scene, floor, square, new Color(0.35f, 0.15f, 0.2f));

        // Activities
        MakeActivity(scene, "Bar", new Vector3(-10f, 5f, 0f), new Vector3(3f, 1f, 1f), new Color(0.45f, 0.25f, 0.15f), square,
            "Get {them} a mocktail", 6, 1, 0f, 1f, -3, "{crush}: \"Ooh, extra cherries!\"", "", false);
        MakeActivity(scene, "PracticeMirror", new Vector3(-12f, -6f, 0f), new Vector3(1f, 1.6f, 1f), new Color(0.7f, 0.85f, 0.95f), square,
            "Practice the basic step", 5, 1, 0f, 1f, -3, "One-two-three... five-six-seven. You've got this.", "", false);
        MakeActivity(scene, "DJBooth", new Vector3(0f, 7f, 0f), new Vector3(2.5f, 1f, 1f), new Color(0.2f, 0.2f, 0.3f), square,
            "Request {their} favorite song", 6, 1, 0f, 1f, -3, "{crush} gasped. \"I LOVE this song!\"", "", false);
        MakeActivity(scene, "CoatCheck", new Vector3(12f, -6f, 0f), new Vector3(1f, 1f, 1f), new Color(0.8f, 0.7f, 0.5f), square,
            "Hold {their} jacket", 4, 1, 0f, 1f, -3, "Such a gentleman-slash-gentlewoman.", "", false);

        // Dance floor: salsa minigame
        GameObject salsaObj = EnsureRoot(scene, "SalsaMinigame");
        SalsaRhythmGame salsa = GetOrAdd<SalsaRhythmGame>(salsaObj);
        BuildSalsaUI(kit, salsa);

        GameObject floorGo = MakeSprite(scene, "DanceFloor", new Vector3(1f, -1f, 0f), new Vector3(6f, 4f, 1f), new Color(1f, 0.45f, 0.8f, 0.55f), square, -5);
        floorGo.layer = interactableLayer;
        GetOrAdd<BoxCollider2D>(floorGo).isTrigger = true;
        MinigameTrigger mt = GetOrAdd<MinigameTrigger>(floorGo);
        SetString(mt, "promptText", "Dance with {crush}");
        SetRef(mt, "minigame", salsa);
        SetBool(mt, "oneTimeOnly", true);
        SetRef(mt, "introDialogue", LoadDialogue("L4_DanceIntro"));

        // Hazards
        MakeHazard(scene, "SpinningCouple", new Vector3(-5f, 0f, 0f), new Vector3(1.4f, 1.4f, 1f), new Color(0.95f, 0.6f, 0.2f), square,
            new Vector2(0f, -6f), new Vector2(0f, 6f), 3f, 0.3f, new[]
            {
                "A spinning couple knocked you over!",
                "Someone's elbow found your face. Ow.",
                "You got swept into the wrong couple's dance..."
            });
        MakeHazard(scene, "ShowOff", new Vector3(6f, -6f, 0f), new Vector3(0.9f, 1.3f, 1f), new Color(0.3f, 0.9f, 0.9f), square,
            new Vector2(-4f, 0f), new Vector2(5f, 0f), 4f, 0.2f, new[]
            {
                "A show-off dancer stole the spotlight. And your dignity.",
                "The show-off moonwalked right into you.",
                "\"Watch and learn,\" the show-off said. {crush} watched. Ugh."
            });

        SaveScene(scene);
    }

    // =====================================================================
    // Minigame UI
    // =====================================================================

    static void BuildPhotoUI(GameObject kit, PhotoMinigame photo)
    {
        Transform canvas = kit.transform.Find("Canvas");
        GameObject panel = EnsurePanel(canvas, "PhotoPanel", new Color(0f, 0f, 0f, 0.85f));

        TextMeshProUGUI instruction = EnsureText(panel.transform, "PhotoInstruction", "Press Space when the marker is in the green zone!", 40f, new Vector2(0f, 300f), new Vector2(1500f, 80f));
        TextMeshProUGUI shots = EnsureText(panel.transform, "PhotoShots", "Shot 1 / 3", 32f, new Vector2(0f, 220f), new Vector2(600f, 60f));
        TextMeshProUGUI result = EnsureText(panel.transform, "PhotoResult", "", 48f, new Vector2(0f, -150f), new Vector2(1200f, 80f));

        GameObject bar = EnsureImage(panel.transform, "PhotoBar", new Color(0.3f, 0.3f, 0.35f));
        Place(bar, new Vector2(0f, 0f), new Vector2(1000f, 60f));
        GameObject zone = EnsureImage(bar.transform, "SweetZone", new Color(0.3f, 0.85f, 0.4f));
        GameObject marker = EnsureImage(bar.transform, "Marker", new Color(1f, 0.25f, 0.4f));

        GameObject flash = EnsureImage(panel.transform, "PhotoFlash", new Color(1f, 1f, 1f, 0f));
        Stretch(flash);
        flash.GetComponent<Image>().raycastTarget = false;
        flash.transform.SetAsLastSibling();

        SetRef(photo, "panel", panel);
        SetRef(photo, "sweetZone", zone.GetComponent<RectTransform>());
        SetRef(photo, "marker", marker.GetComponent<RectTransform>());
        SetRef(photo, "instructionText", instruction);
        SetRef(photo, "resultText", result);
        SetRef(photo, "shotsText", shots);
        SetRef(photo, "flashImage", flash.GetComponent<Image>());

        panel.SetActive(false);   // the minigame turns it on
    }

    static void BuildSalsaUI(GameObject kit, SalsaRhythmGame salsa)
    {
        Transform canvas = kit.transform.Find("Canvas");
        GameObject panel = EnsurePanel(canvas, "SalsaPanel", new Color(0.1f, 0f, 0.1f, 0.88f));

        EnsureText(panel.transform, "SalsaInstruction", "Press the matching arrow key (or WASD) as each arrow hits the yellow line!", 32f, new Vector2(0f, 360f), new Vector2(1600f, 70f));
        TextMeshProUGUI countdown = EnsureText(panel.transform, "SalsaCountdown", "", 90f, new Vector2(0f, 230f), new Vector2(800f, 140f));
        TextMeshProUGUI judgement = EnsureText(panel.transform, "SalsaJudgement", "", 50f, new Vector2(0f, -170f), new Vector2(1400f, 80f));
        TextMeshProUGUI combo = EnsureText(panel.transform, "SalsaCombo", "", 36f, new Vector2(0f, -250f), new Vector2(800f, 60f));

        GameObject lane = EnsureImage(panel.transform, "NoteLane", new Color(0.2f, 0.1f, 0.25f));
        Place(lane, new Vector2(0f, 0f), new Vector2(1400f, 160f));
        lane.GetComponent<Image>().raycastTarget = false;

        GameObject hit = EnsureImage(lane.transform, "HitLine", new Color(1f, 0.9f, 0.2f));
        RectTransform hitRt = hit.GetComponent<RectTransform>();
        hitRt.anchorMin = new Vector2(0f, 0.5f);
        hitRt.anchorMax = new Vector2(0f, 0.5f);
        hitRt.pivot = new Vector2(0.5f, 0.5f);
        hitRt.sizeDelta = new Vector2(10f, 190f);
        hitRt.anchoredPosition = new Vector2(140f, 0f);

        Image notePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(NotePrefabPath)?.GetComponent<Image>();

        SetRef(salsa, "panel", panel);
        SetRef(salsa, "noteLane", lane.GetComponent<RectTransform>());
        SetRef(salsa, "hitLine", hitRt);
        SetRef(salsa, "notePrefab", notePrefab);
        SetFloat(salsa, "hitLineX", 140f);
        SetRef(salsa, "judgementText", judgement);
        SetRef(salsa, "comboText", combo);
        SetRef(salsa, "countdownText", countdown);
        SetRef(salsa, "upArrow", LoadSprite("arrow_up"));
        SetRef(salsa, "downArrow", LoadSprite("arrow_down"));
        SetRef(salsa, "leftArrow", LoadSprite("arrow_left"));
        SetRef(salsa, "rightArrow", LoadSprite("arrow_right"));
        SetFloat(salsa, "bpm", 100f);
        SetInt(salsa, "noteCount", 24);

        panel.SetActive(false);
    }

    static void CreateNotePrefab()
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(NotePrefabPath) != null) return;

        GameObject go = new GameObject("SalsaNote", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(100f, 100f);
        Image img = go.GetComponent<Image>();
        img.preserveAspect = true;
        img.raycastTarget = false;
        img.sprite = LoadSprite("arrow_up");
        PrefabUtility.SaveAsPrefabAsset(go, NotePrefabPath);
        Object.DestroyImmediate(go);
    }

    // =====================================================================
    // Shared level setup
    // =====================================================================

    static Scene OpenOrCreateScene(string path)
    {
        if (!File.Exists(path))
        {
            Scene created = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(created, path);
        }
        return EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
    }

    static GameObject SetupKit(Scene scene, int index, string title, string objective, string intro,
        int start, int required, Vector3 playerPos, Vector3 crushPos,
        string chat, string repeat, string finale, string finalePrompt)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == "Main Camera" && root.GetComponent<Camera>() != null) Object.DestroyImmediate(root);
        }

        Transform kitT = Find(scene, "LevelKit");
        GameObject kit = kitT != null ? kitT.gameObject
            : (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(KitPath), scene);
        kit.name = "LevelKit";
        kit.transform.position = Vector3.zero;

        Transform player = kit.transform.Find("Player");
        Transform crush = kit.transform.Find("Crush");
        player.localPosition = playerPos;
        crush.localPosition = crushPos;

        CameraFollow cam = kit.transform.Find("Main Camera").GetComponent<CameraFollow>();
        SetBool(cam, "useBounds", true);
        SetBool(cam, "lockY", false);
        SetFloat(cam, "minX", -6f);
        SetFloat(cam, "maxX", 6f);
        SetFloat(cam, "minY", -5f);
        SetFloat(cam, "maxY", 5f);

        LevelManager lm = kit.transform.Find("LevelManager").GetComponent<LevelManager>();
        SetInt(lm, "levelIndex", index);
        SetString(lm, "levelTitle", title);
        SetString(lm, "objective", objective);
        SetRef(lm, "introDialogue", LoadDialogue(intro));
        SetBool(lm, "useTimeLimit", false);

        AttractionMeter meter = kit.transform.Find("AttractionMeter").GetComponent<AttractionMeter>();
        SetInt(meter, "startingAttraction", start);
        SetInt(meter, "requiredAttraction", required);

        DialogueTrigger chatTrigger = GetOrAdd<DialogueTrigger>(crush.gameObject);
        SetString(chatTrigger, "promptText", "Talk to {crush}");
        SetRef(chatTrigger, "dialogue", LoadDialogue(chat));
        SetRef(chatTrigger, "repeatDialogue", LoadDialogue(repeat));
        SetBool(chatTrigger, "oneTimeOnly", false);
        SetBool(chatTrigger, "requiresAttractionGoal", false);
        SetBool(chatTrigger, "completesLevel", false);

        Transform finaleT = crush.Find("FinaleTrigger");
        GameObject finaleGo = finaleT != null ? finaleT.gameObject : new GameObject("FinaleTrigger");
        finaleGo.transform.SetParent(crush, false);
        finaleGo.transform.localPosition = new Vector3(-0.6f, 0f, 0f);
        finaleGo.layer = interactableLayer;
        GetOrAdd<BoxCollider2D>(finaleGo).isTrigger = true;
        DialogueTrigger finaleTrigger = GetOrAdd<DialogueTrigger>(finaleGo);
        SetString(finaleTrigger, "promptText", finalePrompt);
        SetRef(finaleTrigger, "dialogue", LoadDialogue(finale));
        SetBool(finaleTrigger, "oneTimeOnly", true);
        SetBool(finaleTrigger, "requiresAttractionGoal", true);
        SetBool(finaleTrigger, "completesLevel", true);

        return kit;
    }

    static void MakeFloor(Scene scene, Sprite floor, Sprite square, Color fallback)
    {
        Transform t = Find(scene, "Ground");
        GameObject go;
        if (t != null) go = t.gameObject;
        else
        {
            go = new GameObject("Ground");
            SceneManager.MoveGameObjectToScene(go, scene);
        }
        go.transform.position = Vector3.zero;
        SpriteRenderer sr = GetOrAdd<SpriteRenderer>(go);
        sr.sortingOrder = -10;
        if (floor != null)
        {
            go.transform.localScale = Vector3.one;
            sr.sprite = floor;
            sr.color = Color.white;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(30f, 20f);
        }
        else
        {
            sr.sprite = square;
            sr.color = fallback;
            sr.drawMode = SpriteDrawMode.Simple;
            go.transform.localScale = new Vector3(30f, 20f, 1f);
        }
    }

    static void UpdateBuildSettings()
    {
        string[] order =
        {
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/CharacterSelect.unity",
            "Assets/Scenes/Level1_FirstGlance.unity",
            "Assets/Scenes/Level2_StudyBuddies.unity",
            Level3Path,
            Level4Path,
            "Assets/Scenes/Ending.unity"
        };
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>();
        foreach (string p in order)
        {
            if (File.Exists(p)) scenes.Add(new EditorBuildSettingsScene(p, true));
            else Debug.LogWarning("[Level34Builder] Missing scene " + p);
        }
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    static void UpdateLevelSelect()
    {
        Scene scene = EditorSceneManager.OpenScene(MainMenuPath, OpenSceneMode.Single);
        Transform panel = Find(scene, "Canvas/LevelSelectPanel");
        if (panel == null) { Debug.LogWarning("[Level34Builder] LevelSelectPanel not found"); return; }

        Transform l1 = panel.Find("Level1Button");
        Transform l2 = panel.Find("Level2Button");
        if (l1 == null || l2 == null) { Debug.LogWarning("[Level34Builder] Level1/Level2 buttons not found"); return; }

        Transform l3 = EnsureButtonCopy(panel, l2, "Level3Button", "Level 3");
        Transform l4 = EnsureButtonCopy(panel, l2, "Level4Button", "Level 4");

        SetY(panel.Find("ContinueButton"), 250f);
        SetY(l1, 130f);
        SetY(l2, 30f);
        SetY(l3, -70f);
        SetY(l4, -170f);
        SetY(panel.Find("LevelBackButton"), -320f);
        SetY(panel.Find("LevelHeader"), 380f);

        LevelSelectController ls = panel.GetComponent<LevelSelectController>();
        SerializedObject so = new SerializedObject(ls);
        SerializedProperty buttons = so.FindProperty("levelButtons");
        Transform[] all = { l1, l2, l3, l4 };
        buttons.arraySize = 4;
        for (int i = 0; i < 4; i++) buttons.GetArrayElementAtIndex(i).objectReferenceValue = all[i].GetComponent<Button>();
        SerializedProperty names = so.FindProperty("levelNames");
        string[] levelNames = { "First Glance", "Study Buddies", "First Date", "Salsa Night" };
        names.arraySize = 4;
        for (int i = 0; i < 4; i++) names.GetArrayElementAtIndex(i).stringValue = levelNames[i];
        so.ApplyModifiedPropertiesWithoutUndo();

        SaveScene(scene);
    }

    static Transform EnsureButtonCopy(Transform parent, Transform template, string name, string label)
    {
        Transform existing = parent.Find(name);
        if (existing != null) return existing;
        GameObject copy = Object.Instantiate(template.gameObject, parent, false);
        copy.name = name;
        Button b = copy.GetComponent<Button>();
        for (int i = b.onClick.GetPersistentEventCount() - 1; i >= 0; i--) UnityEditor.Events.UnityEventTools.RemovePersistentListener(b.onClick, i);
        TextMeshProUGUI tmp = copy.GetComponentInChildren<TextMeshProUGUI>(true);
        if (tmp != null) tmp.text = label;
        return copy.transform;
    }

    static void SetY(Transform t, float y)
    {
        if (t == null) return;
        RectTransform rt = (RectTransform)t;
        rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, y);
    }

    // =====================================================================
    // Builders (scene objects)
    // =====================================================================

    static GameObject MakeSprite(Scene scene, string name, Vector3 pos, Vector3 scale, Color color, Sprite sprite, int order)
    {
        Transform existing = Find(scene, name);
        GameObject go;
        if (existing != null) go = existing.gameObject;
        else
        {
            go = new GameObject(name);
            SceneManager.MoveGameObjectToScene(go, scene);
        }
        go.transform.position = pos;
        go.transform.localScale = scale;
        SpriteRenderer sr = GetOrAdd<SpriteRenderer>(go);
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = order;
        return go;
    }

    static void MakeActivity(Scene scene, string name, Vector3 pos, Vector3 scale, Color color, Sprite sprite,
        string prompt, int change, int maxUses, float cooldown, float chance, int fail,
        string successMsg, string failMsg, bool hideWhenUsed)
    {
        GameObject go = MakeSprite(scene, name, pos, scale, color, sprite, 0);
        go.layer = interactableLayer;
        GetOrAdd<BoxCollider2D>(go).isTrigger = true;

        InteractableActivity a = GetOrAdd<InteractableActivity>(go);
        SetString(a, "promptText", prompt);
        SetInt(a, "attractionChange", change);
        SetInt(a, "maxUses", maxUses);
        SetFloat(a, "cooldownSeconds", cooldown);
        SetFloat(a, "successChance", chance);
        SetInt(a, "failAttractionChange", fail);
        SetString(a, "successMessage", successMsg);
        if (!string.IsNullOrEmpty(failMsg)) SetString(a, "failMessage", failMsg);
        SetRef(a, "hideWhenUsedUp", hideWhenUsed ? go : null);
    }

    static void MakeHazard(Scene scene, string name, Vector3 pos, Vector3 scale, Color color, Sprite sprite,
        Vector2 offsetA, Vector2 offsetB, float speed, float wait, string[] messages)
    {
        GameObject go = MakeSprite(scene, name, pos, scale, color, sprite, 1);
        go.layer = 0;
        GetOrAdd<BoxCollider2D>(go).isTrigger = true;

        Transform a = EnsureChild(go.transform, "PointA");
        Transform b = EnsureChild(go.transform, "PointB");
        a.localPosition = new Vector3(offsetA.x / scale.x, offsetA.y / scale.y, 0f);
        b.localPosition = new Vector3(offsetB.x / scale.x, offsetB.y / scale.y, 0f);

        AwkwardHazard h = GetOrAdd<AwkwardHazard>(go);
        SerializedObject so = new SerializedObject(h);
        SerializedProperty points = so.FindProperty("patrolPoints");
        points.arraySize = 2;
        points.GetArrayElementAtIndex(0).objectReferenceValue = a;
        points.GetArrayElementAtIndex(1).objectReferenceValue = b;
        so.FindProperty("moveSpeed").floatValue = speed;
        so.FindProperty("waitAtPoint").floatValue = wait;
        SerializedProperty msgs = so.FindProperty("hitMessages");
        msgs.arraySize = messages.Length;
        for (int i = 0; i < messages.Length; i++) msgs.GetArrayElementAtIndex(i).stringValue = messages[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // =====================================================================
    // Builders (UI)
    // =====================================================================

    static GameObject EnsurePanel(Transform canvas, string name, Color color)
    {
        Transform t = canvas.Find(name);
        GameObject go;
        if (t != null) go = t.gameObject;
        else
        {
            go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.layer = canvas.gameObject.layer;
            go.transform.SetParent(canvas, false);
        }
        go.GetComponent<Image>().color = color;
        Stretch(go);

        // Draw above the HUD but below the pause menu.
        Transform pause = canvas.Find("PausePanel");
        if (pause != null) go.transform.SetSiblingIndex(pause.GetSiblingIndex());
        return go;
    }

    static GameObject EnsureImage(Transform parent, string name, Color color)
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
        go.GetComponent<Image>().color = color;
        return go;
    }

    static TextMeshProUGUI EnsureText(Transform parent, string name, string text, float size, Vector2 pos, Vector2 box)
    {
        Transform t = parent.Find(name);
        GameObject go;
        if (t != null) go = t.gameObject;
        else
        {
            go = TMP_DefaultControls.CreateText(new TMP_DefaultControls.Resources());
            go.name = name;
            go.layer = parent.gameObject.layer;
            go.transform.SetParent(parent, false);
        }
        Place(go, pos, box);
        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.raycastTarget = false;
        return tmp;
    }

    static void Place(GameObject go, Vector2 pos, Vector2 size)
    {
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    static void Stretch(GameObject go)
    {
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    // =====================================================================
    // Assets
    // =====================================================================

    static void PrepareArt(string name, float unitsWide, bool tile)
    {
        string path = ArtFolder + "/" + name + ".png";
        if (!File.Exists(path)) return;
        TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null) return;

        ti.GetSourceTextureWidthAndHeight(out int w, out int h);
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = Mathf.Max(1f, w / unitsWide);
        ti.alphaIsTransparency = true;
        ti.mipmapEnabled = false;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.filterMode = FilterMode.Point;
        ti.wrapMode = tile ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;

        TextureImporterSettings settings = new TextureImporterSettings();
        ti.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        ti.SetTextureSettings(settings);
        ti.SaveAndReimport();
    }

    static Sprite LoadSprite(string name)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>(ArtFolder + "/" + name + ".png");
    }

    static Sprite KitSquare()
    {
        // Plain shapes: the 2D package's "Square" sprite, or Unity's built-in UI sprite as a fallback.
        return FindSquareSprite() ?? AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
    }

    static Sprite FindSquareSprite()
    {
        // The 2D package's "Square" sprite (what Create > 2D > Sprites > Square uses).
        foreach (string guid in AssetDatabase.FindAssets("Square t:Sprite"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                if (o is Sprite s && s.name == "Square") return s;
            }
        }
        return null;
    }

    static DialogueData LoadDialogue(string name)
    {
        DialogueData d = AssetDatabase.LoadAssetAtPath<DialogueData>(DialogueFolder + "/" + name + ".asset");
        if (d == null) Debug.LogError("[Level34Builder] Missing dialogue " + name);
        return d;
    }

    static DialogueNode N(Speaker speaker, string text, int attraction = 0, bool ends = false, params DialogueChoice[] choices)
    {
        DialogueNode node = new DialogueNode();
        node.speaker = speaker;
        node.text = text;
        node.attractionChange = attraction;
        node.endsDialogue = ends;
        node.choices = choices ?? new DialogueChoice[0];
        node.nextNode = -1;
        return node;
    }

    static DialogueChoice C(string text, int attraction, int next)
    {
        DialogueChoice c = new DialogueChoice();
        c.text = text;
        c.attractionChange = attraction;
        c.nextNode = next;
        return c;
    }

    static void MakeDialogue(string name, params DialogueNode[] nodes)
    {
        string path = DialogueFolder + "/" + name + ".asset";
        DialogueData data = AssetDatabase.LoadAssetAtPath<DialogueData>(path);
        if (data == null)
        {
            data = ScriptableObject.CreateInstance<DialogueData>();
            data.nodes = nodes;
            AssetDatabase.CreateAsset(data, path);
        }
        else
        {
            data.nodes = nodes;
            EditorUtility.SetDirty(data);
        }
    }

    // =====================================================================
    // Helpers
    // =====================================================================

    static void SaveScene(Scene scene)
    {
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static GameObject EnsureRoot(Scene scene, string name)
    {
        Transform t = Find(scene, name);
        if (t != null) return t.gameObject;
        GameObject go = new GameObject(name);
        SceneManager.MoveGameObjectToScene(go, scene);
        return go;
    }

    static Transform EnsureChild(Transform parent, string name)
    {
        Transform t = parent.Find(name);
        if (t != null) return t;
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        return go.transform;
    }

    static T GetOrAdd<T>(GameObject go) where T : Component
    {
        T c = go.GetComponent<T>();
        return c != null ? c : go.AddComponent<T>();
    }

    static Transform Find(Scene scene, string path)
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

    static SerializedProperty Prop(Object target, string field, out SerializedObject so)
    {
        so = new SerializedObject(target);
        SerializedProperty p = so.FindProperty(field);
        if (p == null) Debug.LogWarning($"[Level34Builder] {target.GetType().Name} has no field '{field}'");
        return p;
    }

    static void SetRef(Object target, string field, Object value)
    {
        SerializedProperty p = Prop(target, field, out SerializedObject so);
        if (p == null) return;
        p.objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void SetInt(Object target, string field, int value)
    {
        SerializedProperty p = Prop(target, field, out SerializedObject so);
        if (p == null) return;
        p.intValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void SetFloat(Object target, string field, float value)
    {
        SerializedProperty p = Prop(target, field, out SerializedObject so);
        if (p == null) return;
        p.floatValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void SetBool(Object target, string field, bool value)
    {
        SerializedProperty p = Prop(target, field, out SerializedObject so);
        if (p == null) return;
        p.boolValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void SetString(Object target, string field, string value)
    {
        SerializedProperty p = Prop(target, field, out SerializedObject so);
        if (p == null) return;
        p.stringValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
#endif
