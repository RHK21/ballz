using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PointCounter : MonoBehaviour
{
    [SerializeField] PointHUD pointHUD;
    [SerializeField] GoalPoints goal;
    private void Awake()
    {
        Update();
    }
    private void Update()
    {   
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            StartCoroutine(CountPoints());
        }
    }

    private IEnumerator CountPoints ()
    {
        while (true) 
        {
            pointHUD.Points += 1;
            yield return new WaitForSeconds(0.5f);
            if (goal.Arrived == true)
            {
                Destroy(this);
            }

        }
    }
}
