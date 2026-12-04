using TMPro;
using UnityEngine;
using UnityEngine.UI;

// CharacterSelect scene: pick boy/girl for you and your crush, type names, then Start.
// Hook the 4 choice buttons to SetPlayerBoy/SetPlayerGirl/SetCrushBoy/SetCrushGirl.
public class CharacterSelectController : MonoBehaviour
{
    [Header("Previews")]
    [SerializeField] private Image playerPreview;
    [SerializeField] private Image crushPreview;
    [SerializeField] private Sprite playerBoySprite;
    [SerializeField] private Sprite playerGirlSprite;
    [SerializeField] private Sprite crushBoySprite;
    [SerializeField] private Sprite crushGirlSprite;

    [Header("Names")]
    [SerializeField] private TMP_InputField playerNameInput;
    [SerializeField] private TMP_InputField crushNameInput;
    [SerializeField] private string defaultPlayerName = "You";
    [SerializeField] private string defaultCrushBoyName = "Marcus";
    [SerializeField] private string defaultCrushGirlName = "Maya";
    [SerializeField] private int maxNameLength = 12;

    [Header("Selection Highlight (optional)")]
    [SerializeField] private Image playerBoyButtonImage;
    [SerializeField] private Image playerGirlButtonImage;
    [SerializeField] private Image crushBoyButtonImage;
    [SerializeField] private Image crushGirlButtonImage;
    [SerializeField] private Color selectedColor = new Color(1f, 0.6f, 0.75f);
    [SerializeField] private Color unselectedColor = Color.white;

    private bool playerIsMale = true;
    private bool crushIsMale = false;

    void Start()
    {
        if (playerNameInput != null) playerNameInput.characterLimit = maxNameLength;
        if (crushNameInput != null) crushNameInput.characterLimit = maxNameLength;
        Refresh();
    }

    public void SetPlayerBoy() { playerIsMale = true; Refresh(); }
    public void SetPlayerGirl() { playerIsMale = false; Refresh(); }
    public void SetCrushBoy() { crushIsMale = true; Refresh(); }
    public void SetCrushGirl() { crushIsMale = false; Refresh(); }

    private void Refresh()
    {
        if (playerPreview != null) playerPreview.sprite = playerIsMale ? playerBoySprite : playerGirlSprite;
        if (crushPreview != null) crushPreview.sprite = crushIsMale ? crushBoySprite : crushGirlSprite;

        Highlight(playerBoyButtonImage, playerIsMale);
        Highlight(playerGirlButtonImage, !playerIsMale);
        Highlight(crushBoyButtonImage, crushIsMale);
        Highlight(crushGirlButtonImage, !crushIsMale);

        // Show the default crush name as placeholder text so players know they can leave it blank.
        if (crushNameInput != null && crushNameInput.placeholder is TextMeshProUGUI placeholder)
        {
            placeholder.text = DefaultCrushName();
        }
    }

    private void Highlight(Image image, bool selected)
    {
        if (image != null) image.color = selected ? selectedColor : unselectedColor;
    }

    private string DefaultCrushName()
    {
        return crushIsMale ? defaultCrushBoyName : defaultCrushGirlName;
    }

    public void OnStartButton()
    {
        string playerName = Clean(playerNameInput, defaultPlayerName);
        string crushName = Clean(crushNameInput, DefaultCrushName());
        GameManager.Instance.StartNewGame(playerIsMale, crushIsMale, playerName, crushName);
    }

    public void OnBackButton()
    {
        GameManager.Instance.GoToMainMenu();
    }

    private static string Clean(TMP_InputField field, string fallback)
    {
        if (field == null) return fallback;
        string value = field.text.Trim();
        return string.IsNullOrEmpty(value) ? fallback : value;
    }
}
