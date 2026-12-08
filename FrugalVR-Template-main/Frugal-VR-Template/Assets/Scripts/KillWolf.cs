using UnityEngine;

public class KillWolf : Interactive
{
    public new void Interact()
    {
        Destroy(gameObject);
    }
}
