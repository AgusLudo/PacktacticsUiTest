using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestMove : MonoBehaviour
{
    private Vector3 _ActualPos; // Esto para que guarde la posicion original

    [SerializeField] float speed; // Velocidad del movimiento, ir regulando
    
    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Confined;  // Esto es para que no se vaya el mouse
    }
    void Start()
    {
        _ActualPos = transform.position;

    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.E))
        {
            StopCoroutine(GoBack());

            StartCoroutine(GoUP());
            
        }
        
        
        if (Input.GetKeyDown(KeyCode.Y))
        {
            StopCoroutine(GoUP());
            StartCoroutine(GoBack());
        }
    }

    IEnumerator GoUP()
    {
        _ActualPos = transform.position;
        float finalPos = transform.position.y + 5f;
        
        while(transform.position.y < 5f) // Ese 5 se puede cambiar por un float publico.
        {
            Vector3 destination = Vector3.MoveTowards(transform.position, new Vector3(0, 5f,0), speed * Time.deltaTime); 
            transform.position = destination;
            yield return null;
        }

    }
    public IEnumerator GoBack()
    {

        while(transform.position.y >= _ActualPos.y)
        {
            Vector3 destination = Vector3.MoveTowards(transform.position, new Vector3(0, _ActualPos.y,0), speed * Time.deltaTime);
            transform.position = destination;
            yield return null;
        }
    } 

    /*
        Esto nos lo habia dicho el profesor pero no lo puso:
        Si podes (principalmente cuando busca los caminos para moverse pero si se puede para otras habilidades mejor) cuando vas a activar 
        diversos gameobject de DsplayPosiblesLugares, usar un IEnumerator y ponerle un yield return new waitforseconds(x) cuando vaya a activar el gameobject,
        asi se vera mejor en vez de que aparezcan todos de uno 
    */
}

