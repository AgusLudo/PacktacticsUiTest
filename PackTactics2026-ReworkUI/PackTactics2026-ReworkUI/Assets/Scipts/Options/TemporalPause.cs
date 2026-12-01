using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TemporalPause : MonoBehaviour
{
    [SerializeField] GameObject _Pausecanvas;
    [SerializeField] GameObject _InGameCanvas;

    bool _InPause = false;


    // Update is called once per frame
    /*void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("funca");
            if(!_InPause)
                Pause();
            else
                Resume();
        }
    }*/

    public void pausaCall()
    {
        _InGameCanvas.SetActive(_InPause);
        _InPause = !_InPause;
        _Pausecanvas.SetActive(_InPause);
    }

    public void Pause()
    {
        _InPause = true;
        _Pausecanvas.SetActive(true);
        _InGameCanvas.SetActive(false);
    }
    public void Resume()
    {
        _InPause = false;
        _Pausecanvas.SetActive(false);
        _InGameCanvas.SetActive(true);
    }
}
