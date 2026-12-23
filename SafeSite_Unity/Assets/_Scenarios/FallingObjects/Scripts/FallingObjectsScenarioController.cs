using System;
using System.Collections;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using SafeSite.Core.UI;
using SafeSite.Core.Audio;
using SafeSite.Core.Voiceover;
using SafeSite.Core.Utilities;
using SafeSite.Core.XR;
using UnityEngine.XR.Interaction.Toolkit;
using SafeSite.Core.Scenarios;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using Modules.SessionAnalyticsService.External;
using Oculus.Interaction;
using UnityEngine.SceneManagement;

namespace SafeSite.Scenarios.FallingObjects
{
    public class FallingObjectsScenarioController : MonoBehaviour
    {
        [Header("Voiceover Dataset")]


        [SerializeField]
        private VoiceoverData fallingObjectsVoiceoverData;

        [Header("References")]

        [SerializeField]
        FallingLoadHandler fallingLoadHandler;

        [SerializeField]
        private Transform PlayerRig; // Add Auto grabber

        [SerializeField]
        private OVRCameraRig playerOVRRig;

        [SerializeField]
        private InteractionStateManager interactionStateManager;

        public enum ScenarioState // Update later
        {
            WrongWay_Intro,
            WrongWay_TeleportToDrill,
            WrongWay_PickupDrill,
            WrongWay_ReturnWithDrill,
            WrongWay_CraneAccident,

            CorrectWay_Reset,
            CorrectWay_WaveToBanksMan,
            CorrectWay_SafeToCross,
            CorrectWay_BackAtStart
        }

        [SerializeField]
        [Header("Current State")]
        private ScenarioState currentState;


        [Header("Transforms / Nodes")]

        [SerializeField]
        private Transform playerStartingPositionTransform;

        [SerializeField]
        private GameObject startingTransformNode;

        [SerializeField]
        private GameObject middleAccidentNode;

        [SerializeField]
        private Transform correctWayStartingPosition;

        [SerializeField]
        private GameObject[] returnTeleportNodes;

        private DropOnlySocketInteractor drillSocket;
        [SerializeField]
        private SnapInteractable drillSnapPoint;

        [SerializeField]
        private InteractableUnityEventWrapper socketWrapper;

        [Header("Load Drop / Accident")]

        [SerializeField]
        private CameraShaker cameraShaker; // Might Need Dedciated Global System

        [SerializeField]
        private float postAccidentSettleTime;

        [Header("Waving To Banksman")]


        [SerializeField]
        private BanksmanController banksmanController;

        [SerializeField] private HandGestureHandler raisedHandGesture;

        private bool gestureConfirmed;

        [Header("Crane")]
        [SerializeField]
        private CraneController craneController;

        // Events
        public UnityEvent finalTeleportNodeReached;

        // Temp
        private bool endNodeReached = false;

        //temp
        [SerializeField]
        private NearFarInteractor nearFarInteractor;

        private void OnEnable()
        {
            socketWrapper.WhenSelect.AddListener(DrillStore);
            raisedHandGesture.onGestureConfirmed.AddListener(OnGestureConfirmed);
        }

        private void OnDisable()
        {
            socketWrapper.WhenSelect.RemoveListener(DrillStore);
            raisedHandGesture.onGestureConfirmed.RemoveListener(OnGestureConfirmed);
            raisedHandGesture.DisableGesture();
        }

        private void Awake()
        {

        }

