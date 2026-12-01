using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NoActionFeedBack : MonoBehaviour
{
    public GameObject FeedbackForNow;
    public TileManager tileManager;
    public MesagesColection[] AlarmMesage;

    public void CloseFeedBack()
    {
        StopAllCoroutines();
        if(FeedbackForNow) FeedbackForNow.SetActive(false);
    }

    public void Alarm()
    {
        if (!tileManager)
        {
            tileManager = FindObjectOfType<TileManager>();
        }
        if (tileManager)
        {
            if (tileManager.mesageSistem)
            {
                tileManager.mesageSistem.LoadMesage(AlarmMesage);
            }
        }
        StopAllCoroutines();
        if (FeedbackForNow) FeedbackForNow.SetActive(true);
        StartCoroutine(showing());
    }

    public IEnumerator showing()
    {
        yield return  new  WaitForSeconds(0.5f);
        if (FeedbackForNow) FeedbackForNow.SetActive(false);
    }
}
