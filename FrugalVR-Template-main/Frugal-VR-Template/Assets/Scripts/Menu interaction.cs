using UnityEngine;

public class Menuinteraction : Interactive
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] Light light1;
    [SerializeField] Light light2;
    [SerializeField] GameObject background;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public new void Interact()
    {
        light1.enabled = true;
        light2.enabled = true;
        background.GetComponent<BackgroundMove>().Open();
        gameObject.SetActive(false);
    }
}