        private void Start()
        {
            // Works on either rig: the Meta OVR rig if the scene has one, else the serialized PlayerRig.
            if (playerOVRRig == null)
                playerOVRRig = FindAnyObjectByType<OVRCameraRig>();
            if (playerOVRRig != null)
                PlayerRig = playerOVRRig.transform;

            VoiceoverHandler.Instance.SetVoiceOverData(fallingObjectsVoiceoverData);
            SetCurrentScenarioState(currentState);

            //  drillSocket = FindAnyObjectByType<DropOnlySocketInteractor>();
            //  drillSocket.selectEntered.AddListener(DrillStore);
          //  drillSnapPoint = FindFirstObjectByType<SnapInteractable>();
            // Invoke("StartCorrectWayBackAtStart", 10);


        }
        private void SetCurrentScenarioState(ScenarioState newScenarioState)
        {

            currentState = newScenarioState;

            switch (currentState)
            {
                case ScenarioState.WrongWay_Intro:
                    //    Invoke("StartIntro"); // Add delay for video preview
                    StartIntro();
                    break;
                case ScenarioState.WrongWay_TeleportToDrill:
                    StartCoroutine(StartTeleportToDrill());
                    //StartTeleportToDrill();
                    break;
                case ScenarioState.WrongWay_PickupDrill:
                    StartCoroutine(StartPickUpDrill());
                    //StartPickUpDrill();
                    break;
                case ScenarioState.WrongWay_ReturnWithDrill:
                    StartReturn();
                    break;
                case ScenarioState.WrongWay_CraneAccident:
                    StartAccident();
                    break;
                case ScenarioState.CorrectWay_Reset:
                    StartCorrectWayReset();
                    break;
                case ScenarioState.CorrectWay_WaveToBanksMan:
                    StartCorrectWayWaveToBanksman();
                    break;
                case ScenarioState.CorrectWay_SafeToCross:
                    StartCorrectWaySafeToCross();
                    break;
                case ScenarioState.CorrectWay_BackAtStart:
                    StartCorrectWayBackAtStart();
                    break;
            }


        }

        private void StartIntro()
        {

          //  PlayerRig.SetPositionAndRotation(playerStartingPositionTransform.position, playerStartingPositionTransform.rotation); // 

            ScreenFadeController.Instance.FadeOutOfBlack(3); // REMAKE WITH 

            VoiceoverHandler.Instance.PlayVoiceOver("intro", IntroFinished);

            SetInteractionMode(InteractionStateManager.InteractionMode.UIAndTeleport);
        }

        private IEnumerator StartTeleportToDrill()
        {
            startingTransformNode.SetActive(true);
            craneController.MoveCraneOnStart();
            VoiceoverHandler.Instance.PlayVoiceOver("first_teleport");
            yield return new WaitUntil(() => !SafeSiteAudioManager.Instance.IsVoiceOverPlayingCurrently);
            VoiceoverHandler.Instance.PlayVoiceOver("how_to_teleport");
        }

        private IEnumerator StartPickUpDrill()
        {
            SetInteractionMode(InteractionStateManager.InteractionMode.ToolUse);
            VoiceoverHandler.Instance.PlayVoiceOver("grab_drill");
            yield return new WaitUntil(() => !SafeSiteAudioManager.Instance.IsVoiceOverPlayingCurrently);

            VoiceoverHandler.Instance.PlayVoiceOver("grab_drill_explanation");
        }

        private void StartReturn()
        {
            VoiceoverHandler.Instance.PlayVoiceOver("return_way");
            middleAccidentNode.SetActive(true);
            craneController.CraneAccidentMovement();
            SetInteractionMode(InteractionStateManager.InteractionMode.UIAndTeleport);

        }

        private void StartAccident()
        {
            if (currentState != ScenarioState.WrongWay_CraneAccident)
            {
                return;
            }
            Debug.Log("TRIGGER CRANE ACCIDENT");

            craneController.CraneLoadAtPoint();

            fallingLoadHandler.DropLoad();

            StartCoroutine(AccidentDialogueSequence());
        }

