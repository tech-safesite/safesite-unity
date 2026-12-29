using SafeSite.Scenarios.PlantPedestrian;
using System;
using UnityEngine;

namespace SafeSite.Core.Machinery
{
    public class ExcavatorController : MonoBehaviour
    {
        [Header("Controller")]
        [SerializeField] private PlantPedestrianScenarioController controller;

        [Header("Animation")]
        [SerializeField] private Animator excavatorAnimator;
        [SerializeField] private Animator operatorAnimator;

        [Header("Wheels / Tracks")]
        [SerializeField] private Transform[] wheelTransforms;
        [SerializeField] private float wheelRadius = 0.3f;

        [Header("Audio")]
        [SerializeField] private AudioSource engineAudioSource;
        [SerializeField] private AudioSource hydraulicsAudioSource;
        [SerializeField] private AudioClip engineIdleClip;
        [SerializeField] private AudioClip engineWorkingClip;
        [SerializeField] private AudioClip hydraulicsClip;
        [SerializeField] private AudioClip impactClip;

        [Header("Current State")]
        [SerializeField]
        private ExcavatorState currentState =
            ExcavatorState.Idle;

        public Action onDriveComplete;
        public Action onStrikeImpact;
        public Action onStrikeComplete;
        public Action onDemonstrationComplete;

        public ExcavatorState CurrentState => currentState;
        public AudioClip ImpactClip => impactClip;

        private void Start()
        {
            if (engineAudioSource != null)
            {
                engineAudioSource.clip = engineIdleClip;
                engineAudioSource.loop = true;
            }
        }

        #region Excavator Movement

        [ContextMenu("Test - Start Drive")]
        public void StartDrive()
        {
            currentState = ExcavatorState.Driving;

            PlayEngineAudio(engineWorkingClip);
        }

        [ContextMenu("Test - Start Working")]
        public void StartWorking()
        {
            currentState = ExcavatorState.Working;

            StartDig();

            PlayEngineAudio(engineWorkingClip);
            PlayHydraulicsAudio();
        }

        [ContextMenu("Test - Stop Working")]
        public void StopWorking()
        {
            currentState = ExcavatorState.Idle;

            StopDig();

            PlayEngineAudio(engineIdleClip);
            StopHydraulicsAudio();
        }

        [ContextMenu("Test - Demonstrate Reach")]
        public void DemonstrateReach()
        {
            excavatorAnimator.SetTrigger("DemonstrateReach");
        }

        public void OnAnimDemonstrationComplete()
        {
            onDemonstrationComplete?.Invoke();
        }

        public void StartDig()
        {
            if (excavatorAnimator != null)
                excavatorAnimator.SetBool("Dig", true);
        }

        public void StopDig()
        {
            if (excavatorAnimator != null)
                excavatorAnimator.SetBool("Dig", false);
        }

        [ContextMenu("Test - Strike")]
        public void TriggerStrike()
        {
            currentState = ExcavatorState.Striking;

            if (excavatorAnimator != null)
                excavatorAnimator.SetTrigger("Strike");
        }

        #endregion

        #region Operator

        [ContextMenu("Test - Operator Notice")]
        public void OperatorNotice() // Currently unused
        {
            if (operatorAnimator != null)
                operatorAnimator.SetTrigger("Notice");
        }

        [ContextMenu("Test - Operator Thumbs Up")]
        public void OperatorThumbsUp()
        {
            if (operatorAnimator != null)
                operatorAnimator.SetTrigger("ThumbsUp");
        }

        #endregion

        #region Reset

        [ContextMenu("Test - Reset Excavator")]
        public void ResetExcavator()
        {
            controller.EndStrikeSlowMotion();

            currentState = ExcavatorState.Idle;

            ResetAnimator(excavatorAnimator);
            ResetAnimator(operatorAnimator);

            if (engineAudioSource != null)
                engineAudioSource.Stop();

            StopHydraulicsAudio();
            ResetWheelRotation();
        }

        public void SetAnimationSpeed(float speed)
        {
            excavatorAnimator.speed = speed;
        }

        public void StartStrikeSlowMotion()
        {
            Debug.Log("rtStrikeSlowMotion");

            controller.StartStrikeSlowMotion();
           //etAnimationSpeed(0.35f);
        }

        public void EndStrikeSlowMotion()
        {
            controller.EndStrikeSlowMotion();
        }

        private void ResetAnimator(Animator animator)
        {
            if (animator == null)
                return;

            animator.Rebind();
            animator.Update(0f);
        }

        #endregion

        #region Wheel Rotation

        public void UpdateWheelRotation(float linearSpeed)
        {
            if (wheelTransforms == null || wheelRadius <= 0f)
                return;

            float rotationAmount =
                (linearSpeed / wheelRadius) *
                Mathf.Rad2Deg *
                Time.deltaTime;

            foreach (Transform wheel in wheelTransforms)
            {
                if (wheel != null)
                {
                    wheel.Rotate(
                        rotationAmount, 0f, 0f, Space.Self);
                }
            }
        }

        public void ResetWheelRotation()
        {
            if (wheelTransforms == null)
                return;

            foreach (Transform wheel in wheelTransforms)
            {
                if (wheel != null)
                    wheel.localRotation = Quaternion.identity;
            }
        }

        #endregion

        #region Animation Events

        public void OnAnimDriveComplete()
        {
            currentState = ExcavatorState.Idle;

            PlayEngineAudio(engineIdleClip);

            onDriveComplete?.Invoke();
        }

        public void OnAnimStrikeImpact()
        {
            onStrikeImpact?.Invoke();
        }

        public void OnAnimStrikeComplete()
        {
            currentState = ExcavatorState.Idle;

            StopHydraulicsAudio();

            onStrikeComplete?.Invoke();
        }

        public void OnAnimHydraulicsStart()
        {
            PlayHydraulicsAudio();
        }

        public void OnAnimHydraulicsStop()
        {
            StopHydraulicsAudio();
        }

        #endregion

        #region Audio

        private void PlayEngineAudio(AudioClip clip)
        {
            if (engineAudioSource == null || clip == null)
                return;

            if (engineAudioSource.clip != clip ||
                !engineAudioSource.isPlaying)
            {
                engineAudioSource.clip = clip;
                engineAudioSource.Play();
            }
        }

        private void PlayHydraulicsAudio()
        {
            if (hydraulicsAudioSource == null ||
                hydraulicsClip == null)
                return;

            hydraulicsAudioSource.clip = hydraulicsClip;
            hydraulicsAudioSource.loop = true;

            if (!hydraulicsAudioSource.isPlaying)
                hydraulicsAudioSource.Play();
        }

        private void StopHydraulicsAudio()
        {
            if (hydraulicsAudioSource != null)
                hydraulicsAudioSource.Stop();
        }

        #endregion
    }

    public enum ExcavatorState
    {
        Idle,
        Driving,
        Working,
        Striking,
        Stopped
    }
}