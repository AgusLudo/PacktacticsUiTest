using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PrevievFiller : MonoBehaviour, ITranslate
{
    public Image showImage;

    public GenelarTextTranslader unitName;

    public GenelarTextTranslader[] SkillsColection;
    public Button[] buttons;

    public TextMeshProUGUI HP;
    public TextMeshProUGUI AP;
    public TextMeshProUGUI damage;
    public TextMeshProUGUI heal;

    public TiposFichas savedUnit;

    public GenelarTextTranslader skillDescription;
    public int chosenSkill = -1;

    public Button levelUp;
    public Button lelveDown;

    public FactionPullContainer factionPull;


    public void LoadUnit(TiposFichas unit){
        if(unit){
            savedUnit = unit;
            if (levelUp)
            {
                if (unit.estadisticaslvl0.MyEvo.evolution)
                {
                    levelUp.gameObject.SetActive(true);
                }
                else
                {
                    levelUp.gameObject.SetActive(false);
                }
            }
            if (lelveDown)
            {
                if (unit.estadisticaslvl0.preEvolution)
                {
                    lelveDown.gameObject.SetActive(true);
                }
                else
                {
                    lelveDown.gameObject.SetActive(false);
                }
            }
            if (skillDescription)
            {
                skillDescription.LoadOptions(new LenguageTexts[0], "");
                chosenSkill = -1;
            }
            if(showImage){
                if(unit.estadisticaslvl0.icono){
                    showImage.gameObject.SetActive(true);
                    showImage.sprite = unit.estadisticaslvl0.icono;
                }else{
                    showImage.gameObject.SetActive(false);
                }
            }
            if(unitName){
                unitName.LoadOptions(unit.estadisticaslvl0.ReturnRace(), unit.estadisticaslvl0.ReturnRace(RecursosPersistentes.instancia.myLenguage));
            }
            for(int i = 0; i < SkillsColection.Length; i++){
                if (SkillsColection[i] && buttons[i])
                {
                    if(i < unit.estadisticaslvl0.movimientosGenerales.Length){
                        if(unit.estadisticaslvl0.movimientosGenerales[i]){
                            buttons[i].gameObject.SetActive(true);
                            SkillsColection[i].LoadOptions(unit.estadisticaslvl0.movimientosGenerales[i].ReturnName(), "");
                        }else{
                            buttons[i].gameObject.SetActive(false);
                        }

                    }else{
                        buttons[i].gameObject.SetActive(false);  
                    }
                }

            }
            if(HP){
                HP.text = $"{unit.estadisticaslvl0.HPbase} + {unit.estadisticaslvl0.HPPorNivel}*lvl";
            }
            if(AP){
                AP.text = $"{unit.estadisticaslvl0.puntosDeAccion} + {unit.estadisticaslvl0.puntosDeAccionPorNivel}*lvl";
            }
            if(damage){
                damage.text = $"{unit.estadisticaslvl0.fuerzaBasica} + {unit.estadisticaslvl0.fuerzaPorNivel}*lvl";
            }
            if(heal){
                heal.text = $"{unit.estadisticaslvl0.magiaBasica} + {unit.estadisticaslvl0.magiaPorNivel}*lvl";
            }
            if (factionPull)
            {
                factionPull.LoadPull(unit.estadisticaslvl0.myFactions);
                
            }
        }

    }

    public void CreateDescription(int place)
    {
        if (savedUnit && skillDescription)
        {
            if(place >=0 && place < savedUnit.estadisticaslvl0.movimientosGenerales.Length)
            {
                if (savedUnit.estadisticaslvl0.movimientosGenerales[place])
                {
                    skillDescription.LoadOptions(savedUnit.estadisticaslvl0.movimientosGenerales[place].GeneralDescription(), "");
                }
                chosenSkill = place;
            }
        }
    }

    public void RiseEvolution()
    {
        if (savedUnit) if (savedUnit.estadisticaslvl0.MyEvo.evolution) LoadUnit(savedUnit.estadisticaslvl0.MyEvo.evolution);
    }

    public void ReduceEvolution()
    {
        if (savedUnit) if (savedUnit.estadisticaslvl0.preEvolution) LoadUnit(savedUnit.estadisticaslvl0.preEvolution);
    }

    public void Translate(){
        int asister = chosenSkill;
        LoadUnit(savedUnit);
        CreateDescription(asister);
    }
}
