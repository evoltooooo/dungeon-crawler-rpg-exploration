using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryUIController : MonoBehaviour
{
    [Header("Slot")]
    [SerializeField] private InventorySlotUI slotPrefab;
    [SerializeField] private Transform contentParent;

    [Header("Navigation")]
    [SerializeField] private Button filterButton;
    [SerializeField] private ScrollRect scrollRect;

    [Header("First Selected")]
    [SerializeField] private GameObject firstFilterButton;
    

    private InventoryFilter currentFilter = InventoryFilter.All;
    private GameObject lastSelected;
    private InventoryFocusState focusState;
    private bool changingSelection;
    private List<InventorySlotUI> spawnedSlots = new List<InventorySlotUI>();

    private void Awake()
    {

        UIStackManager.Instance.OnStateChanged += OnUIStateChanged;

        InventoryManager.Instance.OnInventoryChanged += RefreshUI;
    }

    private void OnEnable()
    {
    }

    private void OnDestroy()
    {
        if (UIStackManager.Instance != null)
            UIStackManager.Instance.OnStateChanged -= OnUIStateChanged;

        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnInventoryChanged -= RefreshUI;
    }

    private void Update()
    {
        if (changingSelection)
        return;

        GameObject selected = EventSystem.current.currentSelectedGameObject;

        if (selected == null)
        {
            return;
        }

        // selection changed
        if (selected != lastSelected)
        {
            lastSelected = selected;

            InventorySlotUI slot =
                selected.GetComponent<InventorySlotUI>();

            InventoryDescriptionUI desc =
                FindFirstObjectByType<InventoryDescriptionUI>();

            // selecting item
            if (slot != null)
            {
                focusState = InventoryFocusState.SlotList;
                desc.Show(
                    slot.Slot.Item,
                    slot.GetComponent<RectTransform>());

                ScrollToSelected(slot.GetComponent<RectTransform>());
            }
            else if (selected == firstFilterButton)
            {
                focusState = InventoryFocusState.Filter;
            }
            else
            {
                // NOT item anymore
                desc.Hide();
            }
        }
        InventorySlotUI currentSlot = selected.GetComponent<InventorySlotUI>();
    }

    public void SetFilter(InventoryFilter filter)
    {
        currentFilter = filter;
        RefreshUI();
    }

    public void RefreshUI()
    {
        ClearSlots();

        foreach (InventorySlot slot in InventoryManager.Instance.Inventory)
        {
            if (!PassFilter(slot))
            {
                continue;    
            }

            InventorySlotUI newSlot = Instantiate(slotPrefab, contentParent);

            newSlot.Setup(slot, ShopSlotMode.Inventory);
            spawnedSlots.Add(newSlot);
        }

        SetupNavigation();
    }

    private void OnUIStateChanged(UIState state)
    {
        if (state == UIState.Inventory)
        {
            EnterInventory();
        }
        else if (gameObject.activeSelf)
        {
            ExitInventory();
        }
    }

    private void SetupNavigation()
    {
        if (spawnedSlots.Count == 0)
        {
            return;
        }

        for (int i = 0; i < spawnedSlots.Count; i++)
        {
            Navigation nav = new Navigation();

            nav.mode = Navigation.Mode.Explicit;

            if (i == 0)
            {
                nav.selectOnUp = filterButton;
            }
            else
            {
                nav.selectOnUp = spawnedSlots[i - 1].Button;
            }

            if (i < spawnedSlots.Count - 1)
            {
                nav.selectOnDown = spawnedSlots[i + 1].Button;
            }

            spawnedSlots[i].Button.navigation = nav;
        }

        Navigation filterNav = filterButton.navigation;
        filterNav.mode = Navigation.Mode.Explicit;
        filterNav.selectOnDown = spawnedSlots[0].Button;
        filterButton.navigation = filterNav;
    }

    private bool PassFilter(InventorySlot slot)
    {
        if (currentFilter == InventoryFilter.All)
        {
            return true;
        }  

        return slot.Item.ItemType.ToString() == currentFilter.ToString();
    }

    private void ClearSlots()
    {
        foreach (var slot in spawnedSlots) Destroy(slot.gameObject);

        spawnedSlots.Clear();
    }

    public GameObject GetFirstSlotObject()
    {
        if (spawnedSlots.Count <= 0)
        {
            return null;
        }

        return spawnedSlots[0].gameObject;
    }

    public void ReturnToFilter(bool restoreSelectionOnly = true)
    {
        InventoryDescriptionUI desc =
            FindFirstObjectByType<InventoryDescriptionUI>();

        if (desc != null)
        {
            desc.Hide();
        }

        changingSelection = true;

        focusState = InventoryFocusState.Filter;

        StartCoroutine(
            SelectFilterNextFrame(restoreSelectionOnly));
    }

    private System.Collections.IEnumerator SelectFilterNextFrame(bool restoreSelectionOnly)
    {
        EventSystem.current.SetSelectedGameObject(null);

        yield return null;

        if (restoreSelectionOnly)
        {
            EventSystem.current.SetSelectedGameObject(firstFilterButton);

            lastSelected = firstFilterButton;
        }

        focusState = InventoryFocusState.Filter;

        changingSelection = false;
    }

    private void ScrollToSelected(RectTransform target)
    {
        Canvas.ForceUpdateCanvases();

        RectTransform content = scrollRect.content;
        RectTransform viewport = scrollRect.viewport;

        float contentHeight = content.rect.height;
        float viewportHeight = viewport.rect.height;


        float currentScroll =(1 - scrollRect.verticalNormalizedPosition) * (contentHeight - viewportHeight);
        float targetTop = Mathf.Abs(target.anchoredPosition.y);
        float targetBottom = targetTop + target.rect.height;

        float padding = 35f;

        if (targetBottom > currentScroll + viewportHeight - padding)
        {
            currentScroll = targetBottom - viewportHeight + padding;
        }

        else if (targetTop < currentScroll + padding)
        {
            currentScroll = targetTop - padding;
        }

        currentScroll  =Mathf.Clamp(currentScroll, 0, contentHeight - viewportHeight);
        scrollRect.verticalNormalizedPosition = 1 - (currentScroll / (contentHeight - viewportHeight));
    }

    private void EnterInventory()
    {
        if (gameObject.activeSelf)
            return;

        gameObject.SetActive(true);

        RefreshUI();

        focusState = InventoryFocusState.Filter;
        lastSelected = null;

        EventSystem.current.SetSelectedGameObject(firstFilterButton);
    }

    private void ExitInventory()
    {
        if (!gameObject.activeSelf)
            return;

        gameObject.SetActive(false);

        lastSelected = null;
    }
}