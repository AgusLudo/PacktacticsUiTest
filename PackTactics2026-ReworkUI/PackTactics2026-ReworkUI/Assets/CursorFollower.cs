using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CursorFollower : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public RectTransform canvasRectTransform; // Debe asignarse desde el inspector

    private RectTransform cursorPosition;

    private void Start()
    {
        cursorPosition = GetComponent<RectTransform>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Vector2 localCursorPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRectTransform, eventData.position, eventData.pressEventCamera, out localCursorPos
        );

        // Ahora, "localCursorPos" contiene la posición del cursor en relación con el Canvas.
        //Debug.Log("Cursor enter position in canvas: " + localCursorPos);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // Puedes hacer algo cuando el cursor salga del objeto si es necesario.
    }
}