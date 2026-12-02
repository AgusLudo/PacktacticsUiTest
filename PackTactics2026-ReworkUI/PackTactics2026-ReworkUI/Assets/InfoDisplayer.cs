// using System.Timers;
using System;
// using System.Drawing;
// using System.Threading;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InfoDisplayer : MonoBehaviour
{
    [SerializeField] private Sprite retratoCachorroAlfa;
    public GameObject icono;
    public GameObject bandera;
    public GameObject iconator;
    public TextMeshProUGUI nombre;
    public GenelarTextTranslader raza;
    public TextMeshProUGUI dano;
    public TextMeshProUGUI energia;
    public TextMeshProUGUI vida;
    public TextMeshProUGUI curacion;
    public TextMeshProUGUI lvl;

    public TextMeshProUGUI expText;

    public Image expBar;
    public Image HPBar;
    public Image APBar;

    public GameObject nameTag;

    public GameObject banderaEquipoActivo;

    public SkillBotonManager botonses;

    public TurnDataShow banderaBajoBoton;
    public DisplayTeamFeedBack feedback;
    public GenelarTextTranslader TurnText;

    public Image botonColor;

    public StatsDisplaySistem displayStats;

    public Image[] Stars;

    

    

    public float CountDawn;

    public Color baseColot;

    public Color dangerColor;

    public PrevievFill previever;

    public PrevievFill LvlPreviever;

    public FactionPullContainer unitFaction;


    public void FeedBacker(int chosenSkill)
    {
        if(botonses) botonses.FeedBacker(chosenSkill);
    }

    public void ActivatePrevievFiell(bool active, float posit, float counter){
        if (previever){
            previever.Activate(active);
            if(active){
                var highlight = previever.imageBar;
                var rect = highlight.rectTransform;
                float current = APBar.fillAmount;
                rect.anchorMin = new Vector2(Mathf.Clamp(current - counter, 0f, current), 0f);
                rect.anchorMax = new Vector2(current, 1f);
                rect.offsetMin = rect.offsetMax = Vector2.zero;
                highlight.fillAmount = 1f;
            }
        }
    }


    public void Update(){
        if(CountDawn != 0){
            LoadScreamer();
        }
    }

    public void Ticker(float x){
        CountDawn = x;
    }

    public void LoadScreamer(){

        CountDawn -= Time.deltaTime;
        if(CountDawn < 0){
            CountDawn = 0;
        }
        float t = CountDawn;

        t = Math.Clamp(t, 0f, 1f); // Asegúrate de que t esté entre 0 y 1

        // int r = (int)(baseColot.r + (dangerColor.r - baseColot.r) * t);
        // int g = (int)(baseColot.g + (dangerColor.g - baseColot.g) * t);
        // int b = (int)(baseColot.b + (dangerColor.b - baseColot.b) * t);
        // int a = (int)(baseColot.a + (dangerColor.a - baseColot.a) * t);

        APBar.color = Color.Lerp(baseColot, dangerColor, t);
        
    }

    public void ChangeActiveFlag(int currentTeam)
    {

        banderaEquipoActivo.GetComponent<Image>().color = new Color(RecursosPersistentes.instancia.coloresEquipos[currentTeam].myColor.r, RecursosPersistentes.instancia.coloresEquipos[currentTeam].myColor.g, RecursosPersistentes.instancia.coloresEquipos[currentTeam].myColor.b, .2f);
        if (botonColor != null) botonColor.color = RecursosPersistentes.instancia.coloresEquipos[currentTeam].myColor;
        if(banderaBajoBoton)banderaBajoBoton.UpdateFlag(RecursosPersistentes.instancia.coloresEquipos[currentTeam].bandera, RecursosPersistentes.instancia.coloresEquipos[currentTeam].factionIcon, RecursosPersistentes.instancia.equiposTraspaso[currentTeam - 1].nombreEquipo);
        if (TurnText) TurnText.ChangeColor(RecursosPersistentes.instancia.coloresEquipos[currentTeam].textColor);
        
        if (feedback != null)
        {
            feedback.UpdateTeam(currentTeam);
        }

        botonses.gameObject.SetActive(false);
    }

    public void ActiveSkillWindow(FichaEnMapa ficha, bool activado)
    {

        botonses.gameObject.SetActive(activado);
        if (ficha != null) botonses.ShowSkill(ficha);
    }

    public void ActivateData(FichaEnMapa ficha, bool activado)
    {
        iconator.SetActive(activado);
        if (activado)
        {
            
            bandera.GetComponent<Image>().color = RecursosPersistentes.instancia.coloresEquipos[ficha.team].myColor ;
            var especie = ficha.myStats.miOrigen.estadisticaslvl0;
            bool usarRetrato = retratoCachorroAlfa && string.Equals(especie.ReturnRace(Lenguage.Espaniol), "Cachorro alfa", StringComparison.OrdinalIgnoreCase);
            var portrait = icono.GetComponent<Image>();
            portrait.sprite = especie.retratoTarjeta ? especie.retratoTarjeta : (usarRetrato ? retratoCachorroAlfa : especie.icono);
            portrait.preserveAspect = true;
            nombre.text = $"{ficha.myStats.name}";
            raza.LoadOptions(ficha.myStats.miOrigen.estadisticaslvl0.ReturnRace(), ficha.myStats.miOrigen.estadisticaslvl0.ReturnRace(Lenguage.Espaniol));
            nameTag.SetActive(nombre.text != ficha.myStats.miOrigen.estadisticaslvl0.ReturnRace(Lenguage.Espaniol));




            lvl.text = $"lvl: {ficha.myStats.lvl}";
            dano.text = $"Da�o: {ficha.myStats.fuerzaActual}";
            energia.text = $"AP: {ficha.myStats.puntosDeAccionActual}/ {ficha.myStats.puntosDeAccionMaximos}";
            vida.text = $"HP: {ficha.myStats.HPActual}/{ficha.myStats.HPMaximaActual}";
            expText.text = $"EXP";
            curacion.text = $"Heal: {ficha.myStats.magiaActual}";
            expBar.fillAmount = (float)ficha.myStats.exp / (float)((ficha.myStats.miOrigen.estadisticaslvl0.experienciaPorNivel * ficha.myStats.lvl) + ficha.myStats.miOrigen.estadisticaslvl0.experienciaBase);
            HPBar.fillAmount = (float)ficha.myStats.HPActual / (float)(ficha.myStats.HPMaximaActual);
            APBar.fillAmount = (float)ficha.myStats.puntosDeAccionActual / (float)(ficha.myStats.puntosDeAccionMaximos);
            if (displayStats)displayStats.UpdateData(ficha);
            ActivateStars(ficha);
            ActiveSkillWindow(ficha, activado);
            if (unitFaction) unitFaction.LoadPull(ficha.myStats.miOrigen.estadisticaslvl0.myFactions);
        }
    }

    public void ActivateStars(FichaEnMapa ficha)
    {

        if (ficha) for (int i = 0; i < Stars.Length; i++)
        {
            if (Stars[i])
            {
                    Stars[i].gameObject.SetActive(i < ficha.myStats.miOrigen.estadisticaslvl0.evolutionStage);
            }
        }
    }
}
