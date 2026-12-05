using UnityEngine;
using UnityEngine.InputSystem;
public class BallzMovement : MonoBehaviour
{
    public float avirodinami = 1f;
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.wKey.isPressed)
        {
            transform.Translate(Vector3.forward * Time.deltaTime * avirodinami);
            
        }
        if(Keyboard.current.dKey.isPressed)
        {
            transform.Translate(Vector3.right * Time.deltaTime * avirodinami);
            
        }
        if(Keyboard.current.aKey.isPressed)
        {
            transform.Translate(Vector3.left * Time.deltaTime * avirodinami);
            
        }
        if(Keyboard.current.sKey.isPressed)
        {
            transform.Translate(Vector3.back * Time.deltaTime * avirodinami);
            
        }
    }
}
