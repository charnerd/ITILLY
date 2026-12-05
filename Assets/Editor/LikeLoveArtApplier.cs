#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menu: Like Like Love > Step 6 - Apply Art
// Put your chosen PNGs in Assets/Art/Use/ with these exact names, then run the menu item.
// Any file that's missing is simply skipped, so you can run it again after adding more.
//
//   player_boy.png   player_girl.png   crush_boy.png   crush_girl.png     (characters)
//   emote_heart.png  emote_bigheart.png  emote_sweat.png  emote_angry.png  (emotes over the crush)
//   floor_level1.png  floor_level2.png  bookshelf.png                     (tiles, optional)
public static class LikeLoveArtApplier
{
    const string ArtFolder = "Assets/Art/Use";
    const string KitPath = "Assets/Prefabs/LevelKit.prefab";
    const string Level1Path = "Assets/Scenes/Level1_FirstGlance.unity";
    const string Level2Path = "Assets/Scenes/Level2_StudyBuddies.unity";
    const string CharacterSelectPath = "Assets/Scenes/CharacterSelect.unity";

    const float CharacterHeight = 1.6f;   // world units
    const float EmoteSize = 0.7f;

    [MenuItem("Like Like Love/Step 6 - Apply Art")]
    public static void Step6()
    {
        if (!AssetDatabase.IsValidFolder(ArtFolder))
        {
            EditorUtility.DisplayDialog("Like Like Love", "Create the folder " + ArtFolder + " and put your PNGs in it first.", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        // 1. Import settings
        Prepare("player_boy", ImportKind.Character);
        Prepare("player_girl", ImportKind.Character);
        Prepare("crush_boy", ImportKind.Character);
        Prepare("crush_girl", ImportKind.Character);
        Prepare("emote_heart", ImportKind.Emote);
        Prepare("emote_bigheart", ImportKind.Emote);
        Prepare("emote_sweat", ImportKind.Emote);
        Prepare("emote_angry", ImportKind.Emote);
        Prepare("floor_level1", ImportKind.Tile);
        Prepare("floor_level2", ImportKind.Tile);
        Prepare("bookshelf", ImportKind.Tile);
        AssetDatabase.Refresh();

        int applied = 0;

        // 2. LevelKit prefab: characters, emotes, portraits
        GameObject root = PrefabUtility.LoadPrefabContents(KitPath);
        try
        {
            Sprite pBoy = Load("player_boy"), pGirl = Load("player_girl");
            Sprite cBoy = Load("crush_boy"), cGirl = Load("crush_girl");

            applied += SetupCharacter(root.transform.Find("Player"), CharacterAppearance.Role.Player, pBoy, pGirl);
            applied += SetupCharacter(root.transform.Find("Crush"), CharacterAppearance.Role.Crush, cBoy, cGirl);

            Transform crush = root.transform.Find("Crush");
            Transform emote = crush != null ? crush.Find("Emote") : null;
            CrushReaction reaction = crush != null ? crush.GetComponent<CrushReaction>() : null;
            Sprite heart = Load("emote_heart");
            Sprite bigHeart = Load("emote_bigheart") ?? heart;
            Sprite sweat = Load("emote_sweat");
            Sprite angry = Load("emote_angry") ?? sweat;

            if (reaction != null && heart != null)
            {
                SetRef(reaction, "smallHeart", heart);
                SetRef(reaction, "bigHeart", bigHeart);
                if (sweat != null) SetRef(reaction, "sweatDrop", sweat);
                if (angry != null) SetRef(reaction, "angryMark", angry);
                applied++;
            }
            if (emote != null && heart != null)
            {
                SpriteRenderer sr = emote.GetComponent<SpriteRenderer>();
                sr.sprite = heart;
                sr.color = Color.white;
                sr.sortingOrder = 10;
                emote.localScale = Vector3.one;
                emote.localPosition = new Vector3(0f, CharacterHeight * 0.75f, 0f);
            }

            DialogueManager dm = root.GetComponentInChildren<DialogueManager>(true);
            if (dm != null)
            {
                if (pBoy != null) SetRef(dm, "playerBoyPortrait", pBoy);
                if (pGirl != null) SetRef(dm, "playerGirlPortrait", pGirl);
                if (cBoy != null) SetRef(dm, "crushBoyPortrait", cBoy);
                if (cGirl != null) SetRef(dm, "crushGirlPortrait", cGirl);
                Transform portrait = dm.transform.root.Find("Canvas/DialoguePanel/Portrait");
                if (portrait != null) portrait.GetComponent<Image>().preserveAspect = true;
            }

            PrefabUtility.SaveAsPrefabAsset(root, KitPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }

        // 3. Character Select previews
        {
            Scene scene = EditorSceneManager.OpenScene(CharacterSelectPath, OpenSceneMode.Single);
            CharacterSelectController cs = Object.FindFirstObjectByType<CharacterSelectController>(FindObjectsInactive.Include);
            if (cs != null)
            {
                Sprite pBoy = Load("player_boy"), pGirl = Load("player_girl");
                Sprite cBoy = Load("crush_boy"), cGirl = Load("crush_girl");
                if (pBoy != null) SetRef(cs, "playerBoySprite", pBoy);
                if (pGirl != null) SetRef(cs, "playerGirlSprite", pGirl);
                if (cBoy != null) SetRef(cs, "crushBoySprite", cBoy);
                if (cGirl != null) SetRef(cs, "crushGirlSprite", cGirl);

                foreach (string n in new[] { "Canvas/PlayerPreview", "Canvas/CrushPreview" })
                {
                    Transform t = Find(scene, n);
                    if (t == null) continue;
                    Image img = t.GetComponent<Image>();
                    img.color = Color.white;
                    img.preserveAspect = true;
                }
                applied++;
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        // 4. Floors and shelves
        applied += TileLevel(Level1Path, "floor_level1", null);
        applied += TileLevel(Level2Path, "floor_level2", "bookshelf");

        EditorUtility.DisplayDialog("Like Like Love",
            "Step 6 done: art applied to " + applied + " places.\n\nAny PNG names that weren't in " + ArtFolder + " were skipped.", "OK");
    }

    // ---------------- Pieces ----------------

    enum ImportKind { Character, Emote, Tile }

    static void Prepare(string name, ImportKind kind)
    {
        string path = ArtFolder + "/" + name + ".png";
        if (!File.Exists(path)) return;

        TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null) return;

        ti.GetSourceTextureWidthAndHeight(out int w, out int h);
        float ppu;
        switch (kind)
        {
            case ImportKind.Character: ppu = h / CharacterHeight; break;
            case ImportKind.Emote: ppu = w / EmoteSize; break;
            default: ppu = w; break;   // one tile = one world unit
        }

        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = Mathf.Max(1f, ppu);
        ti.alphaIsTransparency = true;
        ti.mipmapEnabled = false;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.filterMode = w <= 64 ? FilterMode.Point : FilterMode.Bilinear;   // crisp pixel art
        ti.wrapMode = kind == ImportKind.Tile ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;

        TextureImporterSettings settings = new TextureImporterSettings();
        ti.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;   // required for tiled floors
        settings.spriteAlignment = kind == ImportKind.Character ? (int)SpriteAlignment.BottomCenter : (int)SpriteAlignment.Center;
        ti.SetTextureSettings(settings);

        ti.SaveAndReimport();
    }

    static Sprite Load(string name)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>(ArtFolder + "/" + name + ".png");
    }

    static int SetupCharacter(Transform t, CharacterAppearance.Role role, Sprite boy, Sprite girl)
    {
        if (t == null || (boy == null && girl == null)) return 0;

        SpriteRenderer sr = t.GetComponent<SpriteRenderer>();
        sr.color = Color.white;
        sr.sortingOrder = 2;
        sr.sprite = role == CharacterAppearance.Role.Player ? (boy ?? girl) : (girl ?? boy);

        // Sprites are bottom-anchored, so lift the collider to cover the lower body.
        BoxCollider2D col = t.GetComponent<BoxCollider2D>();
        if (col != null)
        {
            col.size = new Vector2(0.8f, 0.8f);
            col.offset = new Vector2(0f, 0.4f);
        }

        CharacterAppearance app = t.GetComponent<CharacterAppearance>();
        if (app == null) app = t.gameObject.AddComponent<CharacterAppearance>();

        SerializedObject so = new SerializedObject(app);
        so.FindProperty("role").enumValueIndex = (int)role;
        so.FindProperty("spriteRenderer").objectReferenceValue = sr;
        if (boy != null) so.FindProperty("boySprite").objectReferenceValue = boy;
        if (girl != null) so.FindProperty("girlSprite").objectReferenceValue = girl;
        so.ApplyModifiedPropertiesWithoutUndo();
        return 1;
    }

    static int TileLevel(string scenePath, string floorName, string shelfName)
    {
        bool hasFloor = floorName != null && File.Exists(ArtFolder + "/" + floorName + ".png");
        bool hasShelf = shelfName != null && File.Exists(ArtFolder + "/" + shelfName + ".png");
        if (!hasFloor && !hasShelf) return 0;
        int count = 0;

        Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        // Load AFTER opening the scene: opening unloads unreferenced assets.
        Sprite floor = hasFloor ? Load(floorName) : null;
        Sprite shelf = hasShelf ? Load(shelfName) : null;

        if (floor != null)
        {
            Transform ground = Find(scene, "Ground");
            if (ground != null)
            {
                Vector2 size = new Vector2(ground.localScale.x, ground.localScale.y);
                if (size.x <= 1.01f && size.y <= 1.01f) size = new Vector2(30f, 20f);   // already tiled before
                SpriteRenderer sr = ground.GetComponent<SpriteRenderer>();
                sr.sprite = floor;
                sr.color = Color.white;
                sr.drawMode = SpriteDrawMode.Tiled;
                ground.localScale = Vector3.one;
                sr.size = size;
                count++;
            }
        }

        if (shelf != null)
        {
            foreach (GameObject go in scene.GetRootGameObjects())
            {
                if (!go.name.StartsWith("Shelf")) continue;
                Vector2 size = new Vector2(go.transform.localScale.x, go.transform.localScale.y);
                SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
                if (sr.drawMode == SpriteDrawMode.Tiled) size = sr.size;   // already done
                sr.sprite = shelf;
                sr.color = Color.white;
                sr.drawMode = SpriteDrawMode.Tiled;
                go.transform.localScale = Vector3.one;
                sr.size = size;
                BoxCollider2D col = go.GetComponent<BoxCollider2D>();
                if (col != null) { col.size = size; col.offset = Vector2.zero; }
                count++;
            }
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        return count;
    }

    // ---------------- Helpers ----------------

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

    static void SetRef(Object target, string field, Object value)
    {
        SerializedObject so = new SerializedObject(target);
        SerializedProperty p = so.FindProperty(field);
        if (p == null) { Debug.LogWarning($"[ArtApplier] {target.GetType().Name} has no field '{field}'"); return; }
        p.objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
#endif
