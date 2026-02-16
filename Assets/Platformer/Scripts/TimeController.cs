using TMPro;
using UnityEngine;

public class TimeController : MonoBehaviour
{
    
    public TextMeshProUGUI timeText;
    
    private float currentTime = 500f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        currentTime -= Time.deltaTime;
        timeText.text = "TIME\n" + ((int)currentTime).ToString("000");
    }
}
