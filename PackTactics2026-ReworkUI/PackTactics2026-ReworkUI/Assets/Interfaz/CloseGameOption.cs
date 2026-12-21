using UnityEngine;

public class CloseGameOption : MonoBehaviour
{
    private int openedFrame;

    private void OnEnable()
    {
        openedFrame = Time.frameCount;
    }

    private void LateUpdate()
    {
        // El botón del menú abre la tarjeta al soltar el mouse. Ignorar ese mismo clic.
        if (Time.frameCount == openedFrame || !Input.GetMouseButtonUp(0)) return;

        var panel = (RectTransform)transform;
        if (!RectTransformUtility.RectangleContainsScreenPoint(panel, Input.mousePosition))
            gameObject.SetActive(false);
    }

    public void CloseGame()
    {
        Application.Quit();
    }

    public void AutoActive()
    {
        this.gameObject.SetActive(!this.gameObject.activeSelf);
    }
}
