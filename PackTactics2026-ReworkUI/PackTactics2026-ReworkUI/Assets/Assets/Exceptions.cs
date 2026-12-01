using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exceptions : MonoBehaviour
{
    public Transform leftTop;
    public Transform leftDown;
    public Transform rigthTop;
    public Transform rightDown;

    public CamaraSelectionRaycaster camaraCaster;

    // Start is called before the first frame update
    public Rect ReturnRect()
    {
        if (!EstaDesactivadoOAlgunPadre(transform))
        {
            return Calculate();
        }
        else
        {
            return new Rect(0, 0, 0, 0);
        }
    }

    public void Start()
    {
        if (!camaraCaster) camaraCaster = FindObjectOfType<CamaraSelectionRaycaster>();
        if (camaraCaster) camaraCaster.AddExceotion(this);
    }

    public void OnEnable()
    {
        if (!camaraCaster) camaraCaster = FindObjectOfType<CamaraSelectionRaycaster>();
        if (camaraCaster) camaraCaster.AddExceotion(this);
    }

    public void OnDisable()
    {
        if (!camaraCaster) camaraCaster = FindObjectOfType<CamaraSelectionRaycaster>();
        if (camaraCaster) camaraCaster.RemoveException(this);
    }

    public void OnDestroy()
    {
        if (!camaraCaster) camaraCaster = FindObjectOfType<CamaraSelectionRaycaster>();
        if (camaraCaster) camaraCaster.RemoveException(this);
    }

    public Rect Calculate()
    {

        
        Vector3 posicion1 = Camera.main.ViewportToScreenPoint(leftTop.position);
        Vector3 posicion2 = Camera.main.ViewportToScreenPoint(leftDown.position);
        Vector3 posicion3 = Camera.main.ViewportToScreenPoint(rigthTop.position);
        Vector3 posicion4 = Camera.main.ViewportToScreenPoint(rightDown.position);

        //Debug.Log(posicion1);

        // Encontrar los límites en pantalla
        float minX = Mathf.Min(posicion1.x, posicion2.x, posicion3.x, posicion4.x);
        float minY = Mathf.Min(posicion1.y, posicion2.y, posicion3.y, posicion4.y);
        float maxX = Mathf.Max(posicion1.x, posicion2.x, posicion3.x, posicion4.x);
        float maxY = Mathf.Max(posicion1.y, posicion2.y, posicion3.y, posicion4.y);

        // Calcular el tamaño y la posición del rectángulo
        float width = maxX - minX;
        float height = maxY - minY;
        Rect rectanguloEnPantalla = new Rect(minX, minY, width, height);

        return rectanguloEnPantalla;
    }

    // Función que verifica si el objeto o alguno de sus padres está desactivado
    public bool EstaDesactivadoOAlgunPadre(Transform objetoTransform)
    {
        while (objetoTransform != null)
        {
            if (!objetoTransform.gameObject.activeInHierarchy)
            {
                return true;
            }

            objetoTransform = objetoTransform.parent;
        }

        return false;
    }
}
