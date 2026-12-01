using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MovingBox : MonoBehaviour
{
    public bool mooving = false;
    public bool presed = false;
    public float moving = 0;
    public float movingSpeed = 1;
    public Transform startingPosition;
    public Transform finalPosition;
    public Image SpriteToChange;
    public Sprite sprite1;
    public Sprite sprite2;
    //public Transform battleData;


    private void Start()
    {
        if (startingPosition)
            {
                transform.position = startingPosition.position;
            }
    }

    public void Update()
    {
        if (mooving)
        {
            if (presed)
            {
                moving += Time.deltaTime * movingSpeed;
                if (moving >= 1)
                {
                    moving = 1;
                    mooving = false;
                }
                moveDisplay();
            }
            else
            {
                moving -= Time.deltaTime * movingSpeed;
                if (moving <= 0)
                {
                    moving = 0;
                    mooving = false;
                }
                moveDisplay();
            }
        }
    }

    public void Activate()
    {
        mooving = true;
        presed = !presed;
        SwampSkin();
    }

    void moveDisplay()
    {
        if (startingPosition) if (finalPosition)
                    transform.position = Vector3.Lerp(startingPosition.position, finalPosition.position, moving);
    }

    void SwampSkin()
    {
        if (SpriteToChange)
        {
            if (presed)
            {
                if (sprite1)
                {
                    SpriteToChange.sprite = sprite1;
                }
            }
            else
            {
                if (sprite2)
                {
                    SpriteToChange.sprite = sprite2;
                }
            }
        }
    }

}
