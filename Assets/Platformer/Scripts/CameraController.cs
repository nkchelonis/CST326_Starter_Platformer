using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject player;

    private Vector3 _offset;
    private Vector3 _originalPos;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (player != null)
        {
            _offset = transform.position -  player.transform.position;
            _originalPos = transform.position;
        }
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (player != null)
        {
            float deltaX = player.transform.position.x;
            Vector3 newPosition = new Vector3(deltaX + _offset.x, _originalPos.y, _originalPos.z);
            newPosition.x = Mathf.Clamp(newPosition.x, 21, 208);
            transform.position = newPosition;
        }
        
    }
}
