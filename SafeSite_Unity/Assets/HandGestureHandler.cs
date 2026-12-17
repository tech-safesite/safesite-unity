using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using Oculus.Interaction;

public class HandGestureHandler : MonoBehaviour
{
    [Header("Gesture References")]

    [FormerlySerializedAs("leftThumbsUp")]
    [SerializeField] private ActiveStateGroup leftGesture;

    [FormerlySerializedAs("rightThumbsUp")]
    [SerializeField] private ActiveStateGroup rightGesture;

    [Header("Settings")]
    [SerializeField] private float holdDuration = 0.5f;

    [Header("Events")]

    [FormerlySerializedAs("onThumbsUpConfirmed")]
    public UnityEvent onGestureConfirmed;

    [Header("Debug")]
    public bool listening;

    private float holdTimer;

    private void Update()
    {
        if (!listening)
            return;

        if (leftGesture.Active || rightGesture.Active)
        {
            holdTimer += Time.deltaTime;

            if (holdTimer >= holdDuration)
            {
                DisableGesture();
                onGestureConfirmed?.Invoke();
            }
        }
        else
        {
            holdTimer = 0f;
        }
    }

    public void EnableGesture()
    {
        holdTimer = 0f;
        listening = true;
    }

    public void DisableGesture()
    {
        listening = false;
        holdTimer = 0f;
    }
}