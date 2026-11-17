using UnityEngine;

public class Ball : MonoBehaviour
{
    public bool Resolved { get; private set; }

    public bool TryResolve()
    {
        if (Resolved) return false;
        Resolved = true;
        return true;
    }
}