        private IEnumerator AccidentDialogueSequence()
        {
            yield return new WaitUntil(() => fallingLoadHandler.GetLoadDropped());

            VoiceoverHandler.Instance.PlayVoiceOver("post_accident_1");
            yield return new WaitUntil(() => !SafeSiteAudioManager.Instance.IsVoiceOverPlayingCurrently); // Add function to Voiceover Controller to stack??

            VoiceoverHandler.Instance.PlayVoiceOver("post_accident_2");
            yield return new WaitUntil(() => !SafeSiteAudioManager.Instance.IsVoiceOverPlayingCurrently);

            VoiceoverHandler.Instance.PlayVoiceOver("one_more_step");
            yield return new WaitUntil(() => !SafeSiteAudioManager.Instance.IsVoiceOverPlayingCurrently);

            yield return new WaitForSeconds(postAccidentSettleTime);

            ScreenFadeController.Instance.EventTransition(StartCorrectWayReset);
        }

        private void StartCorrectWayReset()
        {
            // Any Cleanup / Hide Debris
            fallingLoadHandler.ResetLoad();
            // Player Move / Fade
            PlayerRig.SetPositionAndRotation(correctWayStartingPosition.position, correctWayStartingPosition.rotation); // 
         //   playerXROrigin.MatchOriginUpCameraForward(Vector3.up, correctWayStartingPosition.forward); // make reuseable helper? 

            Camera.main.transform.localPosition = (Vector3.zero);
            StartCoroutine(StartCorrectWayResetRoutine());
        }

        private IEnumerator StartCorrectWayResetRoutine()
        {

            // Voiceover Lucky One
            VoiceoverHandler.Instance.PlayVoiceOver("correct_almost_crushed");
            yield return new WaitUntil(() => !SafeSiteAudioManager.Instance.IsVoiceOverPlayingCurrently);
            // Voice Look Around 
            VoiceoverHandler.Instance.PlayVoiceOver("correct_look_around_you");
            yield return new WaitUntil(() => !SafeSiteAudioManager.Instance.IsVoiceOverPlayingCurrently);

            fallingLoadHandler.ShowExclusionZone();
            // Turn On Exclusion Zone

            VoiceoverHandler.Instance.PlayVoiceOver("correct_exclusion_zone");
            yield return new WaitUntil(() => !SafeSiteAudioManager.Instance.IsVoiceOverPlayingCurrently);
            // Voice Over Explain Exclusion Zone 

            // Change State -> Wave To Banksmman
            CorrectWayWaveToBanksmanTrigger();
            yield return null;

        }


        private void StartCorrectWayWaveToBanksman()
        {
            StartCoroutine(WaveToBanksmanRoutine());
        }

        private IEnumerator WaveToBanksmanRoutine()
        {
            banksmanController.HighlightBanksnan(true);

            VoiceoverHandler.Instance.PlayVoiceOver("correct_banksman_intro");
            yield return new WaitUntil(() => !SafeSiteAudioManager.Instance.IsVoiceOverPlayingCurrently);

            VoiceoverHandler.Instance.PlayVoiceOver("correct_wave_to_banksman");
            yield return new WaitUntil(() => !SafeSiteAudioManager.Instance.IsVoiceOverPlayingCurrently);

            //   temp_WaveTrigger.SetActive(true);
            gestureConfirmed = false;
            raisedHandGesture.EnableGesture();

            yield return new WaitUntil(() => gestureConfirmed);

           // yield return new WaitUntil(() => banksmanController.GetHandWave());
         //   temp_WaveTrigger.SetActive(false); // incase

            banksmanController.TurnTowardPlayerAndWave();

            VoiceoverHandler.Instance.PlayVoiceOver("correct_stay_where_you_are");
            yield return new WaitUntil(() => !SafeSiteAudioManager.Instance.IsVoiceOverPlayingCurrently);

            // Play Banksman Audio
            craneController.CraneLoadCross();

            VoiceoverHandler.Instance.PlayVoiceOver("correct_waiting_speech_1");
            yield return new WaitUntil(() => !SafeSiteAudioManager.Instance.IsVoiceOverPlayingCurrently);

            VoiceoverHandler.Instance.PlayVoiceOver("correct_waiting_speech_2");
            yield return new WaitUntil(() => !SafeSiteAudioManager.Instance.IsVoiceOverPlayingCurrently);

            //FInish
            yield return new WaitForSeconds(10);
            SetCurrentScenarioState(ScenarioState.CorrectWay_SafeToCross);

            yield return null;

        }

