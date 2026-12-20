using UnityEngine;
using UnityEngine.UI;
public class PointHUD : MonoBehaviour
{
    [SerializeField] Text pointText;
    int points = 0;

    private void Awake()
    {
        UpdateHUD();
    }
    public int Points

    {
        get 
        {
            return points;
        }
        set
        {
            points = value;
            UpdateHUD();
        }
        
    }

    // Update is called once per frame
    private void UpdateHUD()
    {
        pointText.text = points.ToString();
    }
}
