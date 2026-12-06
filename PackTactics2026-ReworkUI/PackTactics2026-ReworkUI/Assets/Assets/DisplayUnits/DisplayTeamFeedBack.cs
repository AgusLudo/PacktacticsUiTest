using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DisplayTeamFeedBack : MonoBehaviour
{
    public float time = 1f;

    public FlagSistem banderaEquipoActivo;
    public GenelarTextTranslader teamName;

    public AnimationStep[] steps;

    public AudioManager audioManager;

    public Transform beginingPosition;
    public Transform endPosition;

    public Coroutine myCoroutine;

    public Sprite cover;

    public LenguageTexts[] newTurnText;


    [SerializeField] private Image frame;
    [SerializeField] private Sprite plate;
    [SerializeField] private Sprite inset;

    private Image teamFill;
    private GenelarTextTranslader heading;

    private static void Center(RectTransform rect, float width, float height, float y)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.sizeDelta = new Vector2(width, height);
        rect.anchoredPosition = new Vector2(0, y);
    }

    private Image AddLayer(string layerName, Transform parent, Sprite sprite, float width, float height, float y)
    {
        var layer = new GameObject(layerName, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        layer.transform.SetParent(parent, false);
        layer.sprite = sprite;
        layer.raycastTarget = false;
        Center(layer.rectTransform, width, height, y);
        return layer;
    }

    private void BuildPanel()
    {
        if (banderaEquipoActivo) banderaEquipoActivo.gameObject.SetActive(false);
        frame.sprite = plate;
        frame.type = Image.Type.Simple;
        frame.preserveAspect = false;
        frame.color = Color.white;
        frame.raycastTarget = false;
        Center(frame.rectTransform, 900, 166, -14);
        teamFill = AddLayer("Team color", frame.transform, inset, 850, 136, 0);

        var label = teamName.targetText;
        Center(label.rectTransform, 720, 100, -20);
        label.margin = Vector4.zero;
        label.alignment = TextAlignmentOptions.Center;
        label.enableAutoSizing = true;
        label.fontSizeMin = 18;
        label.fontSizeMax = 60;
        label.enableWordWrapping = false;
        label.overflowMode = TextOverflowModes.Ellipsis;
        label.richText = false;
        label.color = new Color32(255, 245, 214, 255);
        label.raycastTarget = false;

        var tab = AddLayer("Turn heading", transform, plate, 355, 62, 68);
        var ivory = AddLayer("Ivory", tab.transform, inset, 335, 51, 0);
        ivory.color = new Color32(255, 232, 177, 255);
        var title = new GameObject("Title", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        title.transform.SetParent(tab.transform, false);
        Center(title.rectTransform, 280, 46, 0);
        title.font = label.font;
        title.fontSize = 27;
        title.fontStyle = FontStyles.Bold;
        title.alignment = TextAlignmentOptions.Center;
        title.color = new Color32(60, 34, 14, 255);
        title.raycastTarget = false;
        heading = title.gameObject.AddComponent<GenelarTextTranslader>();
        heading.targetText = title;
    }

    public void UpdateTeam(int currentTeam)
    {
        var data = RecursosPersistentes.instancia;
        if (!teamFill) BuildPanel();
        teamFill.color = data.coloresEquipos[currentTeam].myColor;
        teamName.LoadOptions(null, data.equiposTraspaso[currentTeam - 1].nombreEquipo);
        heading.LoadOptions(newTurnText, "NUEVO TURNO");
        gameObject.SetActive(true);
        StopAllCoroutines();
        transform.position = beginingPosition.position;
        if (gameObject.activeInHierarchy)
            myCoroutine = StartCoroutine(AnimationCoorrutine(myAnimationSteps()));
    }

    public void PlaySound( string soundName)
    {
        if (audioManager == null) audioManager = FindObjectOfType<AudioManager>().GetComponent<AudioManager>();
        if (audioManager != null) audioManager.Play(soundName);
    }

    void OnEnable()
    {
        transform.position = new Vector3(2000, 2000, 0);
    }

    public IEnumerator AnimationCoorrutine(AnimationStep[] steps)
    {
        foreach (AnimationStep s in steps)
        {
            Vector3 startingPosition = transform.position;
            Quaternion startingRotation = transform.rotation;
            if (s.haveSound)
            {
                if (s.canUseSpecialSound)
                {
                    PlaySound(s.sound);
                }
                else
                {
                    PlaySound(s.sound);
                }
            }
            float aLapsOfTime = 0;
            while (aLapsOfTime < s.duration)
            {
                transform.position = Vector3.Lerp(startingPosition, s.position, aLapsOfTime / s.duration);
                transform.rotation = Quaternion.Lerp(startingRotation, s.rotation, aLapsOfTime / s.duration);
                aLapsOfTime += Time.deltaTime;
                yield return null;
            }
            
        }
        this.gameObject.SetActive(false);
    }

    public IEnumerator DisplayCD()
    {
        yield return new WaitForSecondsRealtime(time);
        this.gameObject.SetActive(false);
    }

    public AnimationStep[] myAnimationSteps()
    {
        List<AnimationStep> asister = new List<AnimationStep>();
        AnimationStep step;

        step.position = beginingPosition.position;
        step.rotation = transform.rotation;
        step.sound = "";
        step.soundDelay = 0;
        step.haveSound = false;
        step.duration = 0.01f;
        step.canUseSpecialSound = false;
        step.kind = Soundkind.step;

        asister.Add(step);

        step.position = Vector3.Lerp(beginingPosition.position, endPosition.position, 0.55f);
        step.rotation = transform.rotation;
        step.sound = "";
        step.soundDelay = 0;
        step.haveSound = false;
        step.duration = .3f;
        step.canUseSpecialSound = false;
        step.kind = Soundkind.step;

        asister.Add(step);

        step.position = Vector3.Lerp(beginingPosition.position, endPosition.position, 0.50f);
        step.rotation = transform.rotation;
        step.sound = "";
        step.soundDelay = 0;
        step.haveSound = false;
        step.duration = .1f;
        step.canUseSpecialSound = false;
        step.kind = Soundkind.step;

        asister.Add(step);

        step.position = Vector3.Lerp(beginingPosition.position, endPosition.position, 0.50f);
        step.rotation = transform.rotation;
        step.sound = "";
        step.soundDelay = 0;
        step.haveSound = false;
        step.duration = .5f;
        step.canUseSpecialSound = false;
        step.kind = Soundkind.step;

        asister.Add(step);

        step.position = Vector3.Lerp(beginingPosition.position, endPosition.position, 0.50f);
        step.rotation = transform.rotation;
        step.sound = "SFX_SwapTurn";
        step.soundDelay = 0;
        step.haveSound = true;
        step.duration = .5f;
        step.canUseSpecialSound = false;
        step.kind = Soundkind.step;

        asister.Add(step);

        step.position = Vector3.Lerp(beginingPosition.position, endPosition.position, 0.45f);
        step.rotation = transform.rotation;
        step.sound = "";
        step.soundDelay = 0;
        step.haveSound = false;
        step.duration = .1f;
        step.canUseSpecialSound = false;
        step.kind = Soundkind.step;

        asister.Add(step);

        step.position = Vector3.Lerp(beginingPosition.position, endPosition.position, 1f);
        step.rotation = transform.rotation;
        step.sound = "";
        step.soundDelay = 0;
        step.haveSound = false;
        step.duration = .3f;
        step.canUseSpecialSound = false;
        step.kind = Soundkind.step;

        asister.Add(step);

        return asister.ToArray();
    }
}
