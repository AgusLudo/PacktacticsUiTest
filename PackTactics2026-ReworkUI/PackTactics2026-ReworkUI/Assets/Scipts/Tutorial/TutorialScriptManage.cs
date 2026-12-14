using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.UI;
using TMPro;

public class TutorialScriptManage : TileManager
{

    public TutorialStep currentStep;
    //public List<TutorialStep> stepList;
    public int currentStepSlot = 0;
    public Tile BackGround;
    public CampainMesageSistem tutorialMesageBox;

    public QuestDataDisplay ChalengeInformer;

    public int timer;

    public bool weFail = false;

    public ScreenCover coverObject;

    public TextMeshProUGUI turnCount;
    private TMP_Text campaignCounter;

    public ShowImageScreen tutorialDisplay;


    public override void Awake()
    {

        if (RecursosPersistentes.instancia == null)
        {
            materialTesteo.Awake();
        }
        currentStep = RecursosPersistentes.instancia.Campain;
        //stepList = stepList.Where(x => x).ToList();
        //if (stepList.Count == 0) 

        if(!currentStep) RecursosPersistentes.instancia.scenManager.ChangeScene("ScenaMenuEntrada");
        currentStep = Instantiate(currentStep);
        RecursosPersistentes.instancia.size = new Vector2Int(22, 22);
        if (!generadorRandom)
        {
            generadorRandom = FindObjectOfType<HexGrid>();
        }if(!generadorRandom) RecursosPersistentes.instancia.scenManager.ChangeScene("ScenaMenuEntrada");
        generadorRandom.LayoutGrid();
        if (instance) Destroy(instance.gameObject);
        instance = this;
        tiles = new Dictionary<Vector3Int, HexTyle>();
        HexTyle[] hexTyles = GetComponentsInChildren<HexTyle>();
        //Debug.Log(transform.childCount);
        foreach (HexTyle hexTyle in hexTyles)
        {

            RegisterTile(hexTyle);

        }

        foreach (HexTyle hexTyle in hexTyles)
        {
            List<HexTyle> neighborgs = GetNeighboregs(hexTyle);
            hexTyle.neigbours = neighborgs;
        }

        foreach (HexTyle hexTyle in hexTyles)
        {
            hexTyle.ClearNeighboars();
        }
        ResetMap();
        if (!myCamera)
        {
            myCamera = FindObjectOfType<CamaraControlObject>().GetComponent<CamaraControlObject>();
        }
        if (myCamera) myCamera.Start();
        CampaignUI.Apply(this);
        LoadMesage(currentStep.Begine(this), currentStep.PreopenTutorial);
        ShowPoints();
        ShowTurn();
    }

