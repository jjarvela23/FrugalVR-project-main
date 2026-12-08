using UnityEngine;

public class Menuinteraction : Interactive
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] GameObject background;
    [SerializeField] GameObject controller;
    public string nextPart;

    public new void Interact()
    {
        controller.GetComponent<SceneController>().NextPart(nextPart);
        gameObject.SetActive(false);
        
    }
}
