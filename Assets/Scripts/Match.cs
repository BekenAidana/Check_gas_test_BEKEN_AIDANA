using UnityEngine;

public class Match : MonoBehaviour
{
    public bool isLit = false;
    public ParticleSystem matchFlame;
    public AudioSource matchAudio;

    [Header("Shake detection")]
    public float shakeVelocityThreshold = 2f;
    public ChecklistManager checklist;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (isLit && rb != null)
        {
            float velocity = rb.linearVelocity.magnitude;
            if (velocity > shakeVelocityThreshold)
            {
                Extinguish();
            }
        }

        if (matchFlame != null)
        {
            if (isLit && !matchFlame.isPlaying)
                matchFlame.Play();
            else if (!isLit && matchFlame.isPlaying)
                matchFlame.Stop();
        }
    }

    public void Extinguish()
    {
        isLit = false;
        if (matchAudio != null && matchAudio.isPlaying)
            matchAudio.Stop();
    }

    public void Ignite()
    {
        if (isLit) return;

        isLit = true;
        if (matchAudio != null) matchAudio.Play();
        
        if (checklist != null)
            checklist.OnMatchLit();
    }

    void OnTriggerStay(Collider other)
    {
        if (!isLit) return;

        BurnerController burner = other.GetComponent<BurnerController>();
        if (burner != null) burner.TryIgnite();
    }
}
