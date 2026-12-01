using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundControler : MonoBehaviour
{
    public float lifetime = 1;
    public bool unmortal=false;
    public float earlyDeat = 0.5f;
    // Start is called before the first frame update
    public void LoadTime(float newLifeTime, bool isUnmortal, float NewearlyDeat)
    {
        lifetime = newLifeTime;
        unmortal = isUnmortal;
        earlyDeat = newLifeTime * earlyDeat;
    }

    // Update is called once per frame
    void Update()
    {
        if (!unmortal)
        {
            lifetime -= Time.deltaTime;
            earlyDeat -= Time.deltaTime;
            if (lifetime <= 0) Destroy(this.gameObject);
        }
    }

    public void OnDisable()
    {
        Kill();
    }

    public (float, bool) ReturnAlive()
    {
        return (lifetime, (earlyDeat > 0));
    }

    public void Kill()
    {
        Destroy(this.gameObject);
    }
}
