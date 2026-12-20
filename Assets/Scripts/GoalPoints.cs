using System;
using Unity.VisualScripting;
using UnityEngine;

public class GoalPoints : MonoBehaviour
{
    public bool Arrived = false;
    public GameObject mainUi;
    public TimerAndPoints timerPoints;
    void Start()
    {
        TimerAndPoints timerPoints = mainUi.GetComponent<TimerAndPoints>();
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.gameObject.GetComponent<Pulse>(). enabled = false;
            collision.gameObject.GetComponent<Rigidbody>().constraints =
                RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            Debug.Log("You've Reached The Bottom!");
            Arrived = true;
            timerPoints.wasPressed = false;
            
           
        }
        
    }



    // Update is called once per frame
    void Update()
    {
        
    }
}
