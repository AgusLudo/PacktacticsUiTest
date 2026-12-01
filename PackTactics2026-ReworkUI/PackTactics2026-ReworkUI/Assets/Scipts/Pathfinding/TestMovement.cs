using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestMovement : MonoBehaviour
{
    // Esto es de testeo.
    public HexTyle InitialHextile; // Esto seria la posicion inicial.
    public HexTyle FinalHextile; // Esto seria el lugar a donde ir.

    public float TemporalSpeed;

    List<HexTyle> _pathToFollow = new List<HexTyle>();
    Pathfinding _pf = new Pathfinding();


    // Varios detalles

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) // Esto es para testear
        {
            GetPosition();
        }

        if (_pathToFollow.Count > 0)
            FollowPath();   
    }

    public void GetPosition()
    {
        if (InitialHextile) transform.position = InitialHextile.transform.position + Vector3.up * 0.5f; // Esto es para que emp
              _pathToFollow = GetPath(InitialHextile, FinalHextile);
    }


    public List<HexTyle> GetPath(HexTyle Begin, HexTyle End) // Con esto consigue todo el camino. Requiere del hextyle que este el player y otro hextyle que seria hacia donde quiere ir..
    {
        List<HexTyle> path = new List<HexTyle>();

        path = _pf.StartAStar(Begin, End);
        return path;

    }

    
    void FollowPath() // Sigue el camino
    {
        Vector3 pos = _pathToFollow[0].transform.position;
        Vector3 dir = pos - transform.position;
        dir += Vector3.up * 1.5f;
        transform.forward = dir;

        transform.position += transform.forward * TemporalSpeed * Time.deltaTime;

        if (dir.magnitude < 0.1f)
            _pathToFollow.RemoveAt(0);
    }
}
