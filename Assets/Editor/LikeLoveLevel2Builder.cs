#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Menu: Like Like Love > Step 5 - Build Level 2 (Study Buddies)
// Builds the library level: LevelKit, dialogue assets, activities, shelves, hazards and the 3:00 timer.
// Safe to run more than once: it reuses objects and dialogue files that already exist.
public static class LikeLoveLevel2Builder
{
    const string KitPath = "Assets/Prefabs/LevelKit.prefab";
    const string ScenePath = "Assets/Scenes/Level2_StudyBuddies.unity";
    const string DialogueFolder = "Assets/Dialogue";

    static Sprite square;
    static Sprite circle;
    static int interactableLayer;

    [MenuItem("Like Like Love/Step 5 - Build Level 2 (Study Buddies)")]
    public static void Step5()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        GameObject kitAsset = AssetDatabase.LoadAssetAtPath<GameObject>(KitPath);
        if (kitAsset == null)
        {
            EditorUtility.DisplayDialog("Like Like Love", "Couldn't find " + KitPath, "OK");
            return;
        }

        interactableLayer = LayerMask.NameToLayer("Interactable");
        if (interactableLayer < 0)
        {
            EditorUtility.DisplayDialog("Like Like Love", "The 'Interactable' layer is missing.", "OK");
            return;
        }

        square = kitAsset.transform.Find("Player").GetComponent<SpriteRenderer>().sprite;
        circle = kitAsset.transform.Find("Crush/Emote").GetComponent<SpriteRenderer>().sprite;

        // ---------------- Dialogue ----------------
        DialogueData intro = MakeDialogue("L2_Intro",
            N(Speaker.Narrator, "Midterms. The library closes in 3 minutes, and {crush} is at your usual table.", 0, true));

        DialogueData chat = MakeDialogue("L2_Chat",
            N(Speaker.Crush, "Oh, hey {player}! Are you studying for the same exam?", 0, false,
                C("Yeah, want to study together?", 8, 1),
                C("Nah, I'm just here for the free Wi-Fi.", -3, 2),
                C("Only if you quiz me. I learn better with good company.", 6, 3)),
            N(Speaker.Crush, "I'd love that. Pull up a chair.", 0, true),
            N(Speaker.Crush, "...Okay then.", 0, true),
            N(Speaker.Crush, "Smooth. Fine, first question: what's the capital of Flirting?", 0, true));

        DialogueData repeat = MakeDialogue("L2_Repeat",
            N(Speaker.Crush, "Shh, the librarian is watching us!", 0, true));

        DialogueData joke = MakeDialogue("L2_Joke",
            N(Speaker.Player, "Why did the computer science student go broke?"),
            N(Speaker.Crush, "Why?", 0, false,
                C("Because they used up all their cache.", 5, 2),
                C("They kept getting stack overflow... on their credit card.", -2, 3)),
            N(Speaker.Crush, "Okay, that was actually funny. Don't tell anyone I laughed.", 0, true),
            N(Speaker.Crush, "...I'm going back to my notes.", 0, true));

        DialogueData finale = MakeDialogue("L2_Finale",
            N(Speaker.Player, "Same table tomorrow? I could use a study buddy."),
            N(Speaker.Crush, "Only if you give me your number so I can make sure you show up.", 2),
            N(Speaker.Narrator, "You got {their} number.", 0, true));

        AssetDatabase.SaveAssets();

        // ---------------- Scene ----------------
        Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        // Opening a scene unloads assets nothing references yet, which would turn the dialogue
        // objects created above into dead references. Reload them from disk.
        intro = LoadDialogue("L2_Intro");
        chat = LoadDialogue("L2_Chat");
        repeat = LoadDialogue("L2_Repeat");
        joke = LoadDialogue("L2_Joke");
        finale = LoadDialogue("L2_Finale");

