using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;

public class PlayerMovementButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    //-1 left, 1 right.
    public float direction = 0;
    public bool buttonPressed;

    public void OnPointerDown(PointerEventData eventData)
    {
        buttonPressed = true;
    }
    
    public void OnPointerUp(PointerEventData eventData)
    {
        buttonPressed = false;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        buttonPressed = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        buttonPressed = true;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        buttonPressed = false;
    }

    void Update()
    {
        if(buttonPressed)
        {
            PlayerAdvancedInput.Instance.movement = direction;
        }
    }
}
