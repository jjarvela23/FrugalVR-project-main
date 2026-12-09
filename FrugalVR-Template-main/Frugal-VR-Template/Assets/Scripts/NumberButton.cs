using UnityEngine;

public class NumberButton : Interactive
{

    [SerializeField] int number;
    [SerializeField] GameObject problem;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public new void Interact()
    {
        problem.GetComponent<MathSolver>().Solve(number);
    }
}
