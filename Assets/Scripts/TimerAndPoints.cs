using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
public class TimerAndPoints : MonoBehaviour
{
    public int RecordedTime;
    public bool wasPressed = false;
    public TextMeshProUGUI txt;
    float elapsedTime;
    int centisecond;

    

    void Update()
    {
        if (wasPressed == true)
        {
         elapsedTime += Time.deltaTime;
       centisecond = Mathf.FloorToInt(elapsedTime * 100);
         txt.text = string.Format("{0:0#:00}", centisecond);

            centisecond = RecordedTime;
        }
       
       
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            wasPressed = true;
        }
    }

}
