using SafeSite.Scenarios.IdentifyingHazards;
using UnityEngine;
using SafeSite.Core.UI;
using System.Collections;

namespace SafeSite.Scenarios.IdentifyingHazards
{
    public class HazardIdentificationController : MonoBehaviour
    {


        private int hazardsCompleted = 0;
        private ScenarioState currentState;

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
        [SerializeField] private Transform playerRig;
        [SerializeField] private Transform resultsRoomSpawnPoint;
        [SerializeField] private GameObject resultsCanvas;

        [Header("Results UI")]
        [SerializeField] private HazardResultsUI resultsUI;

        public enum ScenarioState
        {
            Intro,
            Practice,
            Assessment,
            Results,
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
                    break;

                case ScenarioState.Practice:
                    break;
                case ScenarioState.Assessment:
                    BeginAssessment();
                    break;
                case ScenarioState.Results:
                    break;
                case ScenarioState.Complete:
                    break;
            }
        }

        [ContextMenu("Begin Assessment")]

        private void BeginAssessment()
        {
            currentTeleportIndex = 0;

            foreach (GameObject teleportNode in teleportNodes)
            {
                teleportNode.SetActive(false);
            }
            teleportNodes[0].SetActive(true);
        }

        public void TeleportNodeReached()
        {
            if (currentTeleportIndex >= teleportNodes.Length)
            {
                return;
            }

            teleportNodes[currentTeleportIndex].SetActive(false);
            currentTeleportIndex++;

            if (currentTeleportIndex < teleportNodes.Length)
            {
                teleportNodes[currentTeleportIndex].SetActive(true);
            }

            else
            {
                Debug.Log("Assesment  Complete");
                // Either replace with finish canvas button or custom node that shows finish
                CalculateResults();
                StartCoroutine(BeginAssessmentSequence());
            }
        }

        public void HazardSelected()
        {
            Debug.Log("Hazard Selected");

            hazardsCompleted++;

            int nextTeleportIndex = hazardsCompleted;

            if (nextTeleportIndex < teleportNodes.Length)
            {
                teleportNodes[nextTeleportIndex].SetActive(true);
            }
            else
            {
                SetState(ScenarioState.Complete);
            }
        }
        [ContextMenu("Calculate Results")]
        public void CalculateResults()
        {
            totalHazards = 0;
            hazardsFound = 0;
            incorrectFlags = 0;

            resultsUI.ShowOverallResults();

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
        private IEnumerator BeginAssessmentSequence()
        {
            ScreenFadeController.Instance.FadeToBlack(.5f);
            yield return new WaitForSeconds(1);

            playerRig.SetPositionAndRotation(resultsRoomSpawnPoint.position,resultsRoomSpawnPoint.rotation);

            resultsCanvas.SetActive(true);

            yield return null;

            ScreenFadeController.Instance.FadeOutOfBlack(.5f);
        }

        [ContextMenu("Test Results Presentation")]
        public void TestPresentation()
        {
            StartCoroutine(ResultsPresentation());
        }

        private IEnumerator ResultsPresentation()
        {
            CalculateResults();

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

                 yield return new WaitForSeconds(5);
                // Replace with Play & Wait 
            }

            resultsUI.ShowOverallResults();
        }

    }


}