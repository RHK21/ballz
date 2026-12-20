using System.Collections;
using UnityEngine;

public class Boing : MonoBehaviour
{
    Rigidbody rb;
    public AudioClip Ground;
    public AudioClip Smallbounce;
    public AudioClip Glass;
    public AudioClip Bouncy_Matirial;
    private bool Bouncable = false;
    private bool Fastfall = false;
    public float MaxSpeedForBounce_sound = 5f;
    public float MaxSpeedForFallingBall_sound = -5f;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        Vector3 vel = rb.linearVelocity;
        float currentSpeed = rb.linearVelocity.magnitude;
        if (vel.y < MaxSpeedForFallingBall_sound)
        {
            Fastfall = true;
        }
        else
        {
            Fastfall = false;
        }
            if (currentSpeed > MaxSpeedForBounce_sound)
        {
            Bouncable = true;
        }
        else
        {
            Bouncable = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        {

            if (collision.gameObject.tag == "Bouncy_Matirial")
                {
                    AudioManager.instance.PlaySFX(Bouncy_Matirial);

                }
            if (Bouncable == true && collision.gameObject.tag == "Glass")
              {
                    AudioManager.instance.PlaySFX(Glass);
                }
            if (Fastfall == true && collision.gameObject.tag == "Ground")
            {
                AudioManager.instance.PlaySFX(Ground);

            }
            else if (collision.gameObject.tag == "Ground")
            {
                AudioManager.instance.PlaySFX(Smallbounce);
            }
        }
}
    }