    public void SetCamaraPositionTesting(int team)
    {
        if (myCamera == null)
        {
            myCamera = FindObjectOfType<CamaraControlObject>().GetComponent<CamaraControlObject>();
        }
        if (myCamera) if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(team))
            {
                var fichas = RecursosPersistentes.instancia.diccionarioEquipos[team].unidades.Where(ficha => ficha)
                        .Where(ficha => ficha.team == team);


                if (fichas.Any())
                {
                    Vector3 targetPlace = new Vector3(0, 0, 0);
                    foreach (FichaEnMapa f in fichas)
                    {
                        targetPlace += f.transform.position;
                    }
                    targetPlace = targetPlace / fichas.Count();

                    myCamera.AnimationForChangeTurn(targetPlace);
                }
            }
    }

    public void ResetTimer()
    {
        timer = 0;
    }

    public void ResetMap()
    {
        if (BackGround) foreach (HexTyle hexTyle in tiles.Values)
            {
                if (hexTyle)
                {
                    hexTyle.updateTile(BackGround);
                    hexTyle.GetCatched(0, 0);
                    if (hexTyle.objectOverMe) hexTyle.objectOverMe.TakeDamage(hexTyle.objectOverMe.myStats.HPMaximaActual, 0);
                }
                
            }
    }
    public void ResetPoints()
    {
        var keys = new List<int>(RecursosPersistentes.instancia.diccionarioEquipos.Keys);

        foreach (int i in keys)
        {
            RecursosPersistentes.instancia.ResetPoints(i);
        }
    }
    public void ResetCards()
    {
        var keys = new List<int>(RecursosPersistentes.instancia.diccionarioEquipos.Keys);

        foreach (int i in keys)
        {
            RecursosPersistentes.instancia.ResetCards(i);
        }
    }
    private TutorialStep pendingStep;

    private void BeginStep(TutorialStep step)
    {
        Destroy(currentStep.gameObject);
        currentStep = Instantiate(step);
        LoadMesage(currentStep.Begine(this), currentStep.PreopenTutorial);
        currentStep.WinMesage(this);
    }

    internal void ContinueAfterResult()
    {
        if (!pendingStep) return;
        var step = pendingStep;
        pendingStep = null;
        coverObject.gameObject.SetActive(false);
        weFail = false;
        BeginStep(step);
        ShowTurn();
        ShowPoints();
    }

    public override void EndTurn()
    {
        if (canInteract && !weFail)
        {

            if(!currentStep) RecursosPersistentes.instancia.scenManager.ChangeScene("ScenaMenuEntrada");
            (TutorialStep newStep, bool win, bool cover, bool archivedCondition) = currentStep.EvaluateTransition(this);
            if (archivedCondition)
            {
                if (cover)
                {
                    if (!coverObject)
                    {
                        RecursosPersistentes.instancia.scenManager.ChangeScene("ScenaMenuEntrada");
                        return;
                    }
                    weFail = true;
                    pendingStep = newStep;
                    if (tutorialMesageBox) tutorialMesageBox.gameObject.SetActive(false);
                    if (tutorialDisplay) tutorialDisplay.gameObject.SetActive(false);
                    if (ChalengeInformer) ChalengeInformer.gameObject.SetActive(false);
                    coverObject.LoadScreen(win, newStep, this, currentStep);
                    if (win) currentStep.ReturnStars(this);
                }
                else if (newStep) BeginStep(newStep);
            }
            else
            {
                if (currentStep) { /*LoadMesage(currentStep.NextTunrAction(this))*/currentStep.NextTunrAction(this); }
            }
            


            slotSelection = -1;
            tiler.gameObject.SetActive(false);
            bloqueExplicacion.SetActive(false);
            UnSelectUnit(null);

            {
                manageInterfaz.ActiveSkillWindow(chosenOne, false);
            }
            
        }
        if (weFail) return;
        ShowTurn();
        ShowPoints();
    }

    public void ShowTurn()
    {
        ExecuteLifeCheker();
        // The legacy counter was the button caption. Keep its localized action visible.
        if (turnCount)
        {
            if (!campaignCounter)
                campaignCounter = CampaignUI.Counter(turnCount.transform.parent);
            string label = (int)RecursosPersistentes.instancia.myLenguage == 0 ? "Turno" : "Turn";
            campaignCounter.text = $"{label} {timer}";
        }

        var state = RecursosPersistentes.instancia;
        if (!manageInterfaz || !state.diccionarioEquipos.TryGetValue(currentTurn, out var team)) return;
        var color = state.coloresEquipos[currentTurn];
        if (manageInterfaz.botonColor) manageInterfaz.botonColor.color = color.myColor;
        if (manageInterfaz.banderaBajoBoton)
        {
            string fallback = (int)state.myLenguage == 0 ? "Equipo" : "Team";
            string title = string.IsNullOrWhiteSpace(team.nombreEquipo) ? $"{fallback} {currentTurn}" : team.nombreEquipo;
            manageInterfaz.banderaBajoBoton.UpdateFlag(color.bandera, color.factionIcon, title);
        }
    }

    public override void ExecuteLifeCheker()
    {
        base.ExecuteLifeCheker();
        HideUnusedRows();
    }

    public override void ShowPoints()
    {
        base.ShowPoints();
        HideUnusedRows();
    }

    // Campaign steps register reserve teams even when they have no pieces on the board.
    private void HideUnusedRows()
    {
        if (!displayLifeBarrs) return;
        var teams = RecursosPersistentes.instancia.diccionarioEquipos;
        for (int i = 0; i < displayLifeBarrs.teams.Length; i++)
        {
            bool occupied = teams.TryGetValue(i + 1, out var team) &&
                team.unidades != null && team.unidades.Any(unit => unit != null);
            var row = displayLifeBarrs.teams[i];
            if (row && !occupied) row.gameObject.SetActive(false);
            if (!teamShower || i >= teamShower.teamFlags.Length || !teamShower.teamFlags[i]) continue;
            if (occupied)
            {
                var color = RecursosPersistentes.instancia.coloresEquipos[i + 1];
                teamShower.UpdatePointsFlag(i + 1, color.bandera, color.factionIcon);
            }
            else teamShower.teamFlags[i].gameObject.SetActive(false);
        }
    }

    public void CloseMesage()
    {
        if (tutorialMesageBox)
        {
            tutorialMesageBox.NextMesage();
        }
    }

    public void LoadMesage(List<CampainMesage> text, bool open)
    {
        if (ShowTutorial(currentStep.tutorialProg, open)) return;
        if (tutorialMesageBox)
        {

            tutorialMesageBox.resiveMesage(text);
            
        }
    }

    public override void PlaySkill(HexTyle tile)
    {
        chosenOne.chosenSkill.Habilidad(chosenOne, tile);
        if(currentStep) if(currentStep.unlimitedStamine)chosenOne.ResetActionPoints();
        UpdateSelect();
    }

    public bool ShowTutorial(ShowerImage[] newTutorial, bool open)
    {
        if (tutorialDisplay)
        {
            tutorialDisplay.LoadTutorial(newTutorial, open);
        }

        return false;
    }

    public override void OnDeathActionGeneral(FichaEnMapa unit){

    }
}
