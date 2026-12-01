using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class MesageManage : MonoBehaviour
{
    public MesageBox[] box;

    public void LoadMesage(MesagesColection[] newMesages)
    {
        
        MesageBox[] asister = box.Where(x => x).ToArray();
        if (asister.Any())
        {
            asister[Random.Range(0, asister.Length)].LoadMesage(newMesages);
        }
    }
}
