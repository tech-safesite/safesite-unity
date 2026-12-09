using System;
using System.Collections;
using UnityEngine;
using Oculus.Interaction;
using Oculus.Interaction.Locomotion;
 
// GENERATED WITH AI DUE TO MVP APP DOING SIMILAR. 

// Having teleport ray always on giving gate issues when different interactors swap in  and or are disabled  
public class TeleportGateWatchdog : MonoBehaviour
{
    [SerializeField, Interface(typeof(IInteractorView))]
    private UnityEngine.Object _teleportInteractor;

    [Tooltip("Your Busy group (ray OR grab), WITHOUT the reset pulse in it.")]
    [SerializeField, Interface(typeof(IActiveState))]
    private UnityEngine.Object _busyState;

    [Tooltip("A VirtualActiveState that is ALSO a member of the Busy group the gate uses.")]
    [SerializeField]
    private VirtualActiveState _resetPulse;

    [SerializeField] private float _disabledGraceTime = 0.25f;
    [SerializeField] private float _cooldown = 0.5f;

    private IInteractorView Interactor => (IInteractorView)_teleportInteractor;
    private IActiveState Busy => (IActiveState)_busyState;

    private float _disabledTimer;
    private bool _pulsing;

    private void Update()
    {
        if (_pulsing) return;

        bool stuck = !Busy.Active && Interactor.State == InteractorState.Disabled;
        _disabledTimer = stuck ? _disabledTimer + Time.deltaTime : 0f;

        if (_disabledTimer >= _disabledGraceTime)
        {
            _disabledTimer = 0f;
            StartCoroutine(Pulse());
        }
    }

    private IEnumerator Pulse()
    {
        _pulsing = true;

        Debug.Log("TELEPORT WATCHDOG: Closing gate");

        _resetPulse.Active = true;

        yield return null;
        yield return null;

        Debug.Log("TELEPORT WATCHDOG: Reopening gate");

        _resetPulse.Active = false;

        yield return new WaitForSeconds(_cooldown);

        _pulsing = false;
    }
}