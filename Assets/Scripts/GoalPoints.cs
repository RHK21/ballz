using System;
using Unity.VisualScripting;
using UnityEngine;

public class GoalPoints : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.gameObject.GetComponent<Pulse>(). enabled = false;
            collision.gameObject.GetComponent<Rigidbody>().constraints =
                RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            Debug.Log("You've Reached The Bottom!");
        }
    }



    // Update is called once per frame
    void Update()
    {
        
    }
}
