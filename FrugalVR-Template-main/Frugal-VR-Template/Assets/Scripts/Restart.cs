using UnityEngine;
using UnityEngine.SceneManagement;

public class Restart : Interactive
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public new void Interact()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
