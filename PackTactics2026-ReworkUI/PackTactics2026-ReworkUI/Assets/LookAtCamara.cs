using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAtCamara : MonoBehaviour
{
    public Camera myCamera;

    private void Start()
    {
        if (myCamera == null) myCamera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(myCamera.transform);
    }
}
