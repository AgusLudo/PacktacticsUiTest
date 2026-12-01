using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class ShowSpritesMenue : MonoBehaviour
{
    public Sprite savedSprite;
    public Image sprite;
    public FillSlidersBeginingTeam manageSliders;
    public Sprite defaultSprite;
    public void LoadSprite(Sprite newSprite, FillSlidersBeginingTeam newmanager)
    {
        if (newmanager) manageSliders = newmanager;
        if (newSprite)
        {
            
            savedSprite = newSprite;
            sprite.sprite = newSprite;
            
        }
        else
        {
            savedSprite = null;
            sprite.sprite = defaultSprite;
            
        }
        this.gameObject.SetActive(sprite.sprite);
        
        
    }

    public void choseSprite()
    {
        if (manageSliders) manageSliders.ChoseSpriteForSlot(savedSprite);
    }
}
