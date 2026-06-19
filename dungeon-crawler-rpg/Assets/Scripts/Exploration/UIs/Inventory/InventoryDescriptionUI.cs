using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryDescriptionUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform panel;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private RectTransform viewport;

    [Header("Offsets")]
    [SerializeField] private Vector2 belowOffset = new Vector2(120f, -25f);
    [SerializeField] private Vector2 aboveOffset = new Vector2(120f, 25f);
    [SerializeField] private float spacing = 6f;

    public void Show(ItemData item, RectTransform targetSlot)
    {
        if (item == null)
        {
            Hide();
            return;
        }

        panel.gameObject.SetActive(true);

        descriptionText.text = item.Description;

        // rebuild layout first
        LayoutRebuilder.ForceRebuildLayoutImmediate(panel);

        MoveToTarget(targetSlot);
    }

    public void Hide()
    {
        panel.gameObject.SetActive(false);
    }

    private void MoveToTarget(RectTransform target)
    {
        Canvas.ForceUpdateCanvases();


        Vector3[] corners = new Vector3[4];
        target.GetWorldCorners(corners);


        Vector3[] viewportCorners = new Vector3[4];
        viewport.GetWorldCorners(viewportCorners);

        float viewportTop = viewportCorners[1].y;
        float viewportBottom = viewportCorners[0].y;
        float viewportHeight = viewportTop - viewportBottom;

     
        Vector3 slotCenter = (corners[0] + corners[2]) * 0.5f;


        float normalizedY = (slotCenter.y - viewportBottom) / viewportHeight;

        bool showAbove = normalizedY < 0.25f;

        if (!showAbove)
        {
            panel.pivot = new Vector2(0.5f, 1f);
            panel.anchorMin = new Vector2(0.5f, 0.5f);
            panel.anchorMax = new Vector2(0.5f, 0.5f);

            panel.position = new Vector3(slotCenter.x + belowOffset.x, corners[0].y + belowOffset.y - spacing, 0f);
        }

        else
        {
            panel.pivot = new Vector2(0.5f, 0f);
            panel.anchorMin = new Vector2(0.5f, 0.5f);
            panel.anchorMax = new Vector2(0.5f, 0.5f);

            panel.position = new Vector3(slotCenter.x + aboveOffset.x, corners[1].y + aboveOffset.y + spacing, 0f);
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(panel);
    }
}