using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMovementTest : MonoBehaviour
{

    public float speed;
    private float _smoothTime = 0.15f;

    public float boarderThickness; // Borde de la pantalla

    // Limite para el mapa
    public Vector2 BoardLimits;

    private Vector3 _pos;
    private Vector3 _velocity = Vector3.zero;

    void Start()
    {
        _pos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        _pos = GetMouseInput(_pos);

    }

    // Esto para que la camara tenga algo de smouth
    private void LateUpdate()
    {
        transform.position = Vector3.SmoothDamp(transform.position, _pos, ref _velocity, _smoothTime);
    }

    // Aca devuelve la pos
    Vector3 GetMouseInput(Vector3 pos)
    {
        if(Input.mousePosition.y >= Screen.height - boarderThickness)
        {
            pos.z += speed * Time.deltaTime;
        }
        if(Input.mousePosition.y <= boarderThickness)
        {
            pos.z -= speed * Time.deltaTime;
        }
        if(Input.mousePosition.x >= Screen.width - boarderThickness)
        {
            pos.x += speed * Time.deltaTime;
        }
        if(Input.mousePosition.x <= boarderThickness)
        {
            pos.x -= speed * Time.deltaTime;
        }

        return pos;
    }
}
