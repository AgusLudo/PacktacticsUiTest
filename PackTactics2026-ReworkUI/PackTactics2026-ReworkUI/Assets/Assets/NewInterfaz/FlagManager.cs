using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlagManager : MonoBehaviour
{
    [SerializeField] private Sprite banner, cloth;
    public FlagSistem[] teamFlags;
    
    public FlagSistem littleFlag;

    public void UpdatePointsFlag(int ID, Sprite generalFlag, Sprite iconFlag)
    {
        if (ID < 1 || ID > teamFlags.Length) return;
        var display = teamFlags[ID - 1];
        if (!display) return;

        display.gameObject.SetActive(true);
        if (!banner || !cloth || !RecursosPersistentes.instancia)
        {
            display.UpdateFlag(generalFlag, iconFlag);
            return;
        }
        DrawBanner(display, banner, cloth, RecursosPersistentes.instancia.coloresEquipos[ID].myColor, iconFlag);
    }

    public static void DrawBanner(FlagSistem display, Sprite frame, Sprite fabric, Color color, Sprite emblem)
    {
        if (!display.UpdateFlag(frame, emblem)) return;
        display.flag.preserveAspect = true;
        var layer = display.flag.transform.Find("Tela");
        if (!layer)
        {
            var rect = new GameObject("Tela", typeof(RectTransform), typeof(UnityEngine.UI.Image))
                .GetComponent<RectTransform>();
            rect.SetParent(display.flag.transform, false);
            rect.SetAsFirstSibling();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            layer = rect;
        }
        var image = layer.GetComponent<UnityEngine.UI.Image>();
        image.raycastTarget = false;
        image.sprite = fabric;
        image.preserveAspect = true;
        image.color = color;
    }

    public void LittleFlag(Sprite generalFlag, Sprite iconFlag)
    {
        if (littleFlag)
        {
            littleFlag.gameObject.SetActive(true);
            littleFlag.UpdateFlag(generalFlag, iconFlag);
        }
    }
}
