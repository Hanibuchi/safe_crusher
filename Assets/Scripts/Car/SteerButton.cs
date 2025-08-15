using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

// UIボタンにアタッチして使う
public class SteerButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
{
    public enum Direction { Left, Right }
    public Direction steerDirection;
    static bool isPressed = false;


    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true;
        if (steerDirection == Direction.Left)
            CarController.Instance.OnLeftButtonDown();
        else
            CarController.Instance.OnRightButtonDown();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
        if (steerDirection == Direction.Left)
            CarController.Instance.OnLeftButtonUp();
        else
            CarController.Instance.OnRightButtonUp();
    }



    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("Pointer Entered: " + steerDirection);
        if (isPressed)
        {
            if (steerDirection == Direction.Left)
                CarController.Instance.OnLeftButtonDown();
            else
                CarController.Instance.OnRightButtonDown();
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (steerDirection == Direction.Left)
            CarController.Instance.OnLeftButtonUp();
        else
            CarController.Instance.OnRightButtonUp();
    }
}
