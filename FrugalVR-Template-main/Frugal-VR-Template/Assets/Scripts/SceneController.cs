
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class SceneController : MonoBehaviour
{

    [SerializeField] GameObject startMenu;
    [SerializeField] GameObject wolfAttackMenu;
    [SerializeField] GameObject gameOverMenu;
    [SerializeField] GameObject wolfspawner;
    [SerializeField] GameObject knight;
    [SerializeField] GameObject forestBackground;
    [SerializeField] GameObject caveBackground;
    [SerializeField] Light light1;
    [SerializeField] Light light2;

    private bool taskRunning = false;

    private GameObject[] wolves;
    void Start()
    {
        
    }

    // start the game
    public void Begin()
    {
        startMenu.SetActive(false);
    }

    public void NextPart(string part)
    {
        switch(part)
        {
            case "intro":
                Debug.Log("intro part");
                light1.enabled = true;
                light2.enabled = true;
                knight.GetComponent<Animator>().SetTrigger("Spawn");
                wolfAttackMenu.SetActive(true);
                break;
            // spawn trees, show a tutorial menu, after player presses ok spawn wolves for 25 seconds.
            case "forest":
                Debug.Log("forest part");
                forestBackground.GetComponent<BackgroundMove>().Open();
                StartCoroutine(DoForestScene());
                break;
            case "intermediate1":
                break;
            
            case "cave":
                Debug.Log("cave part");
                caveBackground.GetComponent<BackgroundMove>().Open();
                StartCoroutine(DoCaveScene());
                break;
            case "castle":
                Debug.Log("castle part");
                break;
            case "ending":
                Debug.Log("ending part");
                break;
            case "gameover":
                Debug.Log("game over");
                gameOverMenu.SetActive(true);
                break;
            default:
                Debug.Log("Invalid case");
                break;
        }
    }

    IEnumerator DoForestScene()
    {
        Debug.Log("forest started");

        float duration = 35f;
        float timer = 0f;

        wolfspawner.SetActive(true);

        while (timer < duration)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        Debug.Log("No more wolves");
        wolfspawner.SetActive(false);
        
        if (wolves == null)
        {
            wolves = GameObject.FindGameObjectsWithTag("Wolf");
        }
        foreach (GameObject wolf in wolves)
        {
            Destroy(wolf);
        }
        // congratulate, spawn menu
        forestBackground.GetComponent<BackgroundMove>().Close();
    }

    IEnumerator DoCaveScene()
    {   
        //spawn dialogue box
        yield return null;
    }
}
