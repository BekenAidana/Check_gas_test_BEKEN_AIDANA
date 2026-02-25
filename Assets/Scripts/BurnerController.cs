using UnityEngine;

public enum BurnerMalfunction
{
    None,         
    GasLeak,   
}

public class BurnerController : MonoBehaviour
{
    [Range(0f, 1f)] public float gasLevel;
    public bool isLit;

    [Header("Links")]
    public ParticleSystem flame;
    public AudioSource flameAudio;
    public AudioSource errorAudio;

    [Header("Settings")]
    public float ignitionThreshold = 0.1f;

    [Header("Malfunction")]
    public BurnerMalfunction malfunction = BurnerMalfunction.None;
    public GameObject gasLeakZone;
    public ChecklistManager checklist;

    UnityEngine.Vector3 initialFlameScale;
    private bool wasLit = false;
    private GasLeakZone zone;

    void Start()
    {
        if (flame != null)
            initialFlameScale = flame.transform.localScale;
        
        if (gasLeakZone != null)
        {
            zone = gasLeakZone.GetComponent<GasLeakZone>();
            if (zone != null)
                zone.burner = this;
        }
    }

    void Update()
    {
        if (gasLevel <= 0.01f)
            isLit = false;

        if (isLit && !wasLit && checklist != null)
            checklist.OnBurnerLit(this);

        wasLit = isLit;

        UpdateFlame();
        UpdateLeakZone();
    }

    void UpdateLeakZone()
    {
        if (gasLeakZone != null)
        {
            bool hasLeak = (malfunction == BurnerMalfunction.GasLeak) && gasLevel > 0.01f;
            if (zone != null)
                zone.SetLeaking(hasLeak);
            else
                gasLeakZone.SetActive(hasLeak);
        }
    }

    public void SetGasLevel(float v)
    {
        gasLevel = Mathf.Clamp01(v);
    }

    public void TryIgnite()
    {
        if (malfunction == BurnerMalfunction.None && gasLevel > ignitionThreshold)
            isLit = true;
    }

    void UpdateFlame()
    {
        if (flame == null) return;

        if (malfunction == BurnerMalfunction.GasLeak)
        {
            if (flame.isPlaying) flame.Stop();
            if (flameAudio != null && flameAudio.isPlaying) flameAudio.Stop();
            return;
        }
    
        bool shouldPlay = isLit && gasLevel > 0.01f;

        if (shouldPlay)
        {
            if (!flame.isPlaying)
                flame.Play();

            if (flameAudio != null && !flameAudio.isPlaying)
            {
                flameAudio.volume = Mathf.Lerp(0.1f, 0.6f, gasLevel);
                flameAudio.Play();
            }

            flame.transform.localScale = initialFlameScale * Mathf.Lerp(0.75f, 1.2f, gasLevel);

            if (flameAudio != null)
            {
                flameAudio.volume = Mathf.Lerp(0.1f, 0.6f, gasLevel);
                flameAudio.pitch = Mathf.Lerp(0.9f, 1.1f, gasLevel);
            }
        }
        else
        {
            if (flame.isPlaying) flame.Stop();
            if (flameAudio != null && flameAudio.isPlaying) flameAudio.Stop();
            if (errorAudio != null && errorAudio.isPlaying) errorAudio.Stop();
        }
    }

    public void PlayError()
    {
        if (errorAudio != null && malfunction == BurnerMalfunction.GasLeak && gasLevel > 0.01f)
            errorAudio.Play();
    }
}