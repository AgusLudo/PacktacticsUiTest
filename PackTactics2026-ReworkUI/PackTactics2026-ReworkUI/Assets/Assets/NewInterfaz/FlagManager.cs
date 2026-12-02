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
        if (teamFlags.Length >= ID)
        {
            if (teamFlags[ID - 1])
            {
                teamFlags[ID - 1].gameObject.SetActive(true);
                FlagSistem display = teamFlags[ID - 1];
                display.UpdateFlag(banner ? banner : generalFlag, iconFlag);
                if (banner && cloth && display.flag && RecursosPersistentes.instancia)
                {
                    display.flag.preserveAspect = true;
                    var layer = display.flag.transform.Find("Tela");
                    if (!layer)
                    {
                        var fabric = new GameObject("Tela", typeof(RectTransform), typeof(UnityEngine.UI.Image));
                        layer = fabric.transform;
                        layer.SetParent(display.flag.transform, false);
                        layer.SetAsFirstSibling();
                        var rect = (RectTransform)layer;
                        rect.anchorMin = Vector2.zero;
                        rect.anchorMax = Vector2.one;
                        rect.offsetMin = rect.offsetMax = Vector2.zero;
                        var graphic = fabric.GetComponent<UnityEngine.UI.Image>();
                        graphic.raycastTarget = false;
                        graphic.sprite = cloth;
                        graphic.preserveAspect = display.flag.preserveAspect;
                    }
                    layer.GetComponent<UnityEngine.UI.Image>().color = RecursosPersistentes.instancia.coloresEquipos[ID].myColor;
                }
            }

        }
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
