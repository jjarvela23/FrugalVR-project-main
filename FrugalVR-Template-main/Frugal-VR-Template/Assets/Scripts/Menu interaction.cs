using UnityEngine;

public class Menuinteraction : Interactive
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] GameObject background;
    [SerializeField] GameObject controller;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public new void Interact()
    {
        controller.GetComponent<SceneController>().NextPart("intro");
        gameObject.SetActive(false);
        
    }
}
