using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class swapColorShower : MonoBehaviour
{
    public Color[] baseColor;
    public Color[] secundaryColor;
    public Texture2D[] BigTexture;
    public Texture2D[] MediumTexture;
    public Texture2D[] SmallTexture;

    public int slotColorBase = 0;
    public int slotColorSecundary = 0;

    public int slotTextureBig = 0;
    public int slotTextureMedium = 0;
    public int slotTextureSmall = 0;

    public SwapColorTester[] big;
    public SwapColorTester[] mediun;
    public SwapColorTester[] smal;

    
    public void Start()
    {
        foreach (SwapColorTester i in big)
        {
            if (i)
            {
                i.SetBaseColor(baseColor[slotColorBase]);
                i.SetSecundaryColor(secundaryColor[slotColorSecundary]);

                i.SetSecundaryPatern(BigTexture[slotTextureBig]);
            }
        }

        foreach (SwapColorTester i in mediun)
        {
            if (i)
            {
                i.SetBaseColor(baseColor[slotColorBase]);
                i.SetSecundaryColor(secundaryColor[slotColorSecundary]);

                i.SetSecundaryPatern(MediumTexture[slotTextureMedium]);
            }
        }

        foreach (SwapColorTester i in smal)
        {
            if (i)
            {
                i.SetBaseColor(baseColor[slotColorBase]);
                i.SetSecundaryColor(secundaryColor[slotColorSecundary]);

                i.SetSecundaryPatern(SmallTexture[slotTextureSmall]);
            }
        }
    }

    // Update is called once per frame
    public void moveColorBase(int x)
    {
        if(x > 0)
        {
            slotColorBase += 1;
            if (slotColorBase >= baseColor.Length) slotColorBase = 0;
        }
        else
        {
            slotColorBase -= 1;
            if (slotColorBase < 0) slotColorBase = baseColor.Length-1;
        }
        UpdateBaseColors();
    }

    public void moveColorDecoration(int x)
    {
        if (x > 0)
        {
            slotColorSecundary += 1;
            if (slotColorSecundary >= secundaryColor.Length) slotColorSecundary = 0;
        }
        else
        {
            slotColorSecundary -= 1;
            if (slotColorSecundary < 0) slotColorSecundary = secundaryColor.Length -1;
        }

        UpdateSecundaryColors();
    }

    public void movePatern(int x)
    {
        if (x > 0)
        {
            slotTextureBig += 1;
            slotTextureMedium += 1;
            slotTextureSmall += 1;
            if (slotTextureBig >= BigTexture.Length) slotTextureBig = 0;
            if (slotTextureMedium >= MediumTexture.Length) slotTextureMedium = 0;
            if (slotTextureSmall >= SmallTexture.Length) slotTextureSmall = 0;
        }
        else
        {
            slotTextureBig -= 1;
            slotTextureMedium -= 1;
            slotTextureSmall -= 1;
            if (slotTextureBig < 0) slotTextureBig = BigTexture.Length - 1;
            if (slotTextureMedium < 0) slotTextureMedium = MediumTexture.Length-1;
            if (slotTextureSmall < 0) slotTextureSmall = SmallTexture.Length - 1;
        }

        UpdateSecundaryPatern();
    }

    public void UpdateBaseColors()
    {
        foreach (SwapColorTester i in big)
        {
            if (i)
            {
                i.SetBaseColor(baseColor[slotColorBase]);
            }
        }

        foreach (SwapColorTester i in mediun)
        {
            if (i)
            {
                i.SetBaseColor(baseColor[slotColorBase]);
            }
        }

        foreach (SwapColorTester i in smal)
        {
            if (i)
            {
                i.SetBaseColor(baseColor[slotColorBase]);
            }
        }
    }

    public void UpdateSecundaryColors()
    {
        foreach (SwapColorTester i in big)
        {
            if (i)
            {
                i.SetSecundaryColor(secundaryColor[slotColorSecundary]);
            }
        }

        foreach (SwapColorTester i in mediun)
        {
            if (i)
            {
                i.SetSecundaryColor(secundaryColor[slotColorSecundary]);
            }
        }

        foreach (SwapColorTester i in smal)
        {
            if (i)
            {
                i.SetSecundaryColor(secundaryColor[slotColorSecundary]);
            }
        }
    }

    public void UpdateSecundaryPatern()
    {
        foreach (SwapColorTester i in big)
        {
            if (i)
            {
                i.SetSecundaryPatern(BigTexture[slotTextureBig]);
            }
        }

        foreach (SwapColorTester i in mediun)
        {
            if (i)
            {
                i.SetSecundaryPatern(MediumTexture[slotTextureMedium]);
            }
        }

        foreach (SwapColorTester i in smal)
        {
            if (i)
            {
                i.SetSecundaryPatern(SmallTexture[slotTextureSmall]);
            }
        }
    }
}
