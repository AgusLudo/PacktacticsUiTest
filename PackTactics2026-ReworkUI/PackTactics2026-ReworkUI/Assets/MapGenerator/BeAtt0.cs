using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeAtt0 : MonoBehaviour
{
    // Start is called before the first frame update
    public void Start()
    {
        beIn0();
    }

    public void beIn0()
    {
        if (transform.parent != null)
        transform.position = transform.parent.position;
    }

}
