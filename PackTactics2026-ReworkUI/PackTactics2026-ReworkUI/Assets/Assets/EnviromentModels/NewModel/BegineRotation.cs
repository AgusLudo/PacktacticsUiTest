using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BegineRotation : MonoBehaviour
{
    public Transform target;
    public bool x = false;
    public bool y = false;
    public bool z = false;

    // Start is called before the first frame update
    void Awake()
    {
        if (true)
        {
            Quaternion targetRotation = transform.rotation;
            var euler = transform.eulerAngles;
            
            
            if (x)
            {
                euler.x = Random.Range(0.0f, 360.0f);
                //targetRotation.x = Random.Range(0, 360);
            }
            if (y)
            {
                euler.y = Random.Range(0.0f, 360.0f);
                //float random = Random.Range(0, 360);
                //targetRotation.y = random;
            }
            if (z)
            {
                euler.z = Random.Range(0.0f, 360.0f);
                //targetRotation.z = Random.Range(0, 360);
            }
            //float value = Random.Range(0, 1f);
            //Debug.Log(value);
            //transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, value);
            transform.eulerAngles = euler;
            //transform.rotation = targetRotation;
        }
        
    }

    
}
