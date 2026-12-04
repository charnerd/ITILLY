using TMPro;
using UnityEngine;

// Put on the Player and on the Crush. Swaps the sprite + animator to match the
// boy/girl choices made in Character Select.
public class CharacterAppearance : MonoBehaviour
{
    public enum Role { Player, Crush }

    [SerializeField] private Role role = Role.Player;

    [Header("References (auto-found if left empty)")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;
    [SerializeField] private TextMeshPro nameLabel;     // optional world-space name tag

    [Header("Boy Look")]
    [SerializeField] private Sprite boySprite;
    [SerializeField] private RuntimeAnimatorController boyAnimator;

    [Header("Girl Look")]
    [SerializeField] private Sprite girlSprite;
    [SerializeField] private RuntimeAnimatorController girlAnimator;

    void Start()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (animator == null) animator = GetComponentInChildren<Animator>();

        SaveData save = GameManager.Instance != null ? GameManager.Instance.CurrentSave : null;
        if (save == null) return;

        bool isMale = role == Role.Player ? save.playerIsMale : save.crushIsMale;
        Apply(isMale);

        if (nameLabel != null)
        {
            nameLabel.text = role == Role.Player ? save.playerName : save.crushName;
        }
    }

    public void Apply(bool isMale)
    {
        Sprite sprite = isMale ? boySprite : girlSprite;
        RuntimeAnimatorController controller = isMale ? boyAnimator : girlAnimator;

        if (spriteRenderer != null && sprite != null) spriteRenderer.sprite = sprite;
        if (animator != null && controller != null) animator.runtimeAnimatorController = controller;
    }
}
