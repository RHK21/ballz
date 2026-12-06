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
    public float cannonforce = 10f;
    private Transform tr;
    void Start()
    {
        
        tr = arrow.GetComponent<Transform>();
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
       
    }

    // Update is called once per frame
    void Update()
    {
        if (hasPressed == false)
        {
            tr.position = new Vector3(cannonAngleSides, cannonAngleUp, cannonforce / 5);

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
            if (Keyboard.current.dKey.wasPressedThisFrame)
            {
                cannonAngleSides = cannonAngleSides + 0.2f;
                Debug.Log(cannonAngleSides);
               
            }
            if (Keyboard.current.aKey.wasPressedThisFrame)
            {
                cannonAngleSides = cannonAngleSides - 0.2f;
                Debug.Log(cannonAngleSides);
            }
            if (Keyboard.current.wKey.wasPressedThisFrame)
            {
                cannonAngleUp = cannonAngleUp + 0.2f;
                Debug.Log(cannonAngleUp);

            }
            if (Keyboard.current.sKey.wasPressedThisFrame)
            {
                cannonAngleUp = cannonAngleUp - 0.2f;
                Debug.Log(cannonAngleUp);

            }
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                rb.AddForce(new Vector3(cannonAngleSides, cannonAngleUp, 0f) * cannonforce, ForceMode.Impulse);
                rb.useGravity = true;
                hasPressed = true;
                Debug.Log(hasPressed);
            }
        }
        else
        {
            if (Keyboard.current.wKey.isPressed)
            {
                transform.Translate(Vector3.forward * Time.deltaTime * avirodinami);

            }
            if (Keyboard.current.dKey.isPressed)
            {
                transform.Translate(Vector3.right * Time.deltaTime * avirodinami);

            }
            if (Keyboard.current.aKey.isPressed)
            {
                transform.Translate(Vector3.left * Time.deltaTime * avirodinami);

            }
            if (Keyboard.current.sKey.isPressed)
            {
                transform.Translate(Vector3.back * Time.deltaTime * avirodinami);

            }
        }
    }
    }

