using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class SwapColorTester : MonoBehaviour
{
    [SerializeField] Material _mat;
    [SerializeField] GameObject pinted;

    public Color baseColor = Color.white;
    public Color secundaryColor = Color.white;
    public Texture2D secundaryPatern = null;
    public Color terciaryColor = Color.white;
    public Texture2D terciaryPatern = null;
    public Texture2D eyeMask = null;
    public Color eyesColor = Color.white;
    public Texture2D eyesColorMask = null;

    public Texture2D defaultTexture = null;



    public bool checkMaterial()
    {
        if(_mat) return true;
        MeshRenderer asister = null;
        if (pinted) asister = pinted.GetComponent<MeshRenderer>();
        if (asister) _mat = asister.materials[0];
        return _mat;
    }
    // Start is called before the first frame update
    void Start()
    {
        if (checkMaterial()) SetColor();
    }

    public void SetBaseColor(Color neBaseColor)
    {
        if (!checkMaterial()) return;
        baseColor = neBaseColor;
        if (_mat)
        {
            _mat.SetColor("_BaseColor", baseColor);
        }
    }

    public void SetSecundaryColor(Color newSecundaryColor)
    {
        if (!checkMaterial()) return;
        secundaryColor = newSecundaryColor;
        if (secundaryPatern)
        {
            _mat.SetTexture("_PaternMask", secundaryPatern);
            _mat.SetColor("_SecondColor", secundaryColor);
        }
    }

    public void SetSecundaryPatern(Texture2D newSecundaryPatern)
    {
        if (!checkMaterial()) return;
        secundaryPatern = newSecundaryPatern;
        if (secundaryPatern)
        {
            _mat.SetTexture("_PaternMask", secundaryPatern);
            _mat.SetColor("_SecondColor", secundaryColor);
        }
    }

    public void SetTerciaryColor(Color newTerciaryColor)
    {
        if (!checkMaterial()) return;
        terciaryColor = newTerciaryColor;
        if (terciaryPatern)
        {
            _mat.SetTexture("_TerciaryPatern", terciaryPatern);
            _mat.SetColor("_TerciaryColor", terciaryColor);
        }
    }

    public void SetTerciaryPatern(Texture2D newTerciaryPatern)
    {
        if (!checkMaterial()) return;
        terciaryPatern = newTerciaryPatern;
        if (terciaryPatern)
        {
            _mat.SetTexture("_TerciaryPatern", terciaryPatern);
            _mat.SetColor("_TerciaryColor", terciaryColor);
        }
    }

    public void SetEyeMask(Texture2D newEyesMask)
    {
        if (!checkMaterial()) return;
        eyeMask = newEyesMask;
        if (eyeMask)
        {
            _mat.SetTexture("_EyesMask", eyeMask);

        }

    }

    public void SetEyeColor(Color newTerciaryColor)
    {
        if (!checkMaterial()) return;
        eyesColor = newTerciaryColor;
        if (eyesColorMask)
        {
            _mat.SetTexture("_Eyes", eyesColorMask);
            _mat.SetColor("_EyesColor", eyesColor);
        }
    }

    public void SetEyePatern(Texture2D newTerciaryPatern)
    {
        if (!checkMaterial()) return;
        eyesColorMask = newTerciaryPatern;
        if (eyesColorMask)
        {
            _mat.SetTexture("_Eyes", eyesColorMask);
            _mat.SetColor("_EyesColor", eyesColor);
        }
    }
    // Update is called once per frame
    public void SetColor()
    {
        SetBaseColor(baseColor);
        SetSecundaryColor(secundaryColor);
        SetSecundaryPatern(secundaryPatern);
        SetTerciaryColor(terciaryColor);
        SetTerciaryPatern(terciaryPatern);
        SetEyeMask(eyeMask);
        SetEyeColor(eyesColor);
        SetEyePatern(eyesColorMask);
        
    }
}
