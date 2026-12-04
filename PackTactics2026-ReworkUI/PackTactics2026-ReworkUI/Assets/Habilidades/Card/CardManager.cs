using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using TMPro;


public class CardManager : MonoBehaviour
{
    public List<Card> myCards = new List<Card>();
    public Card testCard;
    public Transform top;
    public Transform down;
    public int testSpanwNumber;
    public CheckSkillSistem check;
    public TextMeshProUGUI limit;

    [SerializeField] private TextMeshProUGUI activeTeamCoins;
    private int displayedCoins = int.MinValue;

    private void Awake()
    {
        if (!activeTeamCoins) return;
        var canvas = activeTeamCoins.GetComponentInParent<Canvas>();
        if (!canvas) return;
        foreach (var counter in canvas.rootCanvas.GetComponentsInChildren<PointDisplay>(true))
            counter.HideTeamCurrency();
    }

    private void LateUpdate()
    {
        if (!activeTeamCoins || !TileManager.instance || !RecursosPersistentes.instancia) return;
        var teams = RecursosPersistentes.instancia.diccionarioEquipos;
        if (teams == null || !teams.TryGetValue(TileManager.instance.currentTurn, out var team)) return;
        if (displayedCoins == team.points) return;
        displayedCoins = team.points;
        activeTeamCoins.text = displayedCoins.ToString();
    }

    public bool isPlayingCard = false;

    public AudioManager audioManager;

    public CamaraSelectionRaycaster camaraCaster;

    public MesagesColection[] AlarmMesage;
    public TileManager tileManager;


    public void Begine()
    {
        
        for (int i = 0; i < testSpanwNumber; i++)
        {
            for (int x = 1; RecursosPersistentes.instancia.numeroEquipos >= x; x++)
            {
                AddCard(testCard, x);
            }
        }

        if (!camaraCaster) camaraCaster =  FindObjectOfType<CamaraSelectionRaycaster>();

    }

