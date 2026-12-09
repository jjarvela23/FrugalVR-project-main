using UnityEngine;

public class WolfFail : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private GameObject controller;

    private void Start()
    {
        controller = GameObject.FindGameObjectWithTag("SceneController");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Knight"))
        {
            controller.GetComponent<SceneController>().NextPart("gameover");
        }
        
    }
}
