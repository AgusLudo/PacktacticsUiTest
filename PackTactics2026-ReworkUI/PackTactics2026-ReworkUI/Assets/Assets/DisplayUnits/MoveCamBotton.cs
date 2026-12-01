using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveCamBotton : MonoBehaviour
{
    public CamaraControlObject myCamera;
    public DisplayerUnit unit;

    public void CameraAct()
    {
        if (unit != null)
        {
            if (unit.myUnit != null)
            {
                if (myCamera == null)
                {
                    myCamera = FindObjectOfType<CamaraControlObject>().GetComponent<CamaraControlObject>();
                }
                if (myCamera != null)
                {
                    
                    if(TileManager.instance.currentTurn == unit.myUnit.team){
                        TileManager.instance.SelectUnit(unit.myUnit);
                    }else{
                        TileManager.instance.MoveCameraToUnit(unit.myUnit);
                    }
                    //myCamera.transform.position = new Vector3(unit.myUnit.transform.position.x, myCamera.transform.position.y, unit.myUnit.transform.position.z);
                }
                
            }
        }
    }
}
