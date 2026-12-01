using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Controls", menuName = "ScriptableObject/Controls")]
public class ImputManager : ScriptableObject
{
    public KeyCode moverCamaraAdelante;
    public KeyCode moverCamaraAtras;
    public KeyCode moverCamaraIzquierda;
    public KeyCode moverCamaraDerecha;
    public KeyCode pauseKey;
    public KeyCode lowestUnit;
    public KeyCode displayStats;
    public KeyCode market;
    public KeyCode[] skillsButons;
    public KeyCode pasarTurno;
}
