using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class VictoryCambas : MonoBehaviour
{
    public NewTeamDisplay winerTeamSurvivors;
    public Image banderaEquipoActivo;
    public TextMeshProUGUI teamName;
    public Canvas gameCambas;

    public void UpdateWiner(int winerTeam)
    {
        this.gameObject.SetActive(true);
        if (gameCambas != null) gameCambas.gameObject.SetActive(false);
        if (winerTeamSurvivors != null) winerTeamSurvivors.Work(RecursosPersistentes.instancia.diccionarioEquipos[winerTeam].unidades.Where(unit => unit != null).ToArray());
        if (banderaEquipoActivo != null) banderaEquipoActivo.sprite = RecursosPersistentes.instancia.coloresEquipos[winerTeam].bandera;
        if(teamName != null) teamName.text = $"El equipo {RecursosPersistentes.instancia.diccionarioEquipos[winerTeam].nombreEquipo} ha ganado";
    }

    public void ReturnToMenue()
    {
        RecursosPersistentes.instancia.scenManager.ChangeScene("ScenaMenuEntrada");
    }
}