        // The LevelKit brings its own camera, so remove the scene's default one.
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == "Main Camera" && root.GetComponent<Camera>() != null) Object.DestroyImmediate(root);
        }

        Transform kitT = FindInScene(scene, "LevelKit");
        GameObject kit = kitT != null ? kitT.gameObject : (GameObject)PrefabUtility.InstantiatePrefab(kitAsset, scene);
        kit.name = "LevelKit";
        kit.transform.position = Vector3.zero;

        Transform player = kit.transform.Find("Player");
        Transform crush = kit.transform.Find("Crush");
        player.localPosition = new Vector3(-11f, -2f, 0f);
        crush.localPosition = new Vector3(9f, 3f, 0f);

        // Camera bounds for a 30x20 library
        CameraFollow cam = kit.transform.Find("Main Camera").GetComponent<CameraFollow>();
        SetBool(cam, "useBounds", true);
        SetBool(cam, "lockY", false);
        SetFloat(cam, "minX", -6f);
        SetFloat(cam, "maxX", 6f);
        SetFloat(cam, "minY", -5f);
        SetFloat(cam, "maxY", 5f);

        // Level settings: index 1, 3:00 timer
        LevelManager lm = kit.transform.Find("LevelManager").GetComponent<LevelManager>();
        SetInt(lm, "levelIndex", 1);
        SetString(lm, "levelTitle", "Level 2: Study Buddies");
        SetString(lm, "objective", "Study with {crush} before the library closes. Fill the heart line, then ask for {their} number.");
        SetRef(lm, "introDialogue", intro);
        SetBool(lm, "useTimeLimit", true);
        SetFloat(lm, "timeLimitSeconds", 180f);

        AttractionMeter meter = kit.transform.Find("AttractionMeter").GetComponent<AttractionMeter>();
        SetInt(meter, "startingAttraction", 15);
        SetInt(meter, "requiredAttraction", 55);

        // Crush: normal chat
        DialogueTrigger chatTrigger = GetOrAdd<DialogueTrigger>(crush.gameObject);
        SetString(chatTrigger, "promptText", "Talk to {crush}");
        SetRef(chatTrigger, "dialogue", chat);
        SetRef(chatTrigger, "repeatDialogue", repeat);
        SetBool(chatTrigger, "oneTimeOnly", false);
        SetBool(chatTrigger, "requiresAttractionGoal", false);
        SetBool(chatTrigger, "completesLevel", false);

        // Crush: finale (slightly left so it wins over the normal chat once unlocked)
        Transform finaleT = crush.Find("FinaleTrigger");
        GameObject finaleGo = finaleT != null ? finaleT.gameObject : new GameObject("FinaleTrigger");
        finaleGo.transform.SetParent(crush, false);
        finaleGo.transform.localPosition = new Vector3(-0.6f, 0f, 0f);
        finaleGo.layer = interactableLayer;
        GetOrAdd<BoxCollider2D>(finaleGo).isTrigger = true;
        DialogueTrigger finaleTrigger = GetOrAdd<DialogueTrigger>(finaleGo);
        SetString(finaleTrigger, "promptText", "Ask for {their} number");
        SetRef(finaleTrigger, "dialogue", finale);
        SetBool(finaleTrigger, "oneTimeOnly", true);
        SetBool(finaleTrigger, "requiresAttractionGoal", true);
        SetBool(finaleTrigger, "completesLevel", true);

        // ---------------- Library layout ----------------
        Color shelfBrown = new Color(0.36f, 0.22f, 0.12f);
        MakeSprite(scene, "Ground", new Vector3(0f, 0f, 0f), new Vector3(30f, 20f, 1f), new Color(0.87f, 0.8f, 0.68f), square, -10);
        MakeShelf(scene, "Shelf1", new Vector3(-5f, 5f, 0f), new Vector3(1f, 6f, 1f), shelfBrown);
        MakeShelf(scene, "Shelf2", new Vector3(0f, -5f, 0f), new Vector3(1f, 6f, 1f), shelfBrown);
        MakeShelf(scene, "Shelf3", new Vector3(4f, 6f, 0f), new Vector3(1f, 4f, 1f), shelfBrown);
        MakeShelf(scene, "Shelf4", new Vector3(-9f, -7f, 0f), new Vector3(6f, 1f, 1f), shelfBrown);

        // ---------------- Activities (+ points) ----------------
        MakeActivity(scene, "SharedNotes", new Vector3(-8f, 4f, 0f), new Vector3(0.6f, 0.6f, 1f), Color.white,
            "Share your notes with {them}", 8, 1, 0f, 1f, -3,
            "{crush}: \"Your handwriting is so neat!\"", "", true);

        MakeActivity(scene, "CoffeeMachine", new Vector3(-12f, -5f, 0f), new Vector3(1f, 1.4f, 1f), new Color(0.25f, 0.15f, 0.1f),
            "Sneak {them} a coffee", 8, 1, 0f, 1f, -3,
            "{crush} grinned. \"You're a lifesaver.\"", "", false);

        MakeActivity(scene, "LostBook", new Vector3(2f, 1.5f, 0f), new Vector3(0.5f, 0.6f, 1f), new Color(0.2f, 0.4f, 0.9f),
            "Find the book {they} needs", 6, 1, 0f, 1f, -3,
            "Found it! {crush} looks impressed.", "", true);

        MakeActivity(scene, "QuizCards", new Vector3(12f, -3f, 0f), new Vector3(0.6f, 0.6f, 1f), new Color(1f, 0.85f, 0.2f),
            "Quiz {them} with flashcards", 8, 1, 0f, 1f, -3,
            "{crush} got every answer right. High five!", "", true);

        MakeActivity(scene, "PassANote", new Vector3(6f, -1.5f, 0f), new Vector3(0.5f, 0.5f, 1f), new Color(1f, 0.6f, 0.8f),
            "Pass {them} a note", 5, 3, 5f, 0.6f, -3,
            "{crush} smiled and wrote back.", "{crush} didn't notice the note...", false);

        // Study table: one-time CS joke conversation
        GameObject table = MakeSprite(scene, "StudyTable", new Vector3(9f, 0.8f, 0f), new Vector3(3f, 0.8f, 1f), shelfBrown, square, 0);
        table.layer = interactableLayer;
        GetOrAdd<BoxCollider2D>(table).isTrigger = true;
        DialogueTrigger jokeTrigger = GetOrAdd<DialogueTrigger>(table);
        SetString(jokeTrigger, "promptText", "Tell {crush} a CS joke");
        SetRef(jokeTrigger, "dialogue", joke);
        SetBool(jokeTrigger, "oneTimeOnly", true);

        // ---------------- Hazards (- points) ----------------
        MakeHazard(scene, "Librarian", new Vector3(-2f, 0f, 0f), new Vector3(1f, 1.3f, 1f), new Color(0.45f, 0.3f, 0.55f), square,
            new Vector2(-6f, 0f), new Vector2(6f, 0f), 2.5f, 0.6f,
            new[]
            {
                "Shhh! The librarian glared at you.",
                "\"This is a LIBRARY!\" {crush} giggled awkwardly.",
                "You got shushed in front of {crush}..."
            });

        MakeHazard(scene, "BookCart", new Vector3(8f, -6f, 0f), new Vector3(1.2f, 0.8f, 1f), new Color(0.6f, 0.35f, 0.2f), square,
            new Vector2(-4f, 0f), new Vector2(4f, 0f), 3.5f, 0.3f,
            new[]
            {
                "A runaway book cart clipped you!",
                "You tripped over the book cart. {crush} saw everything.",
                "Books everywhere. Smooth."
            });

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        EditorUtility.DisplayDialog("Like Like Love",
            "Step 5 done: Level 2 (Study Buddies) built.\n\nPress Play in Level2_StudyBuddies to test.", "OK");
    }

    // ---------------- Builders ----------------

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
        DialogueChoice choice = new DialogueChoice();
        choice.text = text;
        choice.attractionChange = attraction;
        choice.nextNode = next;
        return choice;
    }

    static DialogueData MakeDialogue(string name, params DialogueNode[] nodes)
    {
        string path = DialogueFolder + "/" + name + ".asset";
        if (!AssetDatabase.IsValidFolder(DialogueFolder)) AssetDatabase.CreateFolder("Assets", "Dialogue");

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
        return data;
    }

    static DialogueData LoadDialogue(string name)
    {
        DialogueData d = AssetDatabase.LoadAssetAtPath<DialogueData>(DialogueFolder + "/" + name + ".asset");
        if (d == null) Debug.LogError("[Level2Builder] Missing dialogue " + name);
        return d;
    }

    static GameObject MakeSprite(Scene scene, string name, Vector3 pos, Vector3 scale, Color color, Sprite sprite, int order)
    {
        Transform existing = FindInScene(scene, name);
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

    static void MakeShelf(Scene scene, string name, Vector3 pos, Vector3 scale, Color color)
    {
        GameObject go = MakeSprite(scene, name, pos, scale, color, square, -5);
        go.layer = 0;
        GetOrAdd<BoxCollider2D>(go).isTrigger = false;   // solid: blocks the player
    }

    static void MakeActivity(Scene scene, string name, Vector3 pos, Vector3 scale, Color color,
        string prompt, int change, int maxUses, float cooldown, float chance, int fail,
        string successMsg, string failMsg, bool hideWhenUsed)
    {
        GameObject go = MakeSprite(scene, name, pos, scale, color, square, 0);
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
        // Children are scaled with the parent, so divide to get the right world distance.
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

    static Transform EnsureChild(Transform parent, string name)
    {
        Transform t = parent.Find(name);
        if (t != null) return t;
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        return go.transform;
    }

    // ---------------- Helpers ----------------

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

    static SerializedProperty Prop(Object target, string field, out SerializedObject so)
    {
        so = new SerializedObject(target);
        SerializedProperty p = so.FindProperty(field);
        if (p == null) Debug.LogWarning($"[Level2Builder] {target.GetType().Name} has no field '{field}'");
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
