using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class QuestionBlockController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Question Block Hit");
    }
}
