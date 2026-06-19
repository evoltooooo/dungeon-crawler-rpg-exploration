using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    [SerializeField] private GameObject visualCue;
    [SerializeField] private TextAsset inkJSON;
    [SerializeField] private ShopNPC shopNPC;

    private bool playerInRange;

    private void Start()
    {
        if (visualCue != null)
        {
            visualCue.SetActive(false);
        }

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
        if (!playerInRange)
            return;

        if (DialogueManager.Instance.DialogueIsPlaying)
            return;

        Debug.Log("START DIALOGUE");

        DialogueManager.Instance.StartDialogue(inkJSON, shopNPC);
    }

    private void Update()
    {
        if (visualCue != null)
        {
            visualCue.SetActive(playerInRange);
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D col)
    {

        if (col.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }
}