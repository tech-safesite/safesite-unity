using System.Collections;
using UnityEngine;
using SafeSite.Core.UI;
using SafeSite.Core.Audio;
using SafeSite.Core.Voiceover;
using Oculus.Interaction;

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

        [Header("Current State")]
        [SerializeField] private ScenarioState currentState;
        private bool drillCollected;
        private void Start()
        {
            firstTeleportNode.SetActive(false);
            drillTeleportNode.SetActive(false);
            accidentTeleportNode.SetActive(false);

            VoiceoverHandler.Instance.SetVoiceOverData(voiceoverData);

            SetState(currentState);
        }

        private void OnEnable()
        {
         //   drillSocketWrapper.WhenSelect.AddListener(DrillStored);
        }

        private void OnDisable()
        {
           // drillSocketWrapper.WhenSelect.RemoveListener(DrillStored);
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

                case ScenarioState.WrongWay_PostAccident:
                    break;

                case ScenarioState.CorrectWay_Reset:
                    break;

                case ScenarioState.CorrectWay_ExclusionZone:
                    break;

                case ScenarioState.CorrectWay_GetDriverAttention:
                    break;

                case ScenarioState.CorrectWay_ThumbsUp:
                    break;

                case ScenarioState.CorrectWay_SafeToCross:
                    break;

                case ScenarioState.Complete:
                    break;
            }
        }
        private IEnumerator IntroRoutine()
        {
            ScreenFadeController.Instance.FadeOutOfBlack(2f);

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
            yield return VoiceoverHandler.Instance.PlayAndWait("plant_watch_out_for_machine");

            Debug.Log("EXCAVATOR IMPACT");

            // Excavator impact animation goes here later.

            ScreenFadeController.Instance.FadeToBlack(0.5f);

            yield return new WaitForSeconds(1f);

            yield return VoiceoverHandler.Instance.PlayAndWait("plant_accident_aftermath");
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