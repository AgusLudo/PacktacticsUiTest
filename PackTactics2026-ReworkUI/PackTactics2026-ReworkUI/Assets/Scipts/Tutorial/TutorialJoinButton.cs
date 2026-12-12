using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialJoinButton : MonoBehaviour
{
    public Sprite wolfPortrait, paw, star, secondary;
    public TutorialStep Campain;
    public MainMenue mainMenue;
    public GameObject[] Stars;
    public Vector2Int chapterName;
    public int neededStars;

    public void Start()
    {
        if(RecursosPersistentes.instancia.playerGeneralResourses.ReturnAllStars() < neededStars) { gameObject.SetActive(false); return; }
        int asisterValue = 0;
        asisterValue = RecursosPersistentes.instancia.playerGeneralResourses.ReturnStars(chapterName.x, chapterName.y);
        for (int i = 0; i < Stars.Length; i++)
        {
            if (Stars[i]) Stars[i].SetActive(asisterValue > i);
        }
    }

    public void Send()
    {
        if(mainMenue)mainMenue.Tutorial(Campain);
    }
    
}
