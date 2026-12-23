using SafeSite.Scenarios.IdentifyingHazards;
using UnityEngine;
using SafeSite.Core.UI;
using System.Collections;
using SafeSite.Core.Audio;
using UnityEngine.SceneManagement;

namespace SafeSite.Scenarios.IdentifyingHazards
{
    public class HazardIdentificationController : MonoBehaviour
    {
        [SerializeField] private ScenarioState currentState;

        [SerializeField] private Transform playerRig;


        [Header("Introduction")]
        [SerializeField] private HazardInteractable practiceObject;
        [SerializeField] private Transform startingSpawnPoint;


        [Header("Teleportation")]
        [SerializeField] private GameObject[] teleportNodes;
        [SerializeField] private int currentTeleportIndex;

        [Header("Selectable Objects")]
        [SerializeField] private HazardInteractable[] selectableObject;

        [Header("Results")]
        [SerializeField] private int totalHazards;
        [SerializeField] private int hazardsFound;
        [SerializeField] private int incorrectFlags;

        [Header("Results Room")]
        [SerializeField] private Transform resultsRoomSpawnPoint;
        [SerializeField] private GameObject resultsCanvas;

        [Header("Results UI")]
        [SerializeField] private HazardResultsUI resultsUI;

        [SerializeField] private GameObject finishAssessmentCanvas;

        [Header("Assessment Timing")]
        [SerializeField] private float totalAssessmentTime;

        private float assessmentStartTime;

        public enum ScenarioState
        {
            Intro,
            Practice,
            Assessment,
            Results,
            Restarting,
            Complete
        }

        private void Start()
        {
            SetState(ScenarioState.Intro);
        }

        private void SetState(ScenarioState state)
        {
            currentState = state;

            switch (state)
            {
                case ScenarioState.Intro:
                    StartCoroutine(IntroSequence());
                    break;

                case ScenarioState.Practice:
                    StartCoroutine(PracticeSequence());
                    break;
                case ScenarioState.Assessment:
                    BeginAssessment();
                    break;
                case ScenarioState.Results:
                    StartCoroutine(BeginResultsSequence());
                    break;
                case ScenarioState.Restarting:
                    StartCoroutine(RestartSequence());
                    break;
                case ScenarioState.Complete:
                    break;
            }
        }

        private IEnumerator IntroSequence()
        {
            SetAllInteractions(false);

            practiceObject.SetInteractionEnabled(false);

            resultsCanvas.SetActive(false);

            foreach (GameObject teleportNode in teleportNodes)
            {
                teleportNode.SetActive(false);
            }

            ScreenFadeController.Instance.FadeOutOfBlack(1f);

            yield return VoiceoverHandler.Instance.PlayAndWait("hazard_intro");

            yield return VoiceoverHandler.Instance.PlayAndWait("hazard_how_to_flag");

            SetState(ScenarioState.Practice);
        }

        private IEnumerator PracticeSequence()
        {
            practiceObject.ResetHazard();

            practiceObject.SetInteractionEnabled(false);

            yield return VoiceoverHandler.Instance.PlayAndWait("hazard_lets_try_it");
            practiceObject.SetInteractionEnabled(true);


            yield return new WaitUntil(() => practiceObject.IsFlagged);
            practiceObject.SetInteractionEnabled(false);

            yield return VoiceoverHandler.Instance.PlayAndWait("hazard_how_to_unflag");
            practiceObject.SetInteractionEnabled(true);

            yield return new WaitUntil(() => !practiceObject.IsFlagged);
            practiceObject.SetInteractionEnabled(false);

            yield return VoiceoverHandler.Instance.PlayAndWait("hazard_look_all_around_you");

            SetState(ScenarioState.Assessment);
        }



        [ContextMenu("Begin Assessment")]

        private void BeginAssessment()
        {
            assessmentStartTime = Time.unscaledTime;

            totalAssessmentTime = 0f;

            currentTeleportIndex = 0;

            foreach (GameObject teleportNode in teleportNodes)
            {
                teleportNode.SetActive(false);
            }
            teleportNodes[0].SetActive(true);

            SetAllInteractions(true);

        }

        public void TeleportNodeReached()
        {
            if (currentState != ScenarioState.Assessment)
                return;

            if (currentTeleportIndex >= teleportNodes.Length)
            {
                return;
            }

            teleportNodes[currentTeleportIndex].SetActive(false);
            currentTeleportIndex++;

            if(currentTeleportIndex == 1)
            {
                StartCoroutine(FirstTeleportSequence());
                return;
            }

            if (currentTeleportIndex < teleportNodes.Length)
            {
                teleportNodes[currentTeleportIndex].SetActive(true);
            }

            else
            {
              StartCoroutine(EndOfWalkwaySequence());
            }
        }

        private IEnumerator FirstTeleportSequence()
        {
            yield return VoiceoverHandler.Instance.PlayAndWait("hazard_move_next_circle");

            teleportNodes[currentTeleportIndex].SetActive(true);
        }

        private IEnumerator EndOfWalkwaySequence()
        {
            yield return VoiceoverHandler.Instance.PlayAndWait("hazard_end_of_walkway");
            finishAssessmentCanvas.SetActive(true);
        }
      
