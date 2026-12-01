using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class NewTeamDisplay : MonoBehaviour
{
    public Image cover;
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
        int asister = slots.Length;
        int secondAsister = myUnits.Length;
        if (secondAsister <= 0)
        {
            foreach (DisplayerUnit i in slots)
            {
                i.gameObject.SetActive(false);
            }
        }
        else
        {
            if (slot * asister >= secondAsister)
            {
                slot = secondAsister / asister-1;
                
            }
            for (int i = 0; i < asister; i++)
            {
                if (i + (slot * asister) < secondAsister)
                {
                    if (leftFirst)
                    {
                        if (slots[i] != null)
                        {
                            if (myUnits[i + slot * asister] != null)
                            {
                                slots[i].UpdateCharacter(myUnits[i + (slot * asister)]);
                            }
                            else
                            {
                                slots[i].gameObject.SetActive(false);
                            }
                        }
                    }
                    else
                    {
                        if (slots[asister- 1 - i] != null)
                        {
                            if (myUnits[i + slot * asister] != null)
                            {
                                slots[asister -1 - i].UpdateCharacter(myUnits[i + slot * asister]);
                            }
                            else
                            {
                                slots[asister -1 - i].gameObject.SetActive(false);
                            }
                        }
                    }
                        
                }
                else
                {
                    if (leftFirst)
                    {
                        slots[i].gameObject.SetActive(false);
                    }
                    else
                    {
                        slots[asister - 1 - i].gameObject.SetActive(false);
                    }

                }
            }
        }
        CheckBotons();
        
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
