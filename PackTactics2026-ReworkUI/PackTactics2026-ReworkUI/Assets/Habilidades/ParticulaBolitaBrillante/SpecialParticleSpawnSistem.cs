using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialParticleSpawnSistem : MonoBehaviour
{
    Transform _origen;
    Transform _destino;
    public float duracion;
    
    // Start is called before the first frame update
    public void Seteado(Transform origen, Transform destino)
    {
        _origen = origen;
        _destino = destino;
        StartCoroutine(MoveToTargetUpDown(duracion));
    }

    public IEnumerator MoveToTargetUpDown(float duration)
    {
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            if (_origen != null && _destino != null)
            transform.position = Vector3.Lerp(_origen.position, _destino.position, (elapsedTime / duration));
            elapsedTime += Time.deltaTime;
            yield return null; // Pausa hasta el siguiente frame.
        }

        while (true)
        {
            if (_origen != null && _destino != null)
            {
                transform.position = Vector3.Lerp(_origen.position, _destino.position, (elapsedTime / duration));
            }
            else
            {
                Destroy(this.gameObject);
            }
                
            yield return null;
        }

        // Asegura que el objeto llegue exactamente a la posición objetivo.
        //transform.position = _destino.position;

        // Puedes realizar acciones adicionales después de que el objeto llegue al destino.
        Debug.Log("El objeto ha llegado a la posición objetivo.");
    }
}
