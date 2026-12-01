using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class CamaraControlObject : MonoBehaviour
{

    public ImputManager myControls;
    public float moveSpeed = 5f;
    public Transform limitePosicionA;
    public Transform limitePosicionB;
    public Transform minXRotation; // L�mite m�nimo en grados
    public Transform maxXRotation;  // L�mite m�ximo en grados
    public Vector2 distanciasCamara;
    public float rotationSpeed = 5.0f;
    public GameObject objetoRotante;
    public GameObject camara;
    public GameObject asister;
    public float zoomSpeed = 5.0f;
    public float upDawnSpeed = 0.01f;
    public TileManager manage;
    public float multiplicadorDesplazamiento = 2;
    public TemporalPause pause;
    public Coroutine moving;
    public float movingAnimationSpeed = 1;

    public bool inverRotaion;
    public bool invertInclination;
    public bool invertMove;

    public float minDistance = 8;

    // Start is called before the first frame update
    public void Start()
    {
        if(true /*SceneManager.GetActiveScene().name != "Tutorial"*/)
        {
            if (!pause) { pause = FindObjectOfType<TemporalPause>(); }
            myControls = RecursosPersistentes.instancia.Controls;
            Vector2Int asistir = new Vector2Int(manage.generadorRandom.gridSize.x - 1, manage.generadorRandom.gridSize.y - 1);
            Vector3Int index = UtilytiClass.offSetToCube(asistir);
            limitePosicionA = manage.tiles[index].transform;
            asistir = new Vector2Int(0, 0);
            index = UtilytiClass.offSetToCube(asistir);
            limitePosicionB = manage.tiles[index].transform;

            transform.position = new Vector3(
                (limitePosicionA.position.x - limitePosicionB.position.x) / 2 + limitePosicionB.position.x,
                (limitePosicionA.position.y - limitePosicionB.position.y) / 2 + limitePosicionB.position.y,
                (limitePosicionA.position.z - limitePosicionB.position.z) / 2 + limitePosicionB.position.z
                );

            manage.solution();
        }
            
    }

    // Update is called once per frame
    void Update()
    {
        float horizontalInput = 0;
        float verticalInput = 0;

        if (pause) if (Input.GetKeyDown(myControls.pauseKey))pause.pausaCall();

        if (Input.GetMouseButton(2))
        {
            
            horizontalInput = Input.GetAxis("Mouse X");
            verticalInput = Input.GetAxis("Mouse Y");
        }
        if (invertMove)
        {
            horizontalInput = (-horizontalInput);
            verticalInput = (-verticalInput);
        }

        if (Input.GetKey(myControls.moverCamaraAdelante))
        {
            verticalInput = 1;
        }
        if (Input.GetKey(myControls.moverCamaraAtras))
        {
            verticalInput = -1;
        }
        if (Input.GetKey(myControls.moverCamaraDerecha))
        {
            horizontalInput = 1;
        }
        if (Input.GetKey(myControls.moverCamaraIzquierda))
        {
            horizontalInput = -1;
        }
        if (Input.GetMouseButton(1))
        {
            float mouseX = Input.GetAxis("Mouse X");
            if (inverRotaion) mouseX = (-mouseX);
            float mouseY = Input.GetAxis("Mouse Y");
            if (invertInclination) mouseY = (-mouseY);


            Vector3 rotationAmount = new Vector3(0, mouseX, 0) * rotationSpeed;
            transform.Rotate(rotationAmount);

            rotationAmount = new Vector3(mouseY, 0, 0) * rotationSpeed;

            asister.transform.rotation = objetoRotante.transform.rotation;
            asister.transform.Rotate(rotationAmount);
            if (asister.transform.localRotation.x > maxXRotation.localRotation.x)
            {
                objetoRotante.transform.localRotation = maxXRotation.localRotation;
            }
            else if (asister.transform.localRotation.x < minXRotation.localRotation.x)
            {
                objetoRotante.transform.localRotation = minXRotation.localRotation;
            }
            else
            {
                objetoRotante.transform.Rotate(rotationAmount);
            }
            
            

        }

        Vector3 moveDirection = new Vector3(horizontalInput, 0f, verticalInput);

        if (moveDirection != new Vector3(0, 0, 0))
        {
            StopAllCoroutines();
        }

        Vector3 localMoveDirection = transform.TransformDirection(moveDirection);

        Vector3 moveAmount = new Vector3(0,0,0);

        if (Input.GetMouseButton(2))
        {
            moveAmount = localMoveDirection.normalized * moveSpeed * Time.deltaTime * multiplicadorDesplazamiento;
        }
        else
        {
            moveAmount = localMoveDirection.normalized * moveSpeed * Time.deltaTime;
        }

            

        Vector3 imAsisting = transform.localPosition += moveAmount;

        if(imAsisting.x > limitePosicionA.position.x)
        {
            imAsisting = new Vector3(limitePosicionA.position.x, imAsisting.y, imAsisting.z);
        }
        if (imAsisting.x < limitePosicionB.position.x)
        {
            imAsisting = new Vector3(limitePosicionB.position.x, imAsisting.y, imAsisting.z);
        }
        if (imAsisting.z < limitePosicionA.position.z)
        {
            imAsisting = new Vector3(imAsisting.x, imAsisting.y, limitePosicionA.position.z);
        }
        if (imAsisting.z > limitePosicionB.position.z)
        {
            imAsisting = new Vector3(imAsisting.x, imAsisting.y, limitePosicionB.position.z);
        }

        transform.localPosition = imAsisting;

        
        float scrollValue = Input.GetAxis("Mouse ScrollWheel");

        float startYPosition = camara.transform.localPosition.y;

        // Calcular el nuevo valor de posici�n local en Y
        float newYPosition = startYPosition + scrollValue * -zoomSpeed;

        newYPosition = Mathf.Clamp(newYPosition, distanciasCamara.x, distanciasCamara.y);

        // Aplicar la nueva posici�n local al objeto
        Vector3 newPosition = camara.transform.localPosition;
        newPosition.y = newYPosition;
        camara.transform.localPosition = newPosition;
    }

    public void AnimationForChangeTurn(Vector3 targetPosition)
    {
        StopAllCoroutines();
        StartCoroutine(animatedMove(targetPosition, movingAnimationSpeed));
    }

    public IEnumerator animatedMove(Vector3 targetPosition, float time)
    {
        float asistentCalcle= (float)Math.Sqrt((targetPosition.x - transform.position.x) * (targetPosition.x - transform.position.x)
        +(targetPosition.z - transform.position.z) * (targetPosition.z - transform.position.z));
        if(asistentCalcle < minDistance){
            time = (asistentCalcle/ minDistance) * time;

        }


        float current = 0;
        Vector3 startingPosition = transform.position;
        Vector3 targetPlace = new Vector3(targetPosition.x, transform.position.y, targetPosition.z);
        while (current <= time)
        {
            transform.position = Vector3.Lerp(startingPosition, targetPlace, current / time);
            current += Time.deltaTime;
            yield return null;
        }
    }
}
