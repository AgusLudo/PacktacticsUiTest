using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;



[Serializable]
public struct CoinContainer
{
    public GameObject[] coinsCount;
    public Vector3 place;
    public Vector3 fallPlace;
}

[Serializable]
public struct GraveyardSlot
{
    public FichaEnMapa deadToken;
    public Vector3 position;
}

[Serializable]
public struct Graveyard
{
    public GraveyardSlot[] graves;
}


public class DecorationPlace : MonoBehaviour
{
    public GameObject coinPref;
    public static DecorationPlace instance;
    public Dictionary<int, CoinContainer> coinPlace = new Dictionary<int, CoinContainer>();
    public float height = 3;
    public Graveyard[] graveyard = new Graveyard[4];
    public AudioManager audioManage;

    private void Awake()
    {
        instance = this;

    }

    public void UpdateCoins(int index,int currentCoins, int maxCoins, Vector3 coordenates)
    {
        if (!coinPlace.ContainsKey(index))
        {
            Register(index, maxCoins, coordenates);
        }
        for (int i = 0; i < coinPlace[index].coinsCount.Length; i++)
        {
            if (i < currentCoins)
            {
                if (!coinPlace[index].coinsCount[i].activeSelf)
                {
                    coinPlace[index].coinsCount[i].transform.position = coinPlace[index].fallPlace;
                    StartCoroutine(PlaySoundCoorrutine(.05f, "SFX_CoinFall"));
                } 
                coinPlace[index].coinsCount[i].SetActive(true);
            }
            else
            {
                coinPlace[index].coinsCount[i].SetActive(false);
            }
        }
    }

    public void Register(int indix, int maxCoins, Vector3 coordenates)
    {
        CoinContainer asister;
        asister.coinsCount = new GameObject[maxCoins];
        for(int i = 0; i < maxCoins; i++)
        {
            asister.coinsCount[i] = Instantiate(coinPref, coordenates, transform.rotation);
            asister.coinsCount[i].SetActive(false);
        }
        asister.place = coordenates;
        asister.fallPlace = new Vector3(coordenates.x, coordenates.y + height, coordenates.z);
        coinPlace[indix] = asister;
    }

    public void CreateGraveyard(Vector2Int maxMinX, Vector2Int maxMinY, int id)
    {
        Vector2Int filteredX;
        Vector2Int filteredY;
        filteredX = ReturnPositive(maxMinX);
        filteredY = ReturnPositive(maxMinY);
        filteredX = RepearMaxMin(filteredX);
        filteredY = RepearMaxMin(filteredY);
        maxMinX = RepearMaxMin(maxMinX);
        maxMinY = RepearMaxMin(maxMinY);

        int valuer = (filteredX.x + 1 - filteredX.y) * (filteredY.x + 1 - filteredY.y);

        graveyard[id].graves = new GraveyardSlot[valuer];
        int asister = 0;
        for (int x = maxMinX.y; x <= maxMinX.x; x++)
        {
            for (int y = maxMinY.y; y <= maxMinY.x; y++)
            {
                
                
                graveyard[id].graves[asister].position = UtilytiClass.GetPositionFromHexFromCordinate(x, y);
                
                asister += 1;
            }
        }
    }

    public Vector2Int ReturnPositive(Vector2Int vector)
    {
        if (vector.x < 0) vector.x = vector.x * (-1);
        if (vector.y < 0) vector.y = vector.y * (-1);
        return vector;
    }

    public bool HaveEmpty()
    {
        GraveyardSlot[] asister = new GraveyardSlot[0];
        foreach (Graveyard i in graveyard)
        {
            asister = asister.Concat(i.graves).ToArray();
        }
        return asister.Where(token => token.deadToken == null).Any();
    }

    public bool AskIfHave(TiposFichas origen)
    {
        GraveyardSlot[] asister = new GraveyardSlot[0];
        foreach (Graveyard i in graveyard)
        {
            asister = asister.Concat(i.graves).ToArray();
        }
        return asister.Where(token => token.deadToken != null).Where(token => token.deadToken.myStats.miOrigen == origen).Any();
    }

    public FichaEnMapa GetToken(TiposFichas origen)
    {
        for (int i = 0; i < graveyard.Length; i++)
        {
            for (int s = 0; s < graveyard[i].graves.Length; s++)
            {

                if (graveyard[i].graves[s].deadToken != null)
                {
                    if (graveyard[i].graves[s].deadToken.myStats.miOrigen == origen)
                    {
                        FichaEnMapa asister = graveyard[i].graves[s].deadToken;
                        graveyard[i].graves[s].deadToken = null;

                        return asister;
                    }
                    //graveyard[i].graves[s].deadToken.myStats.miOrigen = origen;
                    
                }
            }
        }


        return default;
    }

    public Vector3 ReturnPlace(FichaEnMapa caller)
    {
        for (int i = 0; i < graveyard.Length; i++)
        {
            for (int s = 0; s < graveyard[i].graves.Length; s++)
            {
                
                if (graveyard[i].graves[s].deadToken == null)
                {
                    graveyard[i].graves[s].deadToken = caller;
                    
                    return graveyard[i].graves[s].position;
                }
            }
        }
        
        
        return default;
    }

    public Vector2Int RepearMaxMin(Vector2Int tested)
    {
        if (tested.x < tested.y)
        {
            int asist = tested.x;
            tested.x = tested.y;
            tested.y = asist;
        }
        return tested;
    }

    public IEnumerator PlaySoundCoorrutine(float espera, string soundName)
    {
        yield return new WaitForSeconds(espera);
        if (audioManage == null) audioManage = FindObjectOfType<AudioManager>();
        if (audioManage != null) audioManage.Play(soundName);
    }
}
