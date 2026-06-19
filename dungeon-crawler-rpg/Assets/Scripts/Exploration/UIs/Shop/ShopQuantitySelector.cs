using UnityEngine;
using UnityEngine.EventSystems;

public class ShopQuantitySelector :
    MonoBehaviour,
    IMoveHandler
{
    public void OnMove(AxisEventData eventData)
    {
        if (eventData.moveDir == MoveDirection.Right)
        {
            ShopUIController.Instance.IncreaseQuantity();
        }

        if (eventData.moveDir == MoveDirection.Left)
        {
            ShopUIController.Instance.DecreaseQuantity();
        }
    }
}