using System.Collections;
using System.Collections.Generic;
using Ink.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private CanvasGroup dialogueCanvasGroup;
    [SerializeField] private GameObject visualRoot;
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private GameObject namePanel;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private GameObject continueIcon;
    [SerializeField] private Image portraitImage;

    [Header("Animators")]
    [SerializeField] private Animator portraitAnimator;
    [SerializeField] private Animator layoutAnimator;

    [Header("Choices")]
    [SerializeField] private Transform choiceContainer;
    [SerializeField] private GameObject choicePrefab;

    [Header("Typing")]
    [SerializeField] private float typingSpeed = 0.03f;

    private bool isTyping;
    private bool waitingForChoices;
    private Coroutine typingCoroutine;
    private string currentLine;
    private bool isHiddenByCutscene;


    private readonly List<GameObject> spawnedChoices = new();

    private void Start()
    {
        DialogueManager.Instance.RegisterUI(this);

        DialogueManager.Instance.OnNewLine += ShowLine;
        DialogueManager.Instance.OnChoices += ShowChoices;
        DialogueManager.Instance.OnDialogueEnd += Hide;
        DialogueManager.Instance.OnSpeaker += SetSpeaker;
        DialogueManager.Instance.OnPortrait += SetPortrait;
        DialogueManager.Instance.OnLayout += SetLayout;

        portraitImage.enabled = false;
        Hide();
    }

    // =========================
    // LINE
    // =========================

    private void ShowLine(string line)
    {
        if (isHiddenByCutscene)
        {
            return;
        }

        panel.SetActive(true);
        currentLine = line;
        
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        typingCoroutine = StartCoroutine(TypeLine(line));
    }

    private IEnumerator TypeLine(string line)
    {
        isTyping = true;
        dialogueText.text = "";
        continueIcon.SetActive(false);

        foreach (char c in line)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
        continueIcon.SetActive(true);

        if (waitingForChoices)
        {
            waitingForChoices = false;
            DialogueManager.Instance.ShowCurrentChoices();
        }
    }

    public bool IsTyping()
    {
        return isTyping;
    }

    public void CompleteLine()
    {
        if (!isTyping) return;

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        dialogueText.text = currentLine;
        isTyping = false;
        continueIcon.SetActive(true);

        if (waitingForChoices)
        {
            waitingForChoices = false;
            DialogueManager.Instance.ShowCurrentChoices();
        }
    }

    public void HideVisual()
    {
        visualRoot.SetActive(false);
    }

    public void ShowVisual()
    {
        visualRoot.SetActive(true);
    }

    public void HideDialogueTemporarily()
    {
        panel.SetActive(true); 

        dialogueCanvasGroup.alpha = 0f;
        dialogueCanvasGroup.interactable = false;
        dialogueCanvasGroup.blocksRaycasts = false;
    }

    public void ShowDialogueTemporarily()
    {
        panel.SetActive(true); 

        dialogueCanvasGroup.alpha = 1f;
        dialogueCanvasGroup.interactable = true;
        dialogueCanvasGroup.blocksRaycasts = true;
    }
    // =========================
    // CHOICES
    // =========================

    public void SetWaitingForChoices(bool value)
    {
        waitingForChoices = value;
    }

    public bool HasChoicesVisible()
    {
        return spawnedChoices.Count > 0;
    }

    private void ShowChoices(List<Choice> choices)
    {
        ClearChoices();

        if (choices.Count == 0) return;

        for (int i = 0; i < choices.Count; i++)
        {
            int index = i;

            GameObject obj = Instantiate(choicePrefab, choiceContainer);
            obj.GetComponentInChildren<TextMeshProUGUI>().text = choices[i].text;

            Button button = obj.GetComponent<Button>();
            button.onClick.AddListener(() =>
            {
                DialogueManager.Instance.SelectChoice(index);
                EventSystem.current.SetSelectedGameObject(null);
            });

            spawnedChoices.Add(obj);
        }

        StartCoroutine(SelectFirstChoice());
    }

    private IEnumerator SelectFirstChoice()
    {
        yield return null;

        if (spawnedChoices.Count > 0)
        {
            EventSystem.current.SetSelectedGameObject(spawnedChoices[0]);
        }
    }

    // =========================
    // SPEAKER / PORTRAIT / LAYOUT
    // =========================

    public void SetSpeaker(string speaker)
    {
        if (speaker == "off")
        {
            namePanel.SetActive(false);
            return;
        }

        namePanel.SetActive(true);

        if (nameText != null)
            nameText.text = speaker;
    }

    public void SetPortrait(string spriteName)
    {
        if (spriteName == "off")
        {
            portraitImage.enabled = false;
            return;
        }

        portraitImage.enabled = true;

        if (portraitAnimator != null)
        {
            portraitAnimator.Play(spriteName);
        }
    }

    public void SetLayout(string layoutName)
    {
        if (layoutAnimator != null)
        {
            layoutAnimator.Play(layoutName);
        }
    }

    // =========================
    // CLEANUP
    // =========================

    private void ClearChoices()
    {
        EventSystem.current.SetSelectedGameObject(null);

        foreach (var c in spawnedChoices)
        {
            Destroy(c);
        }

        spawnedChoices.Clear();
    }

    private void Hide()
    {
        panel.SetActive(false);
        portraitImage.enabled = false;
        ClearChoices();
    }
}