    public void TutorialBegine(BeginingCards[] tutorialCards, bool reset)
    {
        if(reset)foreach (int i in RecursosPersistentes.instancia.diccionarioEquipos.Keys)
        {
            while (RecursosPersistentes.instancia.diccionarioEquipos[i].myCards.Any())
            {
                RemoveCard(RecursosPersistentes.instancia.diccionarioEquipos[i].myCards.First(), i);
            }

        }
        foreach (BeginingCards tc in tutorialCards)
        {
            if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(tc.team))
            {
                if (tc.card)
                {
                    AddCard(tc.card, tc.team);
                }
            }
        }
        NewTurnUpdate();
    }

    public void NewTurnUpdate()
    {
        if (!camaraCaster) camaraCaster = FindObjectOfType<CamaraSelectionRaycaster>();
        foreach (Card c in myCards)
        {
            c.DisableAction();
            c.gameObject.SetActive(false);
            if (camaraCaster && c.myExceptions) camaraCaster.RemoveException(c.myExceptions);
        }
        
        myCards = RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].myCards;
        foreach (Card c in myCards)
        {
            c.DisableAction();
            c.gameObject.SetActive(true);
            if (camaraCaster && c.myExceptions) camaraCaster.AddExceotion(c.myExceptions);
        }
        UpdateCards();
    }

    public void AnimateCard(int place)
    {
        List<AnimationStep> asister = new List<AnimationStep>();
        AnimationStep step;

        step.position = top.position;
        step.rotation = transform.rotation;
        step.sound = "";
        step.soundDelay = 0;
        step.haveSound = false;
        step.duration = 0.01f;
        step.canUseSpecialSound = false;
        step.kind = Soundkind.step;

        asister.Add(step);

        step.position = Vector3.Lerp(top.position, down.position, (float)((float)(place+1) / (float)RecursosPersistentes.instancia.mercados));
        step.rotation = transform.rotation;
        step.sound = "";
        step.soundDelay = 0;
        step.haveSound = false;
        step.duration = 0.1f;
        step.canUseSpecialSound = false;
        step.kind = Soundkind.step;

        asister.Add(step);

        step.position = Vector3.Lerp(top.position, down.position, (float)((float)place / (float)RecursosPersistentes.instancia.mercados));
        step.rotation = transform.rotation;
        step.sound = "";
        step.soundDelay = 0;
        step.haveSound = false;
        step.duration = 0.05f;
        step.canUseSpecialSound = false;
        step.kind = Soundkind.step;

        asister.Add(step);

        myCards[place].publicAnimation(asister.ToArray());
    }

    public void ResetAnoters()
    {
        foreach (Card c in myCards)
        {
            c.ActiveAction();
        }
    }

    public void RemoveCard(Card removed, int i)
    {

        RecursosPersistentes.instancia.diccionarioEquipos[i].myCards.Remove(removed);
        if (camaraCaster) camaraCaster.RemoveException(removed.myExceptions);
        //if (TileManager.instance.currentTurn == i) myCards.Remove(removed);
        Destroy(removed.gameObject);
        UpdateCards();
        
    }

    public void AddCard(Card added, int i)
    {
        if (RecursosPersistentes.instancia) if(RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(i))if (RecursosPersistentes.instancia.diccionarioEquipos[i].myCards.Where(slot => slot).Count() < RecursosPersistentes.instancia.mercados)
        {
            Card asister = Instantiate(added, transform, false);
            asister.myManager = this;
            asister.transform.localScale = new Vector3(1, 1, 1);
            RecursosPersistentes.instancia.diccionarioEquipos[i].myCards.Add(asister);
            PlaySound("SFX_Card");

            bool visible = TileManager.instance.currentTurn == i;
            asister.gameObject.SetActive(visible);
            if (visible && camaraCaster && asister.myExceptions) camaraCaster.AddExceotion(asister.myExceptions);
        }
        else
        {
            PlaySound("SFX_Burn");
            
        }
        
        UpdateCards();
        
    }

    public void PlaySound(string soundName)
    {
        if (audioManager == null) audioManager = FindObjectOfType<AudioManager>().GetComponent<AudioManager>();
        if (audioManager != null) audioManager.Play(soundName);
    }

    public bool CheckCards()
    {
        return myCards.Where(card => card == null).Any();
    }

    public void RemoveNull()
    {
        myCards.RemoveAll(card => !card);
    }

    public void UpdateCards()
    {
        if (TileManager.instance && RecursosPersistentes.instancia &&
            RecursosPersistentes.instancia.diccionarioEquipos.TryGetValue(TileManager.instance.currentTurn, out var team))
            myCards = team.myCards;
        if (CheckCards()) RemoveNull();
        for (int i = 0; i < myCards.Count ; i++)
        {
            if (myCards[i] != null)
            {
                float slot = (float)i / Mathf.Max(1, RecursosPersistentes.instancia.mercados);
                myCards[i].transform.position = Vector3.Lerp(top.position, down.position, slot);
            }
                
        }
        limit.text = $"{myCards.Count}/{RecursosPersistentes.instancia.mercados}";
        if (TileManager.instance != null)
        {
            TileManager.instance.CheckActionAbaile();
            TileManager.instance.myMarket.UpdateCanBuy();
        }

    }

    public void SendCheck(Card card)
    {
        if (check == null) check = FindObjectOfType<CheckSkillSistem>().GetComponent<CheckSkillSistem>();
        if (check != null)
        {
            check.LoadData(card);
        }
    }

    public void CardExesAlarm()
    {
        if (!tileManager)
        {
            tileManager = FindObjectOfType<TileManager>();
        }
        if (tileManager)
        {
            if (tileManager.mesageSistem)
            {
                tileManager.mesageSistem.LoadMesage(AlarmMesage);
            }
        }
    }
}
