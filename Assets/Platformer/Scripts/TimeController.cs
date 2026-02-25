using TMPro;
using UnityEngine;

public class TimeController : MonoBehaviour
{
    
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI gameOverText;
    
    //time allowed to complete a level
    private float currentTime = 100f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameOverText.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if ((int)currentTime == 0)
        {
            gameOverText.gameObject.SetActive(true);
        }
        else
        {
            if (!gameOverText.gameObject.activeSelf)
            {
                currentTime -= Time.deltaTime; 
                timeText.text = "TIME\n" + ((int)currentTime).ToString("000");
            }
            
        }
    }
}
