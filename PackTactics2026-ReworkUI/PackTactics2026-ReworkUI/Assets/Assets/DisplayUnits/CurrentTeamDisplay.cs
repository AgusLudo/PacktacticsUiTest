using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CurrentTeamDisplay : MonoBehaviour
{
    public Button myButton;
    public Image cover;
    public List<DisplayerUnit> myUnits= new List<DisplayerUnit>();
    public Transform container;
    public DisplayerUnit prefav;
    public GameObject objectToDisplay;
    
    public void Work(FichaEnMapa[] allUnits)
    {
        if (myUnits.Count > allUnits.Length)
        {
            for (int i = 0; i < allUnits.Length; i++)
            {
                if (allUnits[i] != null)
                {
                    if (myUnits[i] == null)
                    {
                            myUnits[i] = Instantiate(prefav, container);
                    }
                        myUnits[i].UpdateCharacter(allUnits[i]);
                }
            } for (int i = myUnits.Count - 1; i > allUnits.Length - 1; i--)
            {
                if (myUnits[i] != null)
                {
                        Destroy(myUnits[i].gameObject);
                }
            }
        }
        else
        {
            for (int i = 0; i < allUnits.Length; i++)
            {
                if (myUnits.Count <= i)
                {
                    myUnits.Add(Instantiate(prefav, container));
                    myUnits[i].UpdateCharacter(allUnits[i]);
                }
                else
                {
                    if (allUnits[i] != null)
                    {
                        if (myUnits[i] == null)
                        {
                            myUnits[i] = Instantiate(prefav, container);
                        }
                        myUnits[i].UpdateCharacter(allUnits[i]);
                    }
                }
            }
        }foreach (DisplayerUnit i in myUnits)
        {
            if (i != null)
            {
                i.transform.SetParent(container);
            }
        }

    }

    public void Show()
    {
        objectToDisplay.SetActive(!objectToDisplay.activeSelf);
    }
}
