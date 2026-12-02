using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

[System.Serializable]
public struct AnimationStep
{
    public Vector3 position;
    public Quaternion rotation;
    public string sound;
    public float soundDelay;
    public bool haveSound;
    public float duration;
    public bool canUseSpecialSound;
    public Soundkind kind;
}

[System.Serializable]
public struct SoundBlock
{
    public Soundkind kind;
    public string sound;
}


[System.Serializable]
public struct ModelSlot
{
    public AnimationManageSistem model;
    [Range(1, 100)] public int rate;
}

public enum Soundkind
{
    takeDamage,
    atac,
    die,
    sumoned,
    step
}

[System.Serializable]
public struct EvolutionData
{
    public TiposFichas evolution;
    public int lvlNeeded;
}

[System.Serializable]
public struct FactionSkinSlot
{
    public Kingdoms kingdom;
    public ModelSlot[] models;
}

/*[System.Serializable]

public struct FactionData
{
    public Sprite factionIcon;
}*/

[System.Serializable]
public struct EstadisticasFichasBase
{
    public Faction[] myFactions;
    public EvolutionData MyEvo;
    public TiposFichas preEvolution;
    public string razaCriatura;
    public LenguageTexts[] translatedRace;
    public string[] posiblesNombresCriatura;
    [SerializeField] public Tecnica[] movimientosGenerales;
    [SerializeField] public Pasivas[] myPasiva;
    public ModelSlot[] modelo;
    public FactionSkinSlot[] factionModels;
    public BaseFichas modeloBase;
    public Sprite icono;
    public Sprite retratoTarjeta;
    public int fuerzaBasica;
    public int magiaBasica;
    public int destrezaBasica;
    public int puntosDeAccion;
    public int HPbase;
    public float fuerzaPorNivel;
    public float magiaPorNivel;
    public float destrezaPorNivel;
    public float puntosDeAccionPorNivel;
    public float HPPorNivel;

    public int experienciaPorNivel;
    public int experienciaBase;

    public FichaEnMapa fichaPropia;

    public SoundBlock[] myOwnSounds;

    public int evolutionStage;

    public AnimationManageSistem ReturnModel(Kingdoms testingKingdom, AnimationManageSistem specificModel)
    {
        if (specificModel) return specificModel;

        ModelSlot[] filteredList = modelo;

        if (testingKingdom)
        {
            if(factionModels != null) foreach(FactionSkinSlot fact in factionModels)
            {
                if (fact.kingdom == testingKingdom) filteredList = modelo.Concat(fact.models).ToArray();
            }
        }

        bool falseTrue = false;

        int randomPull = 0;

        foreach (ModelSlot current in filteredList)
        {
            if (current.model)
            {
                falseTrue = true;
                randomPull += current.rate;
            }
        }

        if (falseTrue)
        {
            randomPull = Random.Range(0, randomPull);
            foreach (ModelSlot current in filteredList)
            {
                if (current.model)
                {
                    randomPull -= current.rate;

                    if (randomPull <= 0) return current.model;
                }
            }
        }
        return null;
    }

    public LenguageTexts[] ReturnRace()
    {
        
        return translatedRace;
    }

    public string ReturnRace(Lenguage targetLenguage)
    {
        foreach (LenguageTexts l in translatedRace)
        {
            if (l.lenguage == targetLenguage)
            {
                return l.description;
            }
        }
        return razaCriatura;
    }

}
