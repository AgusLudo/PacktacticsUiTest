using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoMoreActionDisplay : MonoBehaviour
{
    public float sizeScale;
    public bool growing;
    public float minimScale;
    public float time;
    public NoMoreActionDisplay son;
    public float rotationSpeed;

    public void LoadData(bool activate, float scale)
    {
        this.gameObject.SetActive(activate);
        sizeScale = scale;
        if (son != null) son.LoadData(activate, scale);
    }

    // Update is called once per frame
    void Update()
    {
        float asisterTimer = (sizeScale - minimScale) / time;
        float currentScale = transform.localScale.x;
        if (growing) { currentScale += (Time.deltaTime * asisterTimer); }else { currentScale -= (Time.deltaTime * asisterTimer); }
        transform.localScale = new Vector3(currentScale, currentScale, currentScale);
        if (transform.localScale.x > sizeScale)
        {
            growing = false;
        }
        else if(transform.localScale.x < minimScale)
        {
            growing = true;
        }
        

        transform.Rotate(0, 0, Time.deltaTime * rotationSpeed);
    }
}
