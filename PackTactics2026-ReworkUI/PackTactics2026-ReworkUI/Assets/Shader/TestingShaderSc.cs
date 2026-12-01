using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestingShaderSc : MonoBehaviour
{
    [SerializeField] Material _mat;

    [SerializeField] float _Speed;

    private float _TimeShader1;
    private float _TimeShader2;

    private bool _InHighlight = false;
    
    void Start()
    {
        StartCoroutine(Highlight());


    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public IEnumerator Highlight()
    {
        if(_InHighlight) ResetValues();

        print("funca");
        _InHighlight = true;

        if(_TimeShader1 <= 200)
        {
                    
            _TimeShader1 += 1f * Time.deltaTime;
            _mat.SetFloat("_Intensity", _TimeShader1);
                    yield return null;
        }

        /*
        yield return new WaitForSeconds(2);

        while(_InHighlight)
        {
            
        }

        yield return null;
        */
    }

    private void ResetValues()
    {
        _mat.SetFloat("_Intensity", 1);
        _mat.SetFloat("Fresnel_Intensity", 1);
    }
}
