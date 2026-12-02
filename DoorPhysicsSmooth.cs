using System.Collections;
using UnityEngine;

public class DoorPhysicsSmooth : MonoBehaviour, IInteractable
{
    [SerializeField] private HingeJoint hinge;

    [Header("Angles")]
    [SerializeField] private float closeAngle;
    [SerializeField] private float openAngle;

    [SerializeField] private AnimationCurve openCurve;
    [SerializeField] private AnimationCurve closeCurve;

    [Header("Latching")]
    [SerializeField] private float latchAngleThreshold = 2.0f;

    [Header("Physics Influence")]
    [SerializeField, Range(0.0f, 1.0f)] private float physicsInfluence = 1.0f;
    [SerializeField] private float maxSpringMultiplier = 50.0f;

    private float defaultSpring;
    private float defaultDamper;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip openSFX;     // When we start opening the door.
    [SerializeField] private AudioClip closedSFX;   // When the door is fully closed.

    private float springTarget
    {
        get => hinge.spring.targetPosition;
        set
        {
            JointSpring spring = hinge.spring;
            spring.targetPosition = value;
            hinge.spring = spring;
        }
    }

    private bool isLatched => hinge.limits.max == closeAngle;
    private bool isOpen = false;
    private float currentAngle;
    private Coroutine animateCoroutine;

    void Start ()
    {
        // Cache default spring values.
        defaultSpring = hinge.spring.spring;
        defaultDamper = hinge.spring.damper;

        ApplyPhysicsInfluence();

        // Close and latch the door.
        isOpen = false;
        SetJointLimits(closeAngle, closeAngle);
    }

    void ApplyPhysicsInfluence ()
    {
        float multi = Mathf.Lerp(maxSpringMultiplier, 1.0f, physicsInfluence);

        JointSpring spring = hinge.spring;

        spring.spring = defaultSpring * multi;
        spring.damper = defaultDamper * Mathf.Sqrt(multi);

        hinge.spring = spring;
    }

    void SetJointLimits (float min, float max)
    {
        JointLimits limits = hinge.limits;
        limits.min = min;
        limits.max = max;
        hinge.limits = limits;
    }

    void Open ()
    {
        isOpen = true;

        if(isLatched)
            PlaySound(openSFX);

        SetJointLimits(closeAngle, openAngle);
        BeginAnimate(openAngle, openCurve);
    }

    void Close ()
    {
        isOpen = false;
        SetJointLimits(closeAngle, openAngle);
        BeginAnimate(closeAngle, closeCurve);
    }

    void FixedUpdate ()
    {
        if(isLatched || isOpen)
            return;

        float angleToClosed = Mathf.Abs(closeAngle - hinge.angle);
        
        if(angleToClosed <= latchAngleThreshold)
        {
            SetJointLimits(closeAngle, closeAngle);
            PlaySound(closedSFX);
        }
    }

    void BeginAnimate (float targetAngle, AnimationCurve curve)
    {
        if(animateCoroutine != null)
            StopCoroutine(animateCoroutine);

        animateCoroutine = StartCoroutine(Animate(currentAngle, targetAngle, curve));
    }

    IEnumerator Animate (float fromAngle, float toAngle, AnimationCurve curve)
    {
        float t = 0.0f;
        float duration = curve.length > 0 ? curve.keys[curve.length - 1].time : 0.0f;

        float totalArc = Mathf.Abs(openAngle - closeAngle);
        float remainingArc = Mathf.Abs(toAngle - fromAngle);

        float distanceRatio = totalArc > 0.0f ? remainingArc / totalArc : 0.0f;
        float scaledDuration = duration * distanceRatio;

        while(t < scaledDuration)
        {
            t = Mathf.MoveTowards(t, scaledDuration, Time.fixedDeltaTime);

            float curveTime = (t / scaledDuration) * duration;
            currentAngle = Mathf.Lerp(fromAngle, toAngle, curve.Evaluate(curveTime));
            springTarget = currentAngle;

            yield return new WaitForFixedUpdate();
        }

        currentAngle = toAngle;
        springTarget = toAngle;
    }

    // My bespoke interaction system.
    // You can plug this into whatever one you're using.
    public void Interact (InteractionData data)
    {
        if(isOpen)
            Close();
        else
            Open();
    }

    void PlaySound (AudioClip sound)
    {
        if(!audioSource || !sound)
            return;

        audioSource.PlayOneShot(sound);
    }
}
