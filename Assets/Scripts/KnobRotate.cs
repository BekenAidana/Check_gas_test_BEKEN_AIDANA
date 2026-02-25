using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class KnobRotate : MonoBehaviour
{
    [Header("Local axis of rotation on KnobRoot")]
    public Vector3 localAxis = Vector3.forward;

    [Header("Angle limits")]
    public float minAngle = 0f;
    public float maxAngle = 270f;

    [Header("Detents")]
    public bool useStepSnap = true;
    public float stepDegrees = 45f;

    [Header("Click feedback")]
    public AudioSource clickAudioSource;
    public AudioClip clickClip;
    [Range(0f, 1f)] public float clickVolume = 1f;

    [Header("Optional output 0..1")]
    public BurnerController burner;

    UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grab;
    Transform hand;

    float rawKnobAngle;
    float lastHandAngle;
    Vector3 axisWorld;
    Vector3 referenceDirWorld;
    int lastDetentIndex = int.MinValue;

    void Awake()
    {
        grab = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();

        grab.trackPosition = false;
        grab.trackRotation = false;
        grab.throwOnDetach = false;

        grab.selectEntered.AddListener(OnGrab);
        grab.selectExited.AddListener(OnRelease);
    }

    void OnDestroy()
    {
        grab.selectEntered.RemoveListener(OnGrab);
        grab.selectExited.RemoveListener(OnRelease);
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        hand = args.interactorObject.GetAttachTransform(grab);

        axisWorld = transform.TransformDirection(localAxis).normalized;
        referenceDirWorld = Vector3.ProjectOnPlane(transform.forward, axisWorld).normalized;
        if (referenceDirWorld.sqrMagnitude < 0.0001f)
            referenceDirWorld = Vector3.ProjectOnPlane(transform.up, axisWorld).normalized;

        rawKnobAngle = NormalizeByLimits(GetAngle());
        lastHandAngle = HandAngleOnPlane(hand.position);

        float initial = useStepSnap ? ApplyStep(rawKnobAngle) : rawKnobAngle;
        SetAngle(initial);
        lastDetentIndex = GetDetentIndex(initial);
    }

    void OnRelease(SelectExitEventArgs args)
    {
        hand = null;
        lastDetentIndex = int.MinValue;
    }

    void Update()
    {
        if (hand == null) return;

        float handAngle = HandAngleOnPlane(hand.position);
        float frameDelta = Mathf.DeltaAngle(lastHandAngle, handAngle);
        lastHandAngle = handAngle;

        rawKnobAngle += frameDelta;
        rawKnobAngle = NormalizeByLimits(rawKnobAngle);

        float target = useStepSnap ? ApplyStep(rawKnobAngle) : rawKnobAngle;
        target = NormalizeByLimits(target);

        int detentIndex = GetDetentIndex(target);
        if (lastDetentIndex != int.MinValue && detentIndex != lastDetentIndex)
            PlayClick();

        lastDetentIndex = detentIndex;

        SetAngle(target);

        if (burner != null)
        {
            float v = Mathf.InverseLerp(minAngle, maxAngle, target);
            burner.SetGasLevel(v);
        }
    }

    float HandAngleOnPlane(Vector3 handWorldPos)
    {
        Vector3 toHand = handWorldPos - transform.position;
        Vector3 onPlane = Vector3.ProjectOnPlane(toHand, axisWorld).normalized;
        if (onPlane.sqrMagnitude < 0.0001f) return lastHandAngle;

        return Vector3.SignedAngle(referenceDirWorld, onPlane, axisWorld);
    }

    float NormalizeByLimits(float angle)
    {
        if (IsFullCircle())
            return minAngle + Mathf.Repeat(angle - minAngle, 360f);

        return Mathf.Clamp(angle, minAngle, maxAngle);
    }

    float ApplyStep(float angle)
    {
        if (stepDegrees <= 0.001f) return angle;

        if (IsFullCircle())
        {
            float wrapped = minAngle + Mathf.Repeat(angle - minAngle, 360f);
            float snapped = Mathf.Round((wrapped - minAngle) / stepDegrees) * stepDegrees + minAngle;
            return minAngle + Mathf.Repeat(snapped - minAngle, 360f);
        }

        float stepped = Mathf.Round((angle - minAngle) / stepDegrees) * stepDegrees + minAngle;
        return Mathf.Clamp(stepped, minAngle, maxAngle);
    }

    int GetDetentIndex(float angle)
    {
        if (!useStepSnap || stepDegrees <= 0.001f)
            return Mathf.RoundToInt(angle * 10f);

        if (IsFullCircle())
        {
            float normalized = Mathf.Repeat(angle - minAngle, 360f);
            int stepsPerTurn = Mathf.Max(1, Mathf.RoundToInt(360f / stepDegrees));
            int index = Mathf.RoundToInt(normalized / stepDegrees);
            if (index >= stepsPerTurn) index = 0;
            return index;
        }

        return Mathf.RoundToInt((angle - minAngle) / stepDegrees);
    }

    bool IsFullCircle()
    {
        return (maxAngle - minAngle) >= 359.9f;
    }

    void PlayClick()
    {
        if (clickAudioSource == null || clickClip == null) return;
        clickAudioSource.PlayOneShot(clickClip, clickVolume);
    }

    float GetAngle()
    {
        Vector3 e = transform.localEulerAngles;
        return To360(Dominant(e));
    }

    void SetAngle(float angle)
    {
        Vector3 e = transform.localEulerAngles;
        float a360 = To360(angle);

        if (Mathf.Abs(localAxis.x) > 0.5f) e.x = a360;
        else if (Mathf.Abs(localAxis.y) > 0.5f) e.y = a360;
        else e.z = a360;

        transform.localRotation = Quaternion.Euler(e);
    }

    float Dominant(Vector3 e)
    {
        if (Mathf.Abs(localAxis.x) > 0.5f) return e.x;
        if (Mathf.Abs(localAxis.y) > 0.5f) return e.y;
        return e.z;
    }

    static float To360(float a)
    {
        a %= 360f;
        if (a < 0f) a += 360f;
        return a;
    }
}