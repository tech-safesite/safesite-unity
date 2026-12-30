using System.Collections;
using UnityEngine;
using SafeSite.Core.UI;
using SafeSite.Core.Audio;
using SafeSite.Core.XR;
using SafeSite.Core.Voiceover;
using Oculus.Interaction;
using SafeSite.Core.Machinery;
using static UnityEngine.Rendering.DebugUI;

namespace SafeSite.Scenarios.PlantPedestrian
{
    public class PlantPedestrianScenarioController : MonoBehaviour
    {

        [Header("Voiceover")]
        [SerializeField] private VoiceoverData voiceoverData;

        [Header("Teleportation Nodes")]
        [SerializeField] private GameObject firstTeleportNode;
        [SerializeField] private GameObject drillTeleportNode;
        [SerializeField] private GameObject accidentTeleportNode;

        [Header("Excavator")]
        [SerializeField] private ExcavatorController excavator;
        [SerializeField] private ExcavatorMovement excavatorMovement;
        [SerializeField] private Animator excavatorAnimator;
        [SerializeField] private float slowMotionScale = .35f;

        [Header("Transforms")]
        [SerializeField] Transform accidentPOVTransform;
        [SerializeField] Transform correctWayStartTransform;
        [SerializeField] Transform safeAreaTransform;
        [SerializeField] private Transform compoundTransform;

        [Header("Safety Zones")]
        [SerializeField] private SafetyZone blindSpotZone;
        [SerializeField] private SafetyZone exclusionZone;
        [SerializeField] private SafetyZone safeZone;

        [Header("Hand Gestures")]
        [SerializeField] private HandGestureHandler raisedHandGesture;
        [SerializeField] private HandGestureHandler thumbsUpGesture;

        [Header("Drill")]
        [SerializeField] private PointableUnityEventWrapper drillSocketWrapper;
        public enum ScenarioState
        {
            // Wrong Way
            WrongWay_Intro,
            WrongWay_TeleportToDrill,
            WrongWay_PickupDrill,
            WrongWay_ReturnWithDrill,
            WrongWay_Accident,
            WrongWay_PostAccident,

            // Correct Way
            CorrectWay_Reset,
            CorrectWay_ExclusionZone,
            CorrectWay_TeleportToSafeArea,
            CorrectWay_GetDriverAttention,
            CorrectWay_ThumbsUp,
            CorrectWay_SafeToCross,

            Complete
        }

        [Header("Audio / SFX")]
        [SerializeField] GameObject OnImpactSFXGroup;
        [SerializeField] GameObject AftermathSFXGroup;
        [SerializeField] private AudioLowPassFilter ambienceAccidentFilter;

        [Header("Current State")]
        [SerializeField] private ScenarioState currentState;

        private bool drillCollected;
        private bool strikeImpact;
        private bool strikeComplete;
        private bool demonstrationComplete;
        private bool raisedHandConfirmed;
        private bool thumbsUpConfirmed;
        private void Start()
        {
            firstTeleportNode.SetActive(false);
            drillTeleportNode.SetActive(false);
            accidentTeleportNode.SetActive(false);
            OnImpactSFXGroup.SetActive(false);

            VoiceoverHandler.Instance.SetVoiceOverData(voiceoverData);

            SetState(currentState);
        }

        private void OnEnable()
        {
            //   drillSocketWrapper.WhenSelect.AddListener(DrillStored);
            excavator.onStrikeImpact += OnStrikeImpact;
            excavator.onStrikeComplete += OnStrikeComplete;
            excavator.onDemonstrationComplete += OnDemonstrationComplete;
            raisedHandGesture.onGestureConfirmed.AddListener(OnRaisedHand);
            thumbsUpGesture.onGestureConfirmed.AddListener(OnThumbsUp);
        }

        private void OnDisable()
        {
            // drillSocketWrapper.WhenSelect.RemoveListener(DrillStored);
            excavator.onStrikeImpact -= OnStrikeImpact;
            excavator.onStrikeComplete -= OnStrikeComplete;
            excavator.onDemonstrationComplete -= OnDemonstrationComplete;
            raisedHandGesture.onGestureConfirmed.RemoveListener(OnRaisedHand);
            thumbsUpGesture.onGestureConfirmed.RemoveListener(OnThumbsUp);
        }

