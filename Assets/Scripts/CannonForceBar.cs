using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CannonForceBar : MonoBehaviour
{
    public GameObject RubberBall;
    private Pulse pulse; 
    private Slider slider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pulse = RubberBall.GetComponent<Pulse>();
        slider = GetComponent<Slider>();
    }

    // Update is called once per frame
    void Update()
    {
        slider.value = pulse.cannonforce;
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Destroy(gameObject);
        }
    }
}
