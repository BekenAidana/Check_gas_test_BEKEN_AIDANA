using UnityEngine;

public class MatchBox : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        Match match = other.GetComponent<Match>();
        if (match != null && !match.isLit)
        {
            match.Ignite();
        }
    }
}