        private void SetState(ScenarioState newState)
        {
            currentState = newState;

            Debug.Log($"Plant & Pedestrian: {currentState}");

            switch (currentState)
            {
                case ScenarioState.WrongWay_Intro:
                    StartCoroutine(IntroRoutine());
                    break;

                case ScenarioState.WrongWay_TeleportToDrill:
                    StartCoroutine(TeleportToDrillRoutine());
                    break;

                case ScenarioState.WrongWay_PickupDrill:
                    StartCoroutine(PickupDrillRoutine());
                    break;

                case ScenarioState.WrongWay_ReturnWithDrill:
                    StartCoroutine(ReturnWithDrillRoutine());
                    break;

                case ScenarioState.WrongWay_Accident:
                    StartCoroutine(AccidentRoutine());
                    Debug.Log("EXCAVATOR ACCIDENT TRIGGERED");
                    break;

                case ScenarioState.CorrectWay_Reset:
                    StartCoroutine(CorrectWayResetRoutine());
                    break;

                case ScenarioState.CorrectWay_ExclusionZone:
                    StartCoroutine(ExclusionZoneRoutine());
                    break;

                case ScenarioState.CorrectWay_GetDriverAttention:
                    StartCoroutine(GetDriverAttentionRoutine());
                    break;

                case ScenarioState.CorrectWay_ThumbsUp:
                    StartCoroutine(ThumbsUpRoutine());
                    break;

                case ScenarioState.CorrectWay_SafeToCross:
                    StartCoroutine(SafeToCrossRoutine());
                    break;

                case ScenarioState.Complete:
                    break;
            }
        }
        private IEnumerator IntroRoutine()
        {
            excavatorMovement.ResetExcavator();

            ScreenFadeController.Instance.FadeOutOfBlack(2f);

            StartCoroutine(excavatorMovement.Drive());

            yield return VoiceoverHandler.Instance.PlayAndWait("plant_intro");

            SetState(ScenarioState.WrongWay_TeleportToDrill);
        }
        private IEnumerator TeleportToDrillRoutine()
        {
            firstTeleportNode.SetActive(true);

            yield return VoiceoverHandler.Instance.PlayAndWait(
                "plant_teleport_blue_circle");

            yield return new WaitForSeconds(6f);

            if (firstTeleportNode.activeSelf &&
                currentState == ScenarioState.WrongWay_TeleportToDrill)
            {
                VoiceoverHandler.Instance.PlayVoiceOver(
                    "plant_we_dont_have_all_day");
            }
        }


        private IEnumerator PickupDrillRoutine()
        {
            yield return VoiceoverHandler.Instance.PlayAndWait("plant_drill_you_be_on_blocks");
        }

        private IEnumerator ReturnWithDrillRoutine()
        {
            yield return VoiceoverHandler.Instance.PlayAndWait("plant_turn_around_back");

            accidentTeleportNode.SetActive(true);
        }

        private IEnumerator AccidentRoutine()
        {
            strikeImpact = false;
            strikeComplete = false;

            excavator.TriggerStrike();

            yield return VoiceoverHandler.Instance.PlayAndWait("plant_watch_out_for_machine");

            Debug.Log("EXCAVATOR IMPACT");

            yield return new WaitUntil(() => strikeImpact);

            ScreenFadeController.Instance.FadeToBlack(0.1f);

            yield return new WaitUntil(() => strikeComplete);

            yield return SafesitePlayerPositioner.Instance.MoveToEyePoseRoutine(accidentPOVTransform);

            AftermathSFXGroup.SetActive(true);

            yield return BlinkRoutine();

            Debug.Log("Accident Sequence Complete");

            SetState(ScenarioState.CorrectWay_Reset);
        }

        private IEnumerator BlinkRoutine()
        {
            var fade = ScreenFadeController.Instance;

            AftermathSFXGroup.SetActive(true);

            // Initially unconscious
            yield return new WaitForSeconds(2f);

            // First glimpse
            fade.FadeOutOfBlack(0.5f);
            yield return new WaitForSeconds(0.6f);

            fade.FadeToBlack(0.25f);
            yield return new WaitForSeconds(0.7f);

            // Second glimpse
            fade.FadeOutOfBlack(0.5f);
            yield return new WaitForSeconds(1.2f);

            fade.FadeToBlack(0.2f);
            yield return new WaitForSeconds(0.4f);

            // Regaining consciousness
            fade.FadeOutOfBlack(0.8f);
            yield return new WaitForSeconds(3f);

            // Lose consciousness again
            fade.FadeToBlack(1.5f);
            yield return new WaitForSeconds(1.6f);
        }

        private IEnumerator CorrectWayResetRoutine()
        {
            AftermathSFXGroup.SetActive(false);
            ambienceAccidentFilter.enabled = false;
            OnImpactSFXGroup.SetActive(false);

            SafesitePlayerPositioner.Instance.ResetRigRotation() ;

            excavatorMovement.ResetExcavator();

            yield return null;

            SafesitePlayerPositioner.Instance.MoveToStandingPosition(correctWayStartTransform);

            ScreenFadeController.Instance.FadeOutOfBlack(1f);

            yield return VoiceoverHandler.Instance.PlayAndWait("plant_accident_aftermath");

            StartCoroutine(excavatorMovement.Drive());

            yield return VoiceoverHandler.Instance.PlayAndWait("plant_right_way");

            yield return new WaitUntil(() => excavator.CurrentState == ExcavatorState.Working);

            SetState(ScenarioState.CorrectWay_ExclusionZone);
        }

