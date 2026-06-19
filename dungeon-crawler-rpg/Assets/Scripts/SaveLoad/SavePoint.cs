using UnityEngine;
using UnityEngine.InputSystem;

public class SavePoint : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private GameObject interactIcon;

    private bool playerInRange;

    private void Awake()
    {
        if (interactIcon != null)
            interactIcon.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = true;

        if (interactIcon != null)
            interactIcon.SetActive(true);

        Debug.Log("Player masuk area Save Point. Tekan E untuk membuka menu save.");
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = false;

        if (interactIcon != null)
            interactIcon.SetActive(false);

        Debug.Log("Player keluar area Save Point.");
    }

    private void Update()
    {
        if (!playerInRange)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            OpenSaveMenu();
        }
    }

    private void OpenSaveMenu()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.CurrentState != GameState.Exploration)
            return;

        if (SaveLoadMenuUI.Instance == null)
        {
            Debug.LogError("SaveLoadMenuUI belum ada di scene.");
            return;
        }

        if (interactIcon != null)
            interactIcon.SetActive(false);

        SaveLoadMenuUI.Instance.OpenSaveMenu();

        Debug.Log("Menu save dibuka dari Save Point.");
    }
}