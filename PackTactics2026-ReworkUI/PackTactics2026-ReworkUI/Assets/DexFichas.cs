using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Fichines", menuName = "Dex/Fichas")]
public class DexFichas : ScriptableObject
{
    public List<TiposFichas> fichasDex;
}
