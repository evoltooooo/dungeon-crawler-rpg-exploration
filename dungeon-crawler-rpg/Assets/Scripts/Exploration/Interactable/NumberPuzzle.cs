using UnityEngine;

public class NumberPuzzle : MonoBehaviour
{
    [Header("Sprites 0-9")]
    [SerializeField] private Sprite[] numberSprites;

    [Header("Interaction")]
    [SerializeField] private GameObject interactIcon;

    private SpriteRenderer spriteRenderer;

    public int CurrentNumber { get; private set; } = 0;


    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }


    private void Start()
    {
        UpdateSprite();

        if (interactIcon != null)
            interactIcon.SetActive(false);
    }


    public void Interact()
    {
        // Puzzle sudah selesai
        if (NumberPuzzleManager.Instance.IsSolved)
        {
            return;
        }


        CurrentNumber++;

        if (CurrentNumber > 9)
            CurrentNumber = 0;


        UpdateSprite();


        NumberPuzzleManager.Instance.CheckPuzzle();
    }


    private void UpdateSprite()
    {
        if (spriteRenderer != null &&
            numberSprites.Length > CurrentNumber)
        {
            spriteRenderer.sprite =
                numberSprites[CurrentNumber];
        }
    }


    public void ShowIcon()
    {
        if (NumberPuzzleManager.Instance.IsSolved)
            return;


        if (interactIcon != null)
            interactIcon.SetActive(true);
    }


    public void HideIcon()
    {
        if (interactIcon != null)
            interactIcon.SetActive(false);
    }
}