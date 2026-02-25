using TMPro;
using UnityEngine;

public class WaterBlock : MonoBehaviour
{
    public TextMeshProUGUI gameOverText;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameOverText.gameObject.SetActive(true);
            Destroy(other.gameObject);
        }
    }
}
