using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallDecoration : MonoBehaviour
{
    public float fallDuration = 0.5f;
    public float height = 4;
    public string sound = "Move";
    public GameObject particles;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(AnimationCoorrutine());
    }

    public IEnumerator AnimationCoorrutine()
    {
        Vector3 startingPosition = transform.position;
        float aLapsOfTime = 0;
        while (aLapsOfTime < fallDuration)
        {
            transform.position = Vector3.Lerp(new Vector3 (startingPosition.x, startingPosition.y + height, startingPosition.z), startingPosition, aLapsOfTime / fallDuration);
            
            aLapsOfTime += Time.deltaTime;
            yield return null;
        }
        FindObjectOfType<AudioManager>().Play(sound);
        transform.position = startingPosition;
        if(particles)Instantiate(particles, transform.position, transform.rotation);
    }
}
