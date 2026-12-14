using UnityEngine;

public class GrandExit : MonoBehaviour
{
    public float shootout = 3f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    private void OnTriggerExit(Collider collision)
    {
        if (collision.gameObject.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.AddForce(Vector3.up * shootout, ForceMode.Impulse);
        }
    }

}
