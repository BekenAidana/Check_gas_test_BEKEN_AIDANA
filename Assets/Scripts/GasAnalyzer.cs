using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GasAnalyzer : MonoBehaviour
{

    [Header("UI")]
    public TextMeshPro displayText;
    public SpriteRenderer statusIndicator;
    public Color normalColor = Color.green;
    public Color promptColor = Color.cyan;
    public Color dangerColor = Color.red;
    public string promptText = "Поднесите к комфорке!";
    public AudioSource alarmAudio;

    [Header("Power")]
    public bool isActive = true;
    public ChecklistManager checklist;

    readonly HashSet<GasLeakZone> zonesInside = new HashSet<GasLeakZone>();
    private HashSet<BurnerController> reportedBurners = new HashSet<BurnerController>();

    void Update()
    {
        if (!isActive) return;

        UpdateDisplay();
        UpdateAlarm();
    }

    void OnTriggerEnter(Collider other)
    {
        GasLeakZone leak = other.GetComponent<GasLeakZone>();
        if (leak != null)
            zonesInside.Add(leak);
    }

    void OnTriggerExit(Collider other)
    {
        GasLeakZone leak = other.GetComponent<GasLeakZone>();
        if (leak != null)
            zonesInside.Remove(leak);
    }

    void UpdateDisplay()
    {
        if (displayText == null) return;

        bool inZone = zonesInside.Count > 0;
        bool hasLeak = HasActiveLeak();

        if (!inZone)
        {
            displayText.text = promptText;
            if (statusIndicator != null)
                statusIndicator.color = promptColor;
        }
        else if (hasLeak)
        {
            displayText.text = "Утечка газа!";
            if (statusIndicator != null)
                statusIndicator.color = dangerColor;
            ReportCheckedBurners();
        }
        else
        {
            displayText.text = "Норма";
            if (statusIndicator != null)
                statusIndicator.color = normalColor;
            ReportCheckedBurners();
        }
    }

    void ReportCheckedBurners()
    {
        if (checklist == null) return;
        
        foreach (GasLeakZone zone in zonesInside)
        {
            if (zone != null && zone.burner != null && !reportedBurners.Contains(zone.burner))
            {
                reportedBurners.Add(zone.burner);
                checklist.OnGasCheckStarted(zone.burner);
            }
        }
    }

    void UpdateAlarm()
    {
        if (alarmAudio == null) return;

        bool inZone = zonesInside.Count > 0;
        bool hasLeak = HasActiveLeak();

        if (inZone && hasLeak && !alarmAudio.isPlaying)
        {
            alarmAudio.Play();
        }
        else if ((!inZone || !hasLeak) && alarmAudio.isPlaying)
        {
            alarmAudio.Stop();
        }
    }

    bool HasActiveLeak()
    {
        if (zonesInside.Count == 0)
            return false;

        zonesInside.RemoveWhere(zone => zone == null);
        foreach (GasLeakZone zone in zonesInside)
        {
            if (zone.isLeaking)
                return true;
        }

        return false;
    }
}