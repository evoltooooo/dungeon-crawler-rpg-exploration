using UnityEngine;

public class InteractionDetector : MonoBehaviour
{
    public Chest CurrentChest { get; private set; }
    public TeleportPortal CurrentTeleportPortal { get; private set; }
    public LeverController CurrentLever { get; private set; }
    public NumberPuzzle CurrentNumberPuzzle { get; private set; }


    private void Start()
    {
        InputManager.Instance.OnInteract += HandleInteract;
    }


    private void OnDestroy()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnInteract -= HandleInteract;
        }
    }


    private void HandleInteract()
    {
        // CHEST
        if (CurrentChest != null)
        {
            CurrentChest.Open();
            return;
        }


        // LEVER
        if (CurrentLever != null)
        {
            CurrentLever.Interact();
            return;
        }


        // NUMBER PUZZLE
        if (CurrentNumberPuzzle != null)
        {
            CurrentNumberPuzzle.Interact();
            return;
        }
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        Chest chest = other.GetComponent<Chest>();

        if (chest != null)
        {
            CurrentChest = chest;
            chest.ShowIcon();

            Debug.Log("Chest terdeteksi");
            return;
        }


        LeverController lever =
            other.GetComponent<LeverController>();

        if (lever != null)
        {
            CurrentLever = lever;
            lever.ShowIcon();

            Debug.Log("Lever terdeteksi");
            return;
        }


        NumberPuzzle number =
            other.GetComponent<NumberPuzzle>();

        if (number != null)
        {
            CurrentNumberPuzzle = number;
            number.ShowIcon();

            Debug.Log("Number Puzzle terdeteksi");
            return;
        }
    }


    private void OnTriggerExit2D(Collider2D other)
    {
        Chest chest = other.GetComponent<Chest>();

        if (chest != null)
        {
            chest.HideIcon();

            if (chest == CurrentChest)
            {
                CurrentChest = null;
            }

            return;
        }


        LeverController lever =
            other.GetComponent<LeverController>();

        if (lever != null)
        {
            lever.HideIcon();

            if (lever == CurrentLever)
            {
                CurrentLever = null;
            }
        }


        NumberPuzzle number =
            other.GetComponent<NumberPuzzle>();

        if (number != null)
        {
            number.HideIcon();

            if (number == CurrentNumberPuzzle)
            {
                CurrentNumberPuzzle = null;
            }

            return;
        }
    }
}