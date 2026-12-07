using UnityEngine;

public class BackgroundMove : MonoBehaviour
{

    private Animator bgAnimator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bgAnimator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Open()
    {
        Debug.Log("open");
        bgAnimator.SetTrigger("Open");
    }

    public void Close()
    {
        Debug.Log("close");
        bgAnimator.SetTrigger("Close");
    }
}
