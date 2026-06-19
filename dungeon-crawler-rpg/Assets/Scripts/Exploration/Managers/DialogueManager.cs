using System;
using System.Collections;
using System.Collections.Generic;
using Ink.Runtime;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    public bool DialogueIsPlaying { get; private set; }

    private DialogueUI dialogueUI;
    private Story currentStory;
    private bool isProcessingLine;
    private bool isCutscene;
    private bool isBlackScreen;

    public event Action<string> OnSpeaker;
    public event Action<string> OnPortrait;
    public event Action<string> OnLayout;
    public event Action<string> OnNewLine;

    private List<Choice> pendingChoices;
    public event Action<List<Choice>> OnChoices;

    public event Action OnDialogueEnd;

    private ShopNPC currentShopNPC;
    private bool pausedForShop;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void RegisterUI(DialogueUI ui)
    {
        dialogueUI = ui;
    }

    public void StartCutscene(TextAsset ink)
    {
        isCutscene = true;

        currentShopNPC = null;

        EnterDialogue(ink);
    }

    public void EnterDialogue(TextAsset inkJSON)
    {
        currentStory = new Story(inkJSON.text);

        InkGlobalsManager.Instance.SyncVariables(currentStory);

        DialogueIsPlaying = true;

        if (isCutscene)
            GameManager.Instance.SetState(GameState.Cutscene);
        else
            GameManager.Instance.SetState(GameState.Dialogue);

        UIStackManager.Instance.Push(UIState.Dialogue);

        Continue();
    }

    public void ShowUI()
    {
        if (dialogueUI != null)
            dialogueUI.ShowVisual();
    }

    public void HideUI()
    {
        if (dialogueUI != null)
            dialogueUI.HideVisual();
    }

    public void StartDialogue(TextAsset inkJSON, ShopNPC npc = null)
    {
        isCutscene = false;

        currentShopNPC = npc;

        EnterDialogue(inkJSON);
    }

    public void EnterDialogueMode(TextAsset inkJSON)
    {
        EnterDialogue(inkJSON);
    }

    public void ExitDialogue()
    {
        DialogueIsPlaying = false;

        InkGlobalsManager.Instance.SaveVariables(currentStory);

        currentStory = null;
        pendingChoices = null;
        currentShopNPC = null;

        UIStackManager.Instance.Pop();

        GameManager.Instance.SetState(GameState.Exploration);

        isCutscene = false;

        OnDialogueEnd?.Invoke();
    }

    public void Continue()
    {
        if (isProcessingLine) return;

        StartCoroutine(ContinueRoutine());
    }

    private IEnumerator ContinueRoutine()
    {
        if (pausedForShop || isProcessingLine)
            yield break;

        isProcessingLine = true;

        while (currentStory != null && currentStory.canContinue)
        {
            string line = currentStory.Continue();

            yield return HandleTags(currentStory.currentTags);

            if (!string.IsNullOrWhiteSpace(line))
            {
                OnNewLine?.Invoke(line);

                HandleChoices();

                isProcessingLine = false;
                yield break;
            }
        }

        isProcessingLine = false;
        ExitDialogue();
    }
    private void HandleChoices()
    {
        pendingChoices = currentStory.currentChoices;

        if (pendingChoices.Count > 0)
        {
            if (dialogueUI != null)
            {
                dialogueUI.SetWaitingForChoices(true);
            }
        }
    }

    public void ShowCurrentChoices()
    {
        if (pendingChoices != null && pendingChoices.Count > 0)
        {
            OnChoices?.Invoke(pendingChoices);
        }
    }

    public void SelectChoice(int index)
    {
        if (isProcessingLine) return;

        OnChoices?.Invoke(new List<Choice>());

        currentStory.ChooseChoiceIndex(index);
        Continue();
    }

    private IEnumerator HandleTags(List<string> tags)
    {
        foreach (string tag in tags)
        {
            yield return ParseTag(tag);
        }
    }

    private IEnumerator ParseTag(string tag)
    {
        string[] split = tag.Split(':', 2);

        if (split.Length != 2)
        {
            Debug.LogWarning($"Invalid tag: {tag}");
            yield break;
        }

        string key = split[0].Trim();
        string value = split[1].Trim();

        if (IsDialogueTag(key))
        {
            HandleDialogueTag(key, value);
            yield break;
        }

        if (IsSystemTag(key))
        {
            HandleSystemTag(key, value);
            yield break;
        }

        yield return HandleCutsceneTag(key, value);
    }

    private bool IsDialogueTag(string key)
    {
        return key == "speaker" || key == "sprite" || key == "layout";
    }

    private bool IsSystemTag(string key)
    {
        return key == "shop";
    }

    private void HandleDialogueTag(string key, string value)
    {
        switch (key)
        {
            case "speaker":
                OnSpeaker?.Invoke(value);
                break;

            case "sprite":
                OnPortrait?.Invoke(value);
                break;

            case "layout":
                OnLayout?.Invoke(value);
                break;
        }
    }

    private IEnumerator HandleCutsceneTag(string key, string value)
    {
        switch (key)
        {
            case "move":
            {
                string[] args = value.Split(',');

                if (args.Length < 2)
                {
                    Debug.LogError($"Invalid move tag: {value}");
                    yield break;
                }

                string actorId = args[0].Trim();
                string pointId = args[1].Trim();

                Debug.Log($"MOVE TAG -> actor={actorId} point={pointId}");

                Debug.Log("Processor: " + CutsceneCommandProcessor.Instance);
                Debug.Log("PointManager: " + PointManager.Instance);
                Debug.Log("GridManager: " + GridManager.Instance);

                yield return CutsceneCommandProcessor.Instance.ExecuteMove(actorId, pointId);
                yield break;
            }

            case "blackscreen":
            {
                if (value == "on")
                {
                    isBlackScreen = true;
                    yield return FadeManager.Instance.FadeBlackIn();
                }
                else
                {
                    yield return FadeManager.Instance.FadeBlackOut();
                    isBlackScreen = false;
                }

                yield break;
            }

            case "wait":
            {
                if (!float.TryParse(value, out float duration))
                    yield break;

                dialogueUI?.HideDialogueTemporarily();

                yield return new WaitForSeconds(duration);

                dialogueUI?.ShowDialogueTemporarily();

                yield break;
            }

            case "spawnnpc":
            {
                string[] args = value.Split(',');

                string npcId =
                    args[0].Trim();

                string pointId =
                    args[1].Trim();

                CutsceneCommandProcessor.Instance
                    .ExecuteSpawnNPC(
                        npcId,
                        pointId);

                yield break;
            }

            case "teleport":
            {
                string[] args = value.Split(',');

                if (args.Length < 2)
                    yield break;

                string actorId = args[0].Trim();
                string pointId = args[1].Trim();

                CutsceneCommandProcessor.Instance
                    .ExecuteTeleport(
                        actorId,
                        pointId);

                yield break;
            }

            case "face":
            {
                string[] args = value.Split(',');

                if (args.Length < 2)
                    yield break;

                string actorId = args[0].Trim();
                string direction = args[1].Trim();

                CutsceneCommandProcessor.Instance
                    .ExecuteFace(
                        actorId,
                        direction);

                yield break;
            }

            case "loadscene":
            {
                string[] args = value.Split(',');

                if (args.Length < 2)
                    yield break;

                string sceneName =
                    args[0].Trim();

                string spawnPoint =
                    args[1].Trim();

                yield return CutsceneCommandProcessor
                    .Instance
                    .ExecuteLoadScene(
                        sceneName,
                        spawnPoint);

                yield break;
            }

            case "flag":
            {
                EventFlagManager.Instance.SetFlag(value);

                yield break;
            }

            case "quest":
            {
                string[] args =
                    value.Split(',');

                if (args.Length < 2)
                    yield break;

                string action =
                    args[0].Trim();

                string questId =
                    args[1].Trim();

                switch (action)
                {
                    case "start":
                        QuestDatabase.Instance
                            .StartQuestById(questId);
                        break;

                    case "complete":
                        QuestDatabase.Instance
                            .CompleteQuestById(questId);
                        break;
                }

                yield break;
            }
        }

        yield break;
    }

    private bool HandleSystemTag(string key, string value)
    {
        switch (key)
        {
            case "shop":
                if (value == "open")
                {
                    OpenShop();
                }
                return true;
        }

        return false;
    }

    public void SetShopNPC(ShopNPC npc)
    {
        currentShopNPC = npc;
    }

    public void PauseForShop()
    {
        pausedForShop = true;
    }

    public void ResumeFromShop()
    {
        pausedForShop = false;

        DialogueUI ui = dialogueUI;
        if (ui != null)
        {
            ui.ShowVisual();
        }

        Continue();
    }

    private void OpenShop()
    {
        if (currentShopNPC == null) return;

        pausedForShop = true;

        DialogueUI ui = dialogueUI;
        if (ui != null)
        {
            ui.HideVisual();
        }

        ShopManager.Instance.OpenShop(currentShopNPC.ShopData);
    }
}