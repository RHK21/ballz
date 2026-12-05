using UnityEngine;
using UnityEngine.InputSystem;

public class Pulse : MonoBehaviour
{
    private Rigidbody rb;
    public bool hasPressed = false;
public float cannonforce = 10f;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            rb.AddForce(Vector3.up * cannonforce, ForceMode.Impulse);
            rb.useGravity = true;
        }
    }
    }

