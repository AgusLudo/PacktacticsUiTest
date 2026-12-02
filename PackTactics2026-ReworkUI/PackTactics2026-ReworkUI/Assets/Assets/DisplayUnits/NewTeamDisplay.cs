using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class NewTeamDisplay : MonoBehaviour
{
    public Image cover;
    [SerializeField] private RectTransform rowFrame;
    public bool leftFirst = true;
    public FichaEnMapa[] myUnits;
    public DisplayerUnit[] slots;
    public int slot;
    public Button rigth;
    public Button left;

    public GameObject FeedBack;
    public int Team = -1;

    public void Work(FichaEnMapa[] allUnits)
    {
        myUnits = allUnits;
        UpdateDisplay();
        if (FeedBack)
        {
            if (Team < 0)
            {
                if (myUnits.Length > 0)
                {
                    FichaEnMapa asiste = myUnits.Where(space => space != null).FirstOrDefault();
                    if (asiste)
                    {
                        Team = asiste.team;
                    }
                }
            }
            if (TileManager.instance.currentTurn == Team)
            {
                FeedBack.SetActive(true);
            }
            else
            {
                FeedBack.SetActive(false);
            }
        }
        //CheckBotons();
    }

    public void UpdateDisplay()
    {
        int capacity = slots.Length;
        if (capacity == 0) return;
        int lastPage = Mathf.Max(0, (myUnits.Length - 1) / capacity);
        slot = Mathf.Clamp(slot, 0, lastPage);
        int count = Mathf.Min(capacity, myUnits.Length - slot * capacity);
        bool paged = lastPage > 0;
        const float frameLeft = -254f;
        const float bannerSpace = 100f;
        const float spacing = 60f;
        float navigationSpace = paged ? 36f : 0f;
        float first = frameLeft + bannerSpace + navigationSpace + spacing / 2f;
        for (int i = 0; i < capacity; i++)
        {
            var control = slots[leftFirst ? i : capacity - 1 - i];
            if (!control) continue;
            var unit = i < count ? myUnits[slot * capacity + i] : null;
            if (!unit)
            {
                control.gameObject.SetActive(false);
                continue;
            }
            control.UpdateCharacter(unit);
            if (rowFrame) SetX((RectTransform)control.transform, first + i * spacing);
        }

        if (rowFrame)
        {
            float width = bannerSpace + count * spacing + navigationSpace * 2f + 24f;
            rowFrame.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
            SetX(rowFrame, frameLeft + width / 2f);
            SetX((RectTransform)(leftFirst ? left : rigth).transform, first - spacing / 2f - 18f);
            SetX((RectTransform)(leftFirst ? rigth : left).transform, first + count * spacing - spacing / 2f + 18f);
            left.gameObject.SetActive(paged);
            rigth.gameObject.SetActive(paged);
        }
        CheckBotons();
        
    }

    private static void SetX(RectTransform rect, float x)
    {
        rect.anchoredPosition = new Vector2(x, rect.anchoredPosition.y);
    }

    public void CheckBotons()
    {
        int asister = slots.Length;
        int secondAsister = myUnits.Length;
        if ((slot +1)* asister >= secondAsister)
        {
            if (leftFirst)
            {
                rigth.interactable = false;
            }
            else
            {
                left.interactable = false;
            }
        }
        else
        {
            if (leftFirst)
            {
                rigth.interactable = true;
            }
            else
            {
                left.interactable = true;
            }
        }
        if (slot == 0)
        {
            if (leftFirst)
            {
                left.interactable = false;
            }
            else
            {
                rigth.interactable = false;
            }
        }
        else
        {
            if (leftFirst)
            {
                left.interactable = true;
            }
            else
            {
                rigth.interactable = true;
            }
        }

    }

    public void RigthBoton()
    {
        if (leftFirst)
        {
            slot += 1;
        }
        else
        {
            slot -= 1;
        }
        UpdateDisplay();
    }

    public void LefhtBoton()
    {
        if (leftFirst)
        {
            slot -= 1;
        }
        else
        {
            slot += 1;
        }
        UpdateDisplay();
    }
}
