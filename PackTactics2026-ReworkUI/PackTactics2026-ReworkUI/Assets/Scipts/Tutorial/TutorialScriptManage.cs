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
                    if(!coverObject) RecursosPersistentes.instancia.scenManager.ChangeScene("ScenaMenuEntrada");
                    /*bool asist = false;
                    if (win) asist = win;
                    if (fail) asist = fail;*/
                    weFail = true;
                    coverObject.LoadScreen(win, newStep, this, currentStep);
                    if (currentStep) if(win) currentStep.ReturnStars(this);
                }
                Destroy(currentStep.gameObject);
                currentStep = Instantiate(newStep);
                LoadMesage(currentStep.Begine(this), currentStep.PreopenTutorial);
                List<CampainMesage> asisted = currentStep.WinMesage(this);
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
        ShowTurn();
        ShowPoints();
    }

    public void ShowTurn()
    {
        if (turnCount) turnCount.text = $"{timer}";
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
