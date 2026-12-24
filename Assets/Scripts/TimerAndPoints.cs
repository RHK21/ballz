using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class TimerAndPoints : MonoBehaviour
{
    public bool wasPressed = false;
    [SerializeField] TextMeshProUGUI txt;
    float elapsedTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // Update is called once per frame
    void Update()
    {
        if (wasPressed == true)
        {
         elapsedTime += Time.deltaTime;
        int centisecond = Mathf.FloorToInt(elapsedTime * 100);
         txt.text = string.Format("{0:0#:00}", centisecond);
        }
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            wasPressed = true;
        }
    }
}
