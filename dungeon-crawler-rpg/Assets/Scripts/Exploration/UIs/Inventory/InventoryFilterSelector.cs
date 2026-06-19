using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class InventoryFilterSelector : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI filterText;
    [SerializeField] private InventoryUIController inventoryUI;

    private InventoryFilter currentFilter = InventoryFilter.All;

    private bool canSwitch = true;

    private void Start()
    {
        RefreshVisual();
    }

    private void OnEnable()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnSubmit += HandleSubmit;
        }
    }

    private void OnDisable()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnSubmit -= HandleSubmit;
        }
    }

    private void Update()
    {
        // only work if selected
        if (EventSystem.current.currentSelectedGameObject != gameObject)
            return;

        HandleHorizontalInput();
    }

    // =========================
    // HORIZONTAL FILTER
    // =========================

    private void HandleHorizontalInput()
    {
        Vector2 input = InputManager.Instance.Navigate;

        // ignore vertical movement
        if (Mathf.Abs(input.y) > Mathf.Abs(input.x))
            return;

        // stick returned to center
        if (Mathf.Abs(input.x) < 0.2f)
        {
            canSwitch = true;
            return;
        }

        if (!canSwitch)
            return;

        if (input.x > 0.5f)
        {
            NextFilter();
            canSwitch = false;
        }
        else if (input.x < -0.5f)
        {
            PreviousFilter();
            canSwitch = false;
        }
    }

    // =========================
    // SUBMIT
    // =========================

    private void HandleSubmit()
    {
        // only if THIS filter selector selected
        if (EventSystem.current.currentSelectedGameObject != gameObject)
            return;

        GameObject firstSlot = inventoryUI.GetFirstSlotObject();

        if (firstSlot == null)
            return;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(firstSlot);
    }

    // =========================
    // FILTER
    // =========================

    private void NextFilter()
    {
        currentFilter++;

        int max = System.Enum.GetValues(typeof(InventoryFilter)).Length;

        if ((int)currentFilter >= max)
            currentFilter = 0;

        RefreshVisual();
    }

    private void PreviousFilter()
    {
        currentFilter--;

        int max = System.Enum.GetValues(typeof(InventoryFilter)).Length;

        if ((int)currentFilter < 0)
            currentFilter = (InventoryFilter)(max - 1);

        RefreshVisual();
    }

    private void RefreshVisual()
    {
        filterText.text = currentFilter.ToString();

        inventoryUI.SetFilter(currentFilter);

        InventoryDescriptionUI desc =
            FindFirstObjectByType<InventoryDescriptionUI>();

        if (desc != null)
        {
            desc.Hide();
        }
    }
}