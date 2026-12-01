using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TemporalShowMoney : MonoBehaviour
{
    public TextMeshProUGUI money;
    public TextMeshProUGUI stars;

    public void Start()
    {
        money.text = $"{RecursosPersistentes.instancia.playerGeneralResourses.ReturnMoney()}";
        stars.text = $"{RecursosPersistentes.instancia.playerGeneralResourses.ReturnAllStars()}";
    }


}
