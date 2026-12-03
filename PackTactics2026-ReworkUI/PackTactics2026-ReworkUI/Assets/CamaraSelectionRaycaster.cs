using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Linq;

public class CamaraSelectionRaycaster : MonoBehaviour
{
    public Camera _camara;
    private Ray ray;
    public Rect mouseZone;

    public float topMarginPercentage = 0.05f;
    public float bottomMarginPercentage = 0.1f;
    public float leftMarginPercentage = 0.1f;
    public float rightMarginPercentage = 0.1f;

    public List<Exceptions> areaExceptions;

    public TileManager check;

    void Start()
    {
        Calculate();
        areaExceptions = FindObjectsOfType<Exceptions>().ToList();
    }

    public void AddExceotion(Exceptions newException)
    {
        if (!areaExceptions.Contains(newException)) areaExceptions.Add(newException);
    }

    public void RemoveException(Exceptions newException)
    {
        if (areaExceptions.Contains(newException)) areaExceptions.Remove(newException);
    }

    public void Calculate()
    {
        // Calcular los tamaños de los márgenes en función de los porcentajes
        float topMarginSize = Screen.height * bottomMarginPercentage;
        float bottomMarginSize = Screen.height * topMarginPercentage;
        float leftMarginSize = Screen.width * leftMarginPercentage;
        float rightMarginSize = Screen.width * rightMarginPercentage;

        // Calcular las dimensiones del Rect con los márgenes
        float rectX = leftMarginSize;
        float rectY = topMarginSize;
        float rectWidth = Screen.width - leftMarginSize - rightMarginSize;
        float rectHeight = Screen.height - topMarginSize - bottomMarginSize;

        // Crear el Rect
        mouseZone = new Rect(rectX, rectY, rectWidth, rectHeight);
    }

    public void AltCalculate()
    {
        // Calcular los tamaños de los márgenes en función de los porcentajes
        float topMarginSize = Screen.height * 0;
        float bottomMarginSize = Screen.height * topMarginPercentage;
        float leftMarginSize = Screen.width * leftMarginPercentage;
        float rightMarginSize = Screen.width * rightMarginPercentage;

        // Calcular las dimensiones del Rect con los márgenes
        float rectX = leftMarginSize;
        float rectY = topMarginSize;
        float rectWidth = Screen.width - leftMarginSize - rightMarginSize;
        float rectHeight = Screen.height - topMarginSize - bottomMarginSize;

        // Crear el Rect
        mouseZone = new Rect(rectX, rectY, rectWidth, rectHeight);
    }

    private readonly List<RaycastResult> pointerHits = new List<RaycastResult>();

    private bool PressedHudControl()
    {
        var events = EventSystem.current;
        if (!events) return false;
        var pointer = new PointerEventData(events) { position = Input.mousePosition };
        events.RaycastAll(pointer, pointerHits);
        if (pointerHits.Count == 0) return false;
        var hit = pointerHits[0];
        return hit.module is GraphicRaycaster && hit.gameObject.GetComponentInParent<Selectable>() != null;
    }

    public bool ChecKexceptions()
    {
        foreach (Exceptions asister in areaExceptions)
        {
            
            if (asister) {
                
                if (asister.ReturnRect().Contains(Camera.main.ViewportToScreenPoint(Input.mousePosition)))
                {
                    //Debug.Log(asister.gameObject.name);
                    return false;
                }
            }


        }

        return true;
        
    }


    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (TileManager.instance != null)
                {
                    Vector3 mousePosition = Input.mousePosition;
                    if (!PressedHudControl() && ChecKexceptions())
                    {
                        //Debug.Log("click");
                        // Crear un rayo desde la cámara hacia la posición del ratón
                        Ray rayo = Camera.main.ScreenPointToRay(Input.mousePosition);
                        //Debug.Log(rayo);

                        // Almacenar la información del impacto del rayo
                        RaycastHit hitInfo;


                        // Realizar el raycast
                        if (Physics.Raycast(rayo, out hitInfo))
                        {
                            //Debug.Log("beHere");
                            Transform objetHit = hitInfo.transform;

                            if (objetHit.TryGetComponent<HexTyle>(out HexTyle target))
                            {

                                target.OnHighlightTile();
                            }
                        }
                    }
                }
        }
        if (TileManager.instance != null)
        {
            Ray rayo = Camera.main.ScreenPointToRay(Input.mousePosition);
            //Debug.Log(rayo);

            // Almacenar la información del impacto del rayo
            RaycastHit hitInfo;


            // Realizar el raycast
            if (Physics.Raycast(rayo, out hitInfo))
            {
                //Debug.Log("beHere");
                Transform objetHit = hitInfo.transform;

                if (objetHit.TryGetComponent<HexTyle>(out HexTyle target))
                {

                    if(TileManager.instance) TileManager.instance.updateWay(target);
                }
            }
        }


    }

    

    void OnDrawGizmos()
    {
        // Dibujar un cuadro en el área del margen
        Gizmos.color = Color.blue;
        float centerX = mouseZone.x + mouseZone.width * 0.5f;
        float centerY = mouseZone.y + mouseZone.height * 0.5f;
        Gizmos.DrawWireCube(new Vector3(centerX, centerY, 0), new Vector3(mouseZone.width, mouseZone.height, 0));
    }

}
