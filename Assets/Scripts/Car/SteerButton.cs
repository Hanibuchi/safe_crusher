using UnityEngine;
using UnityEngine.EventSystems;

// UIボタンにアタッチして使う
public class SteerButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public enum Direction { Left, Right }
    public Direction steerDirection;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (steerDirection == Direction.Left)
            CarController.Instance.OnLeftButtonDown();
        else
            CarController.Instance.OnRightButtonDown();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (steerDirection == Direction.Left)
            CarController.Instance.OnLeftButtonUp();
        else
            CarController.Instance.OnRightButtonUp();
    }
}