        private void StartCorrectWaySafeToCross()
        {
            // Set State Defaults to be safe?
            StartCoroutine(StartCorrectWaySafeToCrossRoutine());
        }

        IEnumerator StartCorrectWaySafeToCrossRoutine()
        {
            // You're good to cross
            VoiceoverHandler.Instance.PlayVoiceOver("correct_good_to_cross");
            yield return new WaitUntil(() => !SafeSiteAudioManager.Instance.IsVoiceOverPlayingCurrently);

            // Middle Teleport Point Appears
            returnTeleportNodes[0].SetActive(true);
            // Teleport Back

            // Listen for onTeleport On Final One?

            // Wait for Back at Start 
            yield return new WaitUntil(() => endNodeReached);
            // end dialogue x3
            VoiceoverHandler.Instance.PlayVoiceOver("end_speech_1");
            yield return new WaitUntil(() => !SafeSiteAudioManager.Instance.IsVoiceOverPlayingCurrently);

            VoiceoverHandler.Instance.PlayVoiceOver("end_speech_2");
            yield return new WaitUntil(() => !SafeSiteAudioManager.Instance.IsVoiceOverPlayingCurrently);

            VoiceoverHandler.Instance.PlayVoiceOver("end_speech_3");
            yield return new WaitUntil(() => !SafeSiteAudioManager.Instance.IsVoiceOverPlayingCurrently);

            SetCurrentScenarioState(ScenarioState.CorrectWay_BackAtStart);
        }


        private void StartCorrectWayBackAtStart()
        {
            // Reached the end: the dashboard counts this session as completed.
            SessionAnalyticsServiceLocator.FindInScene()?.MarkCompleted();

            SceneManager.LoadSceneAsync(0, LoadSceneMode.Single); // Temp until bootstrap fixed

           // TrainingScenarioLoader.Instance.UnloadScenario();
        }

        private void SetInteractionMode(InteractionStateManager.InteractionMode mode)
        {
            if (interactionStateManager != null)
                interactionStateManager.SetMode(mode);
        }

        private void OnGestureConfirmed()
        {
            gestureConfirmed = true;
        }

        ////////// Public for External Calls / Events
        // Seems bloated....Maybe bring all externally elements in as events and remove any outside wiring...
        public void IntroFinished()
        {
            SetCurrentScenarioState(ScenarioState.WrongWay_TeleportToDrill);
        }

        public void FirstTeleportNodeHit()
        {
            VoiceoverHandler.Instance.PlayVoiceOver("second_teleport");
        }

        public void DrillReached()
        {
            SetCurrentScenarioState(ScenarioState.WrongWay_PickupDrill);
        }

        public void DrillStore()
        {
            Debug.Log("DrillStore() Being Called");
            if (currentState != ScenarioState.WrongWay_PickupDrill)  
                return;

            SetCurrentScenarioState(ScenarioState.WrongWay_ReturnWithDrill);
        }

        public void AccidentTriggered()
        {
            SetCurrentScenarioState(ScenarioState.WrongWay_CraneAccident);
        }

        public void CustomDebugTrigger()
        {
            Debug.Log("Attached Event Being Called");
        }

        public void CorrectWayResetTrigger()
        {
            SetCurrentScenarioState(ScenarioState.CorrectWay_Reset);
        }

        public void CorrectWayWaveToBanksmanTrigger()
        {
            SetCurrentScenarioState(ScenarioState.CorrectWay_WaveToBanksMan);
        }

        public void EndTrigger()
        {
            endNodeReached = true;
        }

        [ContextMenu("Test - Return to Main Menu")]
        public void BackToMenu()
        {
            TrainingScenarioLoader.Instance.UnloadScenario();
        }

    }
}