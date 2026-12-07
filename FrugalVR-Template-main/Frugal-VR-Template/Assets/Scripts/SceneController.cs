using Unity.Android.Gradle.Manifest;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] Canvas menu;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // start the game
    public void Begin()
    {
        menu.enabled = false;
    }

    public void NextPart(string part)
    {
        switch(part)
        {
            case "forest":
                Debug.Log("forest part");
                break;
            case "cave":
                Debug.Log("cave part");
                break;
            case "castle":
                Debug.Log("castle part");
                break;
            default:
                Debug.Log("Invalid case");
                break;
        }
    }
}