        [ContextMenu("Calculate Results")]
        public void CalculateResults()
        {
            totalHazards = 0;
            hazardsFound = 0;
            incorrectFlags = 0;

           // resultsUI.ShowOverallResults();

            foreach (HazardInteractable hazardInteractable in selectableObject)
            {
                if (hazardInteractable.IsPracticeObject)
                {
                    continue;
                }

                if (hazardInteractable.IsHazard)
                {
                    totalHazards++;

                    if (hazardInteractable.IsFlagged)
                    {
                        hazardsFound++;
                    }
                }
                else if (hazardInteractable.IsFlagged && !hazardInteractable.IsHazard)
                {
                    incorrectFlags++;
                }
            }
            Debug.Log($"Hazards Found: {hazardsFound}/{totalHazards}");
            Debug.Log($"Incorrect Flags: {incorrectFlags}");

            resultsUI.ShowResults(selectableObject, hazardsFound, totalHazards, incorrectFlags);
        }

        [ContextMenu("Reset Assessment")]
        public void ResetAssessment()
        {
            foreach (HazardInteractable hazardInteractable in selectableObject)
            {
                hazardInteractable.ResetHazard();
            }

            hazardsFound = 0;
            incorrectFlags = 0;

            Debug.Log("Assessment Reset");
        }

        [ContextMenu("Test Individual Hazard")]
        public void TestIndividualHazard()
        {
            foreach (HazardInteractable obj in selectableObject)
            {
                if (!obj.IsHazard || obj.IsPracticeObject)
                    continue;

                resultsUI.ShowIndividualHazard(
                    obj,
                    1,
                    totalHazards
                );

                break;
            }
        }

        public void FinishAssessment()
        {
            totalAssessmentTime = Time.unscaledTime - assessmentStartTime;

            SetAllInteractions(false);

            Debug.Log($"Assessment Time: {totalAssessmentTime:F2} seconds");

            SetState(ScenarioState.Results);
        }
        private IEnumerator BeginResultsSequence()
        {
            CalculateResults();

            ScreenFadeController.Instance.FadeToBlack(.5f);

            yield return new WaitForSeconds(1);

            playerRig.SetPositionAndRotation(resultsRoomSpawnPoint.position,resultsRoomSpawnPoint.rotation);

            resultsCanvas.SetActive(true);

            yield return null;

            ScreenFadeController.Instance.FadeOutOfBlack(.5f);

            yield return new WaitForSeconds(1);

            yield return StartCoroutine(ResultsPresentation());
        }

        [ContextMenu("Test Results Presentation")]
        public void TestPresentation()
        {
            CalculateResults();
            StartCoroutine(ResultsPresentation());
        }

        private IEnumerator ResultsPresentation()
        {
            yield return VoiceoverHandler.Instance.PlayAndWait("hazard_let_see_how_you_got_on");

            resultsUI.ShowOverallResults();

            yield return new WaitForSeconds(5);

            int hazardNumber = 0;

            foreach(HazardInteractable hazard in selectableObject)
            {
                if(!hazard.IsHazard || hazard.IsPracticeObject)
                {
                    continue;
                }

                hazardNumber++;

                resultsUI.ShowIndividualHazard(hazard, hazardNumber, totalHazards);

                yield return VoiceoverHandler.Instance.PlayAndWait(hazard.ResultVoiceoverId);
                // Replace with Play & Wait 
            }

            resultsUI.ShowOverallResults();

            yield return VoiceoverHandler.Instance.PlayAndWait("hazard_split_second_to_go_wrong");

            resultsUI.ShowFinalResults(hazardsFound,totalHazards,incorrectFlags);

            yield return VoiceoverHandler.Instance.PlayAndWait("hazard_go_again_or_finish");

        }

        public void TryAgain()
        {
            if (currentState != ScenarioState.Results)
                return;

            SetState(ScenarioState.Restarting);
        }

        public void ReturnToMenu()
        {
            SceneManager.LoadSceneAsync(0, LoadSceneMode.Single); // temp until bootstrap persisant again
        }

        private IEnumerator RestartSequence()
        {
            ScreenFadeController.Instance.FadeToBlack(.5f);

            yield return new WaitForSeconds(.6f);

            resultsCanvas.SetActive(false);
            finishAssessmentCanvas.SetActive(false);
            resultsUI.ShowOverallResults();

            ResetAssessment();

            practiceObject.ResetHazard();

            totalAssessmentTime = 0f;
            currentTeleportIndex = 0;

            playerRig.SetPositionAndRotation(startingSpawnPoint.position,startingSpawnPoint.rotation);

            yield return null;

            SetState(ScenarioState.Intro);
        }

        private void SetAllInteractions(bool enabled)
        {
            foreach (HazardInteractable hazard in selectableObject)
            {
                hazard.SetInteractionEnabled(enabled);
            }
        }

        [ContextMenu("Test Disable Interactions")]
        private void TestDisableInteractions()
        {
            SetAllInteractions(false);
        }

        [ContextMenu("Test Enable Interactions")]
        private void TestEnableInteractions()
        {
            SetAllInteractions(true);
        }

    }


}