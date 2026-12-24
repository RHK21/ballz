using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class Pulse : MonoBehaviour
{
    public GameObject arrow;
    public float avirodinami = 1f;
    public float cannonAngleUp = 3;
    public float cannonAngleSides;
    private Rigidbody rb;
    private bool hasPressed = false;
    public bool HasLaunched => hasPressed;
    public float cannonforce = 3f;
    private Transform tr;
    public float arrowRotation = 1f;
    public float arrowMovement = 1f;

    void Start()
    {
        tr = arrow.GetComponent<Transform>();
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (hasPressed == false)
        {

            
            if (Keyboard.current.dKey.isPressed)
            {

                tr.transform.Translate(arrowMovement * Vector3.right);
                cannonAngleSides = cannonAngleSides + arrowMovement;
                Debug.Log(cannonAngleSides);

            }
            if (Keyboard.current.aKey.isPressed)
            {

                tr.transform.Translate(arrowMovement * Vector3.left);
                cannonAngleSides = cannonAngleSides - arrowMovement;
                Debug.Log(cannonAngleSides);
            }
            if (Keyboard.current.wKey.isPressed)
            {
                tr.transform.Translate(arrowMovement * Vector3.up);
                cannonAngleUp = cannonAngleUp + arrowMovement;
                Debug.Log(cannonAngleUp);

            }
            if (Keyboard.current.sKey.isPressed)
            {
                tr.transform.Translate(arrowMovement * Vector3.down);
                cannonAngleUp = cannonAngleUp - arrowMovement;
                Debug.Log(cannonAngleUp);

            }

        }
    }
    void Update()
    {
        if (hasPressed == false)
        {
            if (cannonforce < 0f)
            {
                cannonforce = 0f;
            }
                if (cannonforce > 14f)
            {
                cannonforce = 15f;
            }
            if (Keyboard.current.rKey.wasPressedThisFrame)
            {

                cannonforce = cannonforce + 1f;
                Debug.Log(cannonforce);

            }
            if (Keyboard.current.fKey.wasPressedThisFrame)
            {

                cannonforce = cannonforce - 1f;
                Debug.Log(cannonforce);

            }
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                rb.AddForce(new Vector3(cannonAngleSides, cannonAngleUp, 0f) * cannonforce, ForceMode.Impulse);
                rb.useGravity = true;
                hasPressed = true;
                Destroy(obj: arrow);
                Debug.Log(hasPressed);
            }
        }

        else
        {
            if (Keyboard.current.wKey.isPressed)
            {
                transform.position = transform.position + Vector3.forward * Time.deltaTime * avirodinami;

            }
            if (Keyboard.current.dKey.isPressed)
            {
                transform.position = transform.position + Vector3.right * Time.deltaTime * avirodinami;

            }
            if (Keyboard.current.aKey.isPressed)
            {
                transform.position = transform.position + Vector3.left * Time.deltaTime * avirodinami;

            }
            if (Keyboard.current.sKey.isPressed)
            {
                transform.position = transform.position + Vector3.back * Time.deltaTime * avirodinami;

            }

        }
        

        }

    }


