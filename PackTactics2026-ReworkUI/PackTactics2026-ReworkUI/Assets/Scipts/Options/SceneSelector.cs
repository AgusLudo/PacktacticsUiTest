using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneSelector : MonoBehaviour
{
    [SerializeField] GameObject _LoadCanvas;
    [SerializeField] Image _progressBar;    
    [SerializeField] GameObject _StartScene;
    [SerializeField] GameObject _MainCanvas;
    public static SceneSelector instance;
    
    AsyncOperation _AsyncOperation;

    private void Awake()
    {
        if (instance != null) Destroy(gameObject);
        else instance = this;

        _StartScene.SetActive(false);
    }
    public void LoadScene(int SceneId)
    {
        Time.timeScale = 1f;
        _LoadCanvas.SetActive(true);
        _MainCanvas.SetActive(false);
        StartCoroutine(AsyncCharge(SceneId));
    }

    IEnumerator AsyncCharge(int sceneNumber)
    {
        //Application.backgroundLoadingPriority = ThreadPriority.Low; // Ir viendo
        _AsyncOperation = SceneManager.LoadSceneAsync(sceneNumber);
        _AsyncOperation.allowSceneActivation = false;

        while(!_AsyncOperation.isDone)
        {
            float progreso = Mathf.Clamp01(_AsyncOperation.progress / 0.9f);
            yield return null;
            _progressBar.fillAmount = Mathf.MoveTowards(_progressBar.fillAmount, progreso, Time.deltaTime);
            if(_progressBar.fillAmount >= 1)
            {
                _StartScene.SetActive(true);
                //_LoadCanvas.SetActive(true);
                //print("EstaListo");
            }
        }
    }
    public void ChargeScene()
    {
        Time.timeScale = 1f;
        _AsyncOperation.allowSceneActivation = true;
    }
}
