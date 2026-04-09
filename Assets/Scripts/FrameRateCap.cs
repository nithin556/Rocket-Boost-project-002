using UnityEngine;

public class FrameRateCap : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Application.targetFrameRate = 70;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
