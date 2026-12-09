using UnityEngine;

public class MathSolver : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] int answer;
    [SerializeField] GameObject nextProblem;
    [SerializeField] GameObject controller;

    public void Solve(int guess)
    {
        if (guess == answer)
        {
            gameObject.SetActive(false);
            nextProblem.SetActive(true);
        }
        else
        {
            //game over
            controller.GetComponent<SceneController>().NextPart("gameover");
        }
    }
}
