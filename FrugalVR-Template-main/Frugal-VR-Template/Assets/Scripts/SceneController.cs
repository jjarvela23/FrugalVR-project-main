
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class SceneController : MonoBehaviour
{

    [SerializeField] GameObject startMenu;
    [SerializeField] GameObject wolfAttackMenu;
    [SerializeField] GameObject gameOverMenu;
    [SerializeField] GameObject travelMenu;
    [SerializeField] GameObject interludeMenu;
    [SerializeField] GameObject caveMenu;
    [SerializeField] GameObject mathMenu;
    [SerializeField] GameObject endingMenu;
    [SerializeField] GameObject wolfspawner;
    [SerializeField] GameObject knight;
    [SerializeField] GameObject knightA;
    [SerializeField] GameObject witch;
    [SerializeField] GameObject forestBackground;
    [SerializeField] GameObject caveBackground;
    [SerializeField] Light light1;
    [SerializeField] Light light2;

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
            case "travel":
                Debug.Log("travel part");
                caveBackground.GetComponent<BackgroundMove>().Open();
                StartCoroutine(DoTravelScene());
                break;
            case "interlude":
                interludeMenu.SetActive(true);
                break;
            case "cave":
                Debug.Log("cave part");
                witch.GetComponent<Animator>().SetTrigger("Spawn");
                caveMenu.SetActive(true);
                break;
            case "cave2":
                mathMenu.SetActive(true);
                break;
            case "ending":
                Debug.Log("ending part");
                light1.enabled = false;
                light2.enabled = false;
                caveBackground.GetComponent<BackgroundMove>().Close();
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
        travelMenu.SetActive(true);
    }

    IEnumerator DoTravelScene()
    {
        float duration = 6f;
        float timer = 0f;

        knightA.transform.position += new Vector3(0, 4, 0);
        knight.GetComponent<Animator>().SetTrigger("Travel");

        while (timer < duration)
        {
            timer += Time.deltaTime;
            if (timer == 1f)
            {
                caveBackground.GetComponent<BackgroundMove>().Open();
            }
            yield return null;
        }

        interludeMenu.SetActive(true);
        
    }
}