        private IEnumerator ExclusionZoneRoutine()
        {
            yield return SafesitePlayerPositioner.Instance.TeleportWithFade(safeAreaTransform);

            yield return VoiceoverHandler.Instance.PlayAndWait("plant_see_those_colours");

            yield return blindSpotZone.FadeIn(0.5f);

            yield return new WaitForSeconds(0.5f);

            yield return exclusionZone.FadeIn(0.5f);

            excavator.DemonstrateReach();

            yield return VoiceoverHandler.Instance.PlayAndWait("plant_exclusion_zone");

            yield return new WaitUntil(() => demonstrationComplete);

            yield return safeZone.FadeIn(0.5f);

            SetState(ScenarioState.CorrectWay_GetDriverAttention);

        }

        private IEnumerator GetDriverAttentionRoutine()
        {
            raisedHandConfirmed = false;

            yield return VoiceoverHandler.Instance.PlayAndWait("plant_get_attention");

            raisedHandGesture.EnableGesture();

            yield return new WaitUntil(() => raisedHandConfirmed);

            raisedHandGesture.DisableGesture();

            excavator.StopWorking();
           // excavator.OperatorNotice();

            yield return VoiceoverHandler.Instance.PlayAndWait("plant_operator_see_you");

            yield return new WaitForSeconds(1f);

            SetState(ScenarioState.CorrectWay_ThumbsUp);
        }

        private IEnumerator ThumbsUpRoutine()
        {
            thumbsUpConfirmed = false;

            yield return VoiceoverHandler.Instance.PlayAndWait("plant_clear_thumbs_up");

            thumbsUpGesture.EnableGesture();

            yield return new WaitUntil(() => thumbsUpConfirmed);

            thumbsUpGesture.DisableGesture();

            excavator.OperatorThumbsUp();

            yield return new WaitForSeconds(2f);

            SetState(ScenarioState.CorrectWay_SafeToCross);
        }

        private IEnumerator SafeToCrossRoutine()
        {
            excavator.StartWorking();

            yield return VoiceoverHandler.Instance.PlayAndWait("plant_safe_to_cross");

            yield return SafesitePlayerPositioner.Instance.TeleportWithFade(compoundTransform);

            blindSpotZone.HideZone();
            exclusionZone.HideZone();
            safeZone.HideZone();

            yield return VoiceoverHandler.Instance.PlayAndWait("plant_thats_how_its_done");

            yield return VoiceoverHandler.Instance.PlayAndWait("plant_remember_this");

            SetState(ScenarioState.Complete);
        }

        private void OnStrikeImpact()
        {
            strikeImpact = true;
            OnImpactSFXGroup.SetActive(true);
            ambienceAccidentFilter.enabled = true;
            excavator.SetAnimationSpeed(1f);
        }

        private void OnStrikeComplete()
        {
            strikeComplete = true;
        }

        private void OnDemonstrationComplete()
        {
            demonstrationComplete = true;
        }

        public void SetAnimationSpeed(float speed) // Try Timescale first 
        {
            excavatorAnimator.speed = speed;
        }

        private void OnRaisedHand()
        {
            raisedHandConfirmed = true;
        }

        private void OnThumbsUp()
        {
            thumbsUpConfirmed = true;
        }

        public void StartStrikeSlowMotion()
        {
            // SetAnimationSpeed(0.35f);
            Debug.Log("Start Strike Slow Motion Called");
            Time.timeScale = slowMotionScale;

        }
        public void EndStrikeSlowMotion()
        {
            Time.timeScale = 1f;
        }

        public void FirstTeleportReached()
        {
            if (currentState != ScenarioState.WrongWay_TeleportToDrill)
                return;

            if (!firstTeleportNode.activeSelf)
                return;

            firstTeleportNode.SetActive(false);
            drillTeleportNode.SetActive(true);

            VoiceoverHandler.Instance.PlayVoiceOver("plant_can_you_see_it");
        }

        public void DrillReached()
        {
            if (currentState != ScenarioState.WrongWay_TeleportToDrill)
                return;

            drillTeleportNode.SetActive(false);

            SetState(ScenarioState.WrongWay_PickupDrill);
        }

        public void DrillStored()
        {
            if (currentState != ScenarioState.WrongWay_PickupDrill)
                return;

            SetState(ScenarioState.WrongWay_ReturnWithDrill);
        }

        public void DrillGrabbed()
        {
            if (currentState != ScenarioState.WrongWay_PickupDrill)
                return;

            if (drillCollected)
                return;

            drillCollected = true;

            VoiceoverHandler.Instance.PlayVoiceOver(
                "plant_place_it_in_toolbelt");
        }



        public void AccidentNodeReached()
        {
            if (currentState != ScenarioState.WrongWay_ReturnWithDrill)
                return;

            accidentTeleportNode.SetActive(false);

            SetState(ScenarioState.WrongWay_Accident);
        }
    }
}