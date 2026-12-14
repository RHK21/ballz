using UnityEngine;

public class Portals : MonoBehaviour
{
    private Transform exitTrans;
    public GameObject Exit;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        exitTrans =Exit.GetComponent<Transform>();
    }
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.gameObject.transform.position = exitTrans.transform.position;
            Debug.Log("ball entered!");
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
