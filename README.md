# Like Like = Love

A 2D, level-based, story-driven romance game made in **Unity 6** for ITCS 4232 at UNC Charlotte.

You play as a university student with a crush. Build a connection with them across two levels, each one a new phase of the relationship. Talk, joke, help out and avoid awkward moments to raise your crush's **attraction meter**. Once it passes the level's heart line, the finale opens and you move on to the next phase.

---

## How to Play

1. Start a **New Game** and choose one of three save slots.
2. On **Character Select**, choose **Boy** or **Girl** for yourself and for your crush, then type names (optional).
3. In each level, walk around and press **E** on people and objects to interact.
4. Good choices and activities raise attraction. Bad choices and hazards lower it.
5. When the meter passes the **heart line**, talk to your crush again to finish the level.

### Controls

| Action | Key |
| --- | --- |
| Move | WASD / Arrow keys |
| Interact | E |
| Advance dialogue | E / Space / Enter |
| Pick a dialogue choice | Mouse click or 1, 2, 3 |
| Pause | Esc |

---

## Levels

| Level | Setting | Goal | Challenge |
| --- | --- | --- | --- |
| 1. First Glance | Campus quad, move-in week | Reach 40 attraction, then introduce yourself | Crowds and a frisbee thrower patrol the quad. Bumping into them costs attraction and freezes you briefly. |
| 2. Study Buddies | University library | Reach 55 attraction, then ask for their number | A 3:00 time limit before the library closes, a patrolling "shh" librarian, a runaway book cart, and bookshelves to navigate |

Each level has:
- a branching conversation with your crush
- one-time activities (sharing notes, buying coffee, helping pick up books)
- risky actions that can backfire (telling jokes, passing notes)

---

## Features

- **Boy/girl choice** for both the player and the crush. Sprites, dialogue portraits and pronouns in dialogue all update to match.
- **Attraction meter** with a threshold for each level. Heart and sweat-drop emotes show how the crush reacts.
- **Branching dialogue** with typewriter text and choices that change attraction
- **Hazards and time limits** as level challenges
- **Save system**: 3 save slots (JSON), Load Game, Continue, and Level Select to replay finished levels and beat your best score
- **Pause menu** with Save, Restart and Main Menu
- **Ending scene** with your total attraction and play time

---

## Running the Game

**Play the build:** download the latest zip from **Releases**, extract it, and run `I Think I Like Like You.exe`.

**Open in Unity:**
1. Install **Unity 6000.4.8f1** (Universal 2D / URP).
2. Clone this repo and open the folder in Unity Hub.
3. Open `Assets/Scenes/MainMenu.unity` and press **Play**.

Save files are stored in Unity's `Application.persistentDataPath` as `save_slot_0.json`, `save_slot_1.json` and `save_slot_2.json`.

---

## Project Structure

```
Assets/
├── Scripts/
│   ├── Core/          GameManager, SaveSystem, SaveData, AudioManager
│   ├── Player/        PlayerMovement, PlayerInteractor, CameraFollow, CharacterAppearance
│   ├── Relationship/  AttractionMeter, CrushReaction, InteractableActivity, AwkwardHazard
│   ├── Dialogue/      DialogueData (ScriptableObject), DialogueManager, DialogueTrigger
│   ├── Levels/        LevelManager (intro, timer, complete/fail)
│   ├── Minigames/     Photo and salsa rhythm minigames (built, not yet used in a level)
│   └── UI/            Main menu, save slots, level select, character select, pause, toast, ending
├── Editor/            Scene-building and art-import tools (Like Like Love menu)
├── Dialogue/          Conversation assets for each level
├── Prefabs/           LevelKit (player, crush, camera, HUD, managers)
├── Art/Use/           Sprites used in the game
└── Scenes/            MainMenu, CharacterSelect, Level1_FirstGlance, Level2_StudyBuddies, Ending
```

---

## Future Work

- **Audio.** Music and sound effects (planned in GarageBand). The audio manager and sound hooks are already in place.
- More art for activities and hazards, and walking animations

---

## Credits

- **Design and development:** Charles Diggs ([@charnerd](https://github.com/charnerd))
- **Character, floor and bookshelf sprites:** [Tiny Dungeon](https://kenney.nl/assets/tiny-dungeon) by **Kenney** (CC0 1.0). The second crush character is a recolor of a Tiny Dungeon sprite.
- **Emote sprites:** heart, big heart, sweat drop and anger icons, original pixel art made for this project
- **Engine:** Unity 6 (6000.4.8f1), TextMeshPro
