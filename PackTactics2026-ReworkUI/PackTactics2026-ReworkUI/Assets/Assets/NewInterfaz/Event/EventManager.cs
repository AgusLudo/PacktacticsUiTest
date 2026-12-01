using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class EventManager : MonoBehaviour
{
    public TileManager manager;
    public List<GameEvents> events;
    public Image[] eventImage;
    

    public GameEvents EventTime(EventRater[] pull, int eventRate)
    {
        if (!events.Any()) return null;
        GameEvents asister = events[0];
        events.RemoveAt(0);
        if (eventRate > Random.Range(0, 100))
        {
            events.Add(ChoseEvent(pull));
        }
        else { events.Add(null); }
        UpdateDisply();
        return asister;
    }

    public void UpdateDisply()
    {
        for (int i = 0; i < eventImage.Length; i++)
        {
            if (events.Count > i)
            {
                if (eventImage[i])
                {
                    eventImage[i].gameObject.SetActive(false);
                    if (events[i]) if(events[i].eventIcon)
                    {
                        eventImage[i].gameObject.SetActive(true);
                        eventImage[i].sprite = events[i].eventIcon;
                    }
                }
            }
        }
    }

    public GameEvents ChoseEvent(EventRater[] pull)
    {
        int asist = 0;
        foreach (EventRater p in pull)
        {
            if (p.chosenEvent)
            {
                if (p.choseRate < 1)
                {
                    asist += 1;
                }
                else
                {
                    asist += p.choseRate;
                }
            }
            
        } if (asist <= 0) return null;
        int randomValue = Random.Range(0, asist + 1);
        foreach (EventRater p in pull)
        {
            if (p.chosenEvent)
            {
                if (p.choseRate < 1)
                {
                    randomValue -= 1;
                }
                else
                {
                    randomValue -= p.choseRate;
                }
                if (randomValue <= 0)
                {
                    return p.chosenEvent;
                }
            }
        }
        return null;
    }
}
