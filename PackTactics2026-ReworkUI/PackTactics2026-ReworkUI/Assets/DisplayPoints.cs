using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DisplayPoints : MonoBehaviour
{
    public int minValue;
    public int maxValue;
    public int currentValue;
    public Transform positionBegin;
    public Transform positionEnd;
    public Image back;
    public Image current;
    public List<Image> splits;
    public Image prefavSplit;
    public int SplitValue;



    public void UpdateBars(int current, int max)
    {
        
        currentValue = current;
        if (max != maxValue)
        {
            CreateDelateSplits(max);
        }
        SetSplitsPositions();
        CheckBackAmount();
        CheckCurrentAmount();
    }

    private void CreateDelateSplits(int newMax)
    {
        
        if (splits.Count * SplitValue > newMax)
        {
            while (splits.Count > newMax)
            {
                Destroy(splits[splits.Count - 1].gameObject);
                splits.RemoveAt(splits.Count - 1);
            }
        }
        else
        {
            while (splits.Count * SplitValue < newMax)
            {
                GameObject asister = Instantiate(prefavSplit.gameObject, transform.position, transform.rotation);
                asister.transform.SetParent(this.transform);
                splits.Add(asister.GetComponent<Image>());
                //Debug.Log(asister);
            }
        }
        maxValue = newMax;
    }

    public void SetSplitsPositions()
    {
        
        if (maxValue <= minValue)
            for (int i = 0; i < splits.Count; i++)
            {
                if (splits[i] != null)
                    splits[i].gameObject.transform.position = Vector3.Lerp(positionBegin.position, positionEnd.position, (float)((i + 1) * SplitValue) / (float)minValue);
            }
        else 
            for (int i = 0; i < splits.Count; i++)
            {
                if (splits[i] != null)
                    splits[i].gameObject.transform.position = Vector3.Lerp(positionBegin.position, positionEnd.position, (float)((i + 1) * SplitValue) / (float)maxValue);
            }

    }

    public void CheckBackAmount()
    {
        
        if (maxValue <= minValue)
        {
            back.fillAmount = (float)((float)maxValue / (float)minValue);
        }
        else
        {
            back.fillAmount = 1;
        }
    }

    public void CheckCurrentAmount()
    {
        
        if (maxValue <= minValue)
        {
            current.fillAmount = (float)((float)currentValue / (float)minValue);
        }
        else
        {
            current.fillAmount = (float)((float)currentValue / (float)maxValue);
        }
    }

    
